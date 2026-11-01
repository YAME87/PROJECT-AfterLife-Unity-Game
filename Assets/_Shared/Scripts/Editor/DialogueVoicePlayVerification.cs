using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace Charles.Dialogue.Editor {
[InitializeOnLoad] public static class DialogueVoicePlayVerification {
 const string Root="Assets/_Shared";
 static DialogueVoicePlayVerification(){EditorApplication.playModeStateChanged+=Changed;}
 static void Changed(PlayModeStateChange state){if(state==PlayModeStateChange.EnteredPlayMode && File.Exists(Root+"/Docs/Dialogues/VoicePlayVerify.request"))EditorApplication.delayCall+=Verify;}
 static void Verify(){DialogueSystem d=null;try{d=UnityEngine.Object.FindObjectsByType<DialogueSystem>(FindObjectsSortMode.None).FirstOrDefault(x=>x.data!=null && AssetDatabase.GetAssetPath(x.data)==Root+"/Datas/Dialogues.json");if(d==null)throw new Exception("Open the dialogue demo for voice verification");var data=JsonUtility.FromJson<DialogueData>(d.data.text);int heard=0;foreach(var s in data.sequences){if(!d.Play(s.id))throw new Exception("Cannot play "+s.id);foreach(var line in s.lines){if(string.IsNullOrEmpty(line.voice)){if(d.voiceSource.clip!=null || d.voiceSource.isPlaying)throw new Exception("Silent entry has audio");}else{if(d.voiceSource.clip==null||d.voiceSource.clip.name!=line.voice||!d.voiceSource.isPlaying)throw new Exception("Voice failed "+line.voice);heard++;}d.Advance();}if(d.voiceSource.isPlaying||d.voiceSource.clip!=null)throw new Exception("Voice persists on completion");}d.Play("dead_body_2");if(d.bodyText.text.Contains("Agent 44"))throw new Exception("Agent 44 subtitle remains");d.Cancel();if(d.voiceSource.isPlaying||d.voiceSource.clip!=null)throw new Exception("Cancel did not stop voice");if(heard!=24)throw new Exception("Wrong voice count");File.AppendAllText(Root+"/Docs/Dialogues/VoiceVerification.txt","\nPASS in Play mode: all 24 matching clips started; silent entries stayed silent; completion/cancel stopped audio; Agent 44 absent.\n");Debug.Log("CHARLES_DIALOGUE_VOICES_PLAY_VERIFIED");}catch(Exception e){File.WriteAllText(Root+"/Docs/Dialogues/VoicePlayVerify.error",e.ToString());Debug.LogException(e);}finally{if(d!=null)d.Cancel();File.Delete(Root+"/Docs/Dialogues/VoicePlayVerify.request");}}
}
}
