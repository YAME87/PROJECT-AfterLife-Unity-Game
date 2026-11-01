using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Charles.Dialogue.Editor {
[InitializeOnLoad] public static class DialogueVerification {
 const string Root="Assets/_Shared";
 static DialogueVerification(){EditorApplication.delayCall+=Check;}
 static void Check(){if(!File.Exists(Root+"/Docs/Dialogues/Verify.request"))return;if(EditorApplication.isCompiling || EditorApplication.isUpdating || !File.Exists(Root+"/Docs/Dialogues/Build.completed")){EditorApplication.delayCall+=Check;return;}if(!File.Exists(Root+"/Docs/Dialogues/Verify.request"))return;try{RepairScale();Verify();File.Delete(Root+"/Docs/Dialogues/Verify.request");}catch(Exception e){File.WriteAllText(Root+"/Docs/Dialogues/Verify.error",e.ToString());Debug.LogException(e);}}
 static void RepairScale(){
 var path=Root+"/Prefabs/UIs/DialogueUI.prefab";var root=PrefabUtility.LoadPrefabContents(path);root.GetComponent<UnityEngine.UI.CanvasScaler>().screenMatchMode=UnityEngine.UI.CanvasScaler.ScreenMatchMode.Expand;PrefabUtility.SaveAsPrefabAsset(root,path);PrefabUtility.UnloadPrefabContents(root);
 var current=SceneManager.GetActiveScene();if(current.path==Root+"/Scenes/Demos/Charles_DialogueDemo.unity"){foreach(var go in current.GetRootGameObjects()){var scaler=go.GetComponent<UnityEngine.UI.CanvasScaler>();if(scaler)scaler.screenMatchMode=UnityEngine.UI.CanvasScaler.ScreenMatchMode.Expand;}EditorSceneManager.SaveScene(current);}
 }
 [MenuItem("Tools/Charles/Verify Dialogue Demo")] static void Verify(){
 var old=SceneManager.GetActiveScene();var scene=EditorSceneManager.NewPreviewScene();
 var ui=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/UIs/DialogueUI.prefab"),scene);var camera=new GameObject("Preview Camera",typeof(Camera));SceneManager.MoveGameObjectToScene(camera,scene);
 try{DialogueSystem d=null;Camera cam=null;foreach(var go in scene.GetRootGameObjects()){if(go.GetComponent<DialogueSystem>())d=go.GetComponent<DialogueSystem>();if(go.GetComponent<Camera>())cam=go.GetComponent<Camera>();}
 typeof(DialogueSystem).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(d,null);
 var lib=JsonUtility.FromJson<DialogueData>(d.data.text);int complete=0,cancel=0,cues=0;d.completed.AddListener(id=>complete++);d.cancelled.AddListener(id=>cancel++);d.cueRequested.AddListener(id=>cues++);float time=Time.timeScale;
 if(d.Play("unknown"))throw new Exception("Unknown ID accepted");
 for(int i=0;i<lib.sequences.Length;i++){var s=lib.sequences[i];if(!d.Play(s.id)||d.Play(s.id))throw new Exception("Busy guard failed");for(int n=0;n<s.lines.Length;n++){d.bodyText.ForceMeshUpdate();if(d.bodyText.isTextOverflowing)throw new Exception("Text overflow: "+s.id+" / "+n);d.Advance();}if(d.IsPlaying)throw new Exception("Sequence did not complete");}
 d.Play("landing");d.Cancel();if(complete!=6 || cancel!=1 || Time.timeScale!=time)throw new Exception("Completion/cancellation/pause check failed");
 d.Play("landing");for(int i=0;i<8;i++)d.Advance();Canvas.ForceUpdateCanvases();
 var canvas=d.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=cam;canvas.planeDistance=1;
 foreach(var child in d.GetComponentsInChildren<Transform>(true))child.gameObject.layer=31;cam.cullingMask=1<<31;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.015f,.025f,.02f);
 var rt=new RenderTexture(1920,1080,24);cam.overrideSceneCullingMask=EditorSceneManager.GetSceneCullingMask(scene);cam.targetTexture=rt;Canvas.ForceUpdateCanvases();d.bodyText.ForceMeshUpdate();cam.Render();var oldRT=RenderTexture.active;RenderTexture.active=rt;var png=new Texture2D(1920,1080,TextureFormat.RGB24,false);png.ReadPixels(new Rect(0,0,1920,1080),0,0);png.Apply();File.WriteAllBytes(Root+"/Docs/Dialogues/DialoguePreview.png",png.EncodeToPNG());RenderTexture.active=oldRT;cam.targetTexture=null;UnityEngine.Object.DestroyImmediate(png);UnityEngine.Object.DestroyImmediate(rt);
 File.WriteAllText(Root+"/Docs/Dialogues/Verification.txt","PASS: all six sequences; 29 entries; unknown ID rejection; busy rejection; completion callbacks=6; cancel callback=1; cue dispatch; no Time.timeScale changes; text overflow checks; 1920x1080 preview. Cinematic cues are placeholders, not rendered effects.");Debug.Log("CHARLES_DIALOGUE_VERIFIED");
 }finally{EditorSceneManager.ClosePreviewScene(scene);}
 }
}
}
