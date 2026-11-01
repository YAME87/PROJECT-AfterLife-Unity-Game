using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Charles.Dialogue.Editor {
[InitializeOnLoad] public static class DialogueVoiceSetup {
 const string Root="Assets/_Shared";
 static DialogueVoiceSetup(){EditorApplication.delayCall+=Check;}
 static void Check(){if(!File.Exists(Root+"/Docs/Dialogues/VoiceSetup.request"))return;if(EditorApplication.isCompiling||EditorApplication.isUpdating||EditorApplication.isPlayingOrWillChangePlaymode){EditorApplication.delayCall+=Check;return;}try{Setup();File.Delete(Root+"/Docs/Dialogues/VoiceSetup.request");}catch(Exception e){File.WriteAllText(Root+"/Docs/Dialogues/VoiceSetup.error",e.ToString());Debug.LogException(e);}}
 static void Bind(DialogueSystem d){d.voices=AssetDatabase.FindAssets("t:AudioClip",new[]{Root+"/Audios/Dialogues"}).Select(g=>AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(g))).OrderBy(c=>c.name).Select(c=>new DialogueVoice{key=c.name,clip=c}).ToArray();d.voiceSource=d.GetComponent<AudioSource>();if(!d.voiceSource)d.voiceSource=d.gameObject.AddComponent<AudioSource>();d.voiceSource.playOnAwake=false;d.voiceSource.spatialBlend=0;d.voiceSource.ignoreListenerPause=true;EditorUtility.SetDirty(d);}
 [MenuItem("Tools/Charles/Bind Dialogue Voices")] static void Setup(){
 var prefab=Root+"/Prefabs/UIs/DialogueUI.prefab";var go=PrefabUtility.LoadPrefabContents(prefab);try{Bind(go.GetComponent<DialogueSystem>());PrefabUtility.SaveAsPrefabAsset(go,prefab);}finally{PrefabUtility.UnloadPrefabContents(go);}
 var path=Root+"/Scenes/Demos/Charles_DialogueDemo.unity";var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.isLoaded;if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);try{foreach(var root in scene.GetRootGameObjects()){var d=root.GetComponent<DialogueSystem>();if(d)Bind(d);}EditorSceneManager.SaveScene(scene);}finally{if(opened)EditorSceneManager.CloseScene(scene,true);}
 var p=AssetDatabase.LoadAssetAtPath<GameObject>(prefab).GetComponent<DialogueSystem>();var lib=JsonUtility.FromJson<DialogueData>(p.data.text);int count=0;foreach(var s in lib.sequences)foreach(var l in s.lines){if(l.text.Contains("Agent 44"))throw new Exception("Agent 44 remains");if(string.IsNullOrEmpty(l.voice))continue;var v=Array.Find(p.voices,a=>a.key==l.voice);if(v==null||v.clip==null||v.clip.length<=0)throw new Exception("Missing voice "+l.voice);count++;}if(count!=24||p.voices.Length!=24)throw new Exception("Expected 24 voice clips");File.WriteAllText(Root+"/Docs/Dialogues/VoiceVerification.txt","PASS: 24 numbered voice clips imported and bound to 24 spoken entries. 5 silent monitor/stage entries retained. Agent 44 removed from subtitles. Runtime playback pending.");Debug.Log("CHARLES_DIALOGUE_VOICES_BOUND");
 }
}
}
