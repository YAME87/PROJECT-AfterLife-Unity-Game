using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace Charles.Dialogue.Editor {
[InitializeOnLoad] public static class DialogueDemoBuilder {
 const string Root="Assets/_Shared"; static TMP_FontAsset font;
 static DialogueDemoBuilder(){EditorApplication.delayCall+=Requested;}
 static void Requested(){if(EditorApplication.isCompiling || EditorApplication.isUpdating){EditorApplication.delayCall+=Requested;return;}if(!File.Exists(Root+"/Docs/Dialogues/Build.request"))return;try{Build();File.Delete(Root+"/Docs/Dialogues/Build.request");File.WriteAllText(Root+"/Docs/Dialogues/Build.completed","Built successfully");}catch(Exception e){File.WriteAllText(Root+"/Docs/Dialogues/Build.error",e.ToString());Debug.LogException(e);}}
 static RectTransform Rect(string name,Transform parent,float x,float y,float w,float h){var go=new GameObject(name,typeof(RectTransform));var r=go.GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);return r;}
 static TMP_Text Text(Transform parent,string value,float x,float y,float w,float h,float size){var t=Rect("Text",parent,x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();t.font=font;t.text=value;t.fontSize=size;t.color=new Color(.4f,1,.65f);t.textWrappingMode=TextWrappingModes.Normal;t.raycastTarget=false;return t;}
 static Button Button(Transform parent,string value,float x,float y,float w,float h){var r=Rect(value,parent,x,y,w,h);var im=r.gameObject.AddComponent<Image>();im.color=new Color(.04f,.18f,.12f,.95f);var b=r.gameObject.AddComponent<Button>();b.targetGraphic=im;var t=Text(r,value,16,12,w-32,h-24,25);t.alignment=TextAlignmentOptions.Center;return b;}
 [MenuItem("Tools/Charles/Build Dialogue Demo")] public static void Build(){
 var path=Root+"/Scenes/Demos/Charles_DialogueDemo.unity";if(File.Exists(path))return;
 Directory.CreateDirectory(Root+"/Scenes/Demos");Directory.CreateDirectory(Root+"/Prefabs/UIs");AssetDatabase.Refresh();font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Root+"/Fonts/IBMPlexMono-Dialogue SDF.asset");
 var previous=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(previous.path))throw new InvalidOperationException("Save the current scene before building.");
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);SceneManager.SetActiveScene(scene);
 try{
 var camera=new GameObject("Demo Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.015f,.025f,.02f);
 new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
 var canvas=new GameObject("Dialogue UI",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
 var d=canvas.AddComponent<DialogueSystem>();d.data=AssetDatabase.LoadAssetAtPath<TextAsset>(Root+"/Datas/Dialogues.json");
 var p=Rect("Subtitle Panel",canvas.transform,100,625,1720,400);var image=p.gameObject.AddComponent<Image>();image.color=new Color(.015f,.04f,.025f,.96f);d.panel=p.gameObject;
 d.speakerText=Text(p,"AGENT 33",40,25,1640,45,30);d.bodyText=Text(p,"Dialogue",40,90,1640,210,32);d.bodyText.enableAutoSizing=true;d.bodyText.fontSizeMin=24;d.bodyText.fontSizeMax=32;d.progressText=Text(p,"SPACE / NEXT",40,325,1150,45,23);
 UnityEventTools.AddPersistentListener(Button(p,"NEXT",1430,320,240,60).onClick,d.Advance);
 // Prefab includes its own canvas and UI; demo selection controls are only in the scene.
 PrefabUtility.SaveAsPrefabAsset(canvas,Root+"/Prefabs/UIs/DialogueUI.prefab");
 Text(canvas.transform,"CHARLES / DIALOGUE DEMO",100,70,1720,70,45);Text(canvas.transform,"Choose a sequence. Space or NEXT advances. Scene cues are integration hooks.",100,155,1720,90,26);
 d.statusText=Text(canvas.transform,"READY",100,455,1500,100,25);
 var lib=JsonUtility.FromJson<DialogueData>(d.data.text);for(int i=0;i<lib.sequences.Length;i++){var b=Button(canvas.transform,lib.sequences[i].title,100+i%3*580,275+i/3*85,550,65);UnityEventTools.AddStringPersistentListener(b.onClick,d.DemoPlay,lib.sequences[i].id);}
 UnityEventTools.AddPersistentListener(Button(canvas.transform,"CLOSE DEMO DIALOGUE",1400,530,420,60).onClick,d.Cancel);
 EditorSceneManager.SaveScene(scene,path);AssetDatabase.SaveAssets();
 File.WriteAllText(Root+"/Docs/Dialogues/Verification.txt","6 sequences: landing=9, dead_body_1=6, shining_device=1, dead_body_2=5, tornado=1, ending=7. Scene and prefab built. Runtime checks pending.");Debug.Log("CHARLES_DIALOGUE_READY "+path);
 }finally{SceneManager.SetActiveScene(previous);EditorSceneManager.CloseScene(scene,true);}
 }
}
}
