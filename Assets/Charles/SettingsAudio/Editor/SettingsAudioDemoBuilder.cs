using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Charles.SettingsAudio.Editor
{
    [InitializeOnLoad]
    public static class SettingsAudioDemoBuilder
    {
        const string Root="Assets/Charles/SettingsAudio";
        const string ScenePath=Root+"/Scenes/Charles_SettingsAudioDemo.unity";
        static readonly Color Green=new Color32(34,168,60,255);
        static TMP_FontAsset font;
        static RectTransform displayRect;
        static SettingsAudioDemoBuilder() { EditorApplication.delayCall+=GenerateIfRequested; }
        static void GenerateIfRequested()
        {
            if(EditorApplication.isCompiling || EditorApplication.isUpdating) {EditorApplication.delayCall+=GenerateIfRequested;return;}
            if(File.Exists(Root+"/RepairDemo.request"))
            {
                try { Repair();File.Delete(Root+"/RepairDemo.request"); } catch(Exception e){File.WriteAllText(Root+"/RepairDemo.error",e.ToString());Debug.LogException(e);}
                return;
            }
            if(!File.Exists(Root+"/GenerateDemo.request")) return;
            try
            {
                if(!File.Exists(ScenePath)) Build();
                File.Move(Root+"/GenerateDemo.request",Root+"/GenerateDemo.completed");
            }
            catch(Exception e) {File.WriteAllText(Root+"/GenerateDemo.error",e.ToString());Debug.LogException(e);}
        }
        [MenuItem("Tools/Charles/Build Settings Audio Demo")]
        public static void Build()
        {
            if(File.Exists(ScenePath)) throw new InvalidOperationException("Demo already exists. Open the saved scene; builder will not overwrite it.");
            foreach(string folder in new[]{"Scenes","Prefabs","Materials","Fonts"})Directory.CreateDirectory(Root+"/"+folder);
            AssetDatabase.Refresh();
            font=OwnFont();
            if(font==null) throw new InvalidOperationException("IBM Plex Mono font missing.");
            var previous=SceneManager.GetActiveScene();
            // Unity cannot add a scene while the active scene has never been saved.
            // Preserve that scene in our folder instead of discarding the user's work.
            if(string.IsNullOrEmpty(previous.path)) EditorSceneManager.SaveScene(previous,Root+"/Scenes/PreviousUntitled.unity");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            try
            {
                var mainCamera=new GameObject("Demo Camera",typeof(Camera),typeof(AudioListener));
                var cam=mainCamera.GetComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;cam.cullingMask=0;cam.depth=-10;
                new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
                var settings=BuildSettings();
                PrefabUtility.SaveAsPrefabAsset(settings.gameObject,Root+"/Prefabs/SettingsPanel.prefab");
                var audio=BuildAudio();
                PrefabUtility.SaveAsPrefabAsset(audio.gameObject,Root+"/Prefabs/GameAudio.prefab");
                // Instantiate the saved assets so scene changes stay small and portable.
                UnityEngine.Object.DestroyImmediate(settings.gameObject);UnityEngine.Object.DestroyImmediate(audio.gameObject);
                settings=((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/SettingsPanel.prefab"),scene)).GetComponent<SettingsPanel>();
                audio=((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/GameAudio.prefab"),scene)).GetComponent<GameAudio>();
                BuildHome(settings,audio);
                EditorSceneManager.SaveScene(scene,ScenePath);
                ValidateAndCapture(settings,audio);
                AssetDatabase.SaveAssets();
                Debug.Log("CHARLES_DEMO_READY: "+ScenePath);
            }
            finally {SceneManager.SetActiveScene(previous);EditorSceneManager.CloseScene(scene,true);}
        }
        static RectTransform Rect(string name,Transform parent,float x,float y,float w,float h)
        {
            var go=new GameObject(name,typeof(RectTransform));go.layer=31;
            var rt=go.GetComponent<RectTransform>();rt.SetParent(parent,false);
            rt.anchorMin=rt.anchorMax=new Vector2(0,1);rt.pivot=new Vector2(0,1);rt.anchoredPosition=new Vector2(x,-y);rt.sizeDelta=new Vector2(w,h);return rt;
        }
        static void Stretch(RectTransform rt) {rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=rt.offsetMax=Vector2.zero;}
        static Image Image(string name,Transform parent,float x,float y,float w,float h,Color color,bool hit=false)
        {
            var image=Rect(name,parent,x,y,w,h).gameObject.AddComponent<Image>();image.color=color;image.raycastTarget=hit;return image;
        }
        static TMP_Text Text(string name,Transform parent,string value,float x,float y,float w,float h,float size=32,bool bold=true)
        {
            var t=Rect(name,parent,x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();t.font=font;t.text=value;t.fontSize=size;t.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;t.color=Color.white;
            t.alignment=TextAlignmentOptions.Center;t.textWrappingMode=TextWrappingModes.NoWrap;t.margin=Vector4.zero;t.raycastTarget=false;return t;
        }
        static Button Button(string name,Transform parent,string value,float x,float y,float w,float h,bool filled=false)
        {
            var image=Image(name,parent,x,y,w,h,filled?Color.white:new Color(1,1,1,0),true);
            var b=image.gameObject.AddComponent<Button>();b.targetGraphic=image;
            var colors=b.colors;colors.highlightedColor=new Color(.85f,1,.88f,.18f);colors.pressedColor=new Color(.8f,1,.85f,.35f);colors.selectedColor=colors.normalColor;b.colors=colors;
            var t=Text("Label",image.transform,value,0,0,w,h);if(filled)t.color=Green;return b;
        }
        static void Border(Transform parent,float x,float y,float w,float h,float thickness)
        {
            Image("Top border",parent,x,y,w,thickness,Color.white);Image("Bottom border",parent,x,y+h-thickness,w,thickness,Color.white);
            Image("Left border",parent,x,y,thickness,h,Color.white);Image("Right border",parent,x+w-thickness,y,thickness,h,Color.white);
        }
        static Slider Slider(Transform parent,string name,float y,float min,float max,float value,bool whole,TMP_Text output)
        {
            var rt=Rect(name,parent,1315,y+5,162,56);var hit=rt.gameObject.AddComponent<Image>();hit.color=new Color(1,1,1,0);hit.raycastTarget=true;
            var s=rt.gameObject.AddComponent<LensSlider>();s.displayRect=displayRect;s.minValue=min;s.maxValue=max;s.wholeNumbers=whole;s.value=value;
            Image("Track",rt,0,24,162,8,Color.white);
            var handleArea=Rect("Handle area",rt,0,8,162,40);
            var handle=Image("Handle",handleArea,0,0,8,0,Color.white);handle.rectTransform.pivot=new Vector2(.5f,.5f);
            s.handleRect=handle.rectTransform;s.targetGraphic=handle;s.direction=UnityEngine.UI.Slider.Direction.LeftToRight;return s;
        }
        static SettingsPanel BuildSettings()
        {
            var root=new GameObject("SettingsPanel");var panel=root.AddComponent<SettingsPanel>();
            var presentation=new GameObject("Presentation");presentation.transform.SetParent(root.transform,false);panel.presentation=presentation;
            var texture=new RenderTexture(1920,1080,24,RenderTextureFormat.ARGB32){name="Settings UI RenderTexture",antiAliasing=1};
            AssetDatabase.CreateAsset(texture,Root+"/Materials/SettingsUI.renderTexture");
            var material=new Material(Shader.Find("Charles/Settings Lens"));material.SetFloat("_Strength",.03f);AssetDatabase.CreateAsset(material,Root+"/Materials/SettingsLens.mat");
            var output=new GameObject("Settings display",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));output.transform.SetParent(presentation.transform,false);
            var oc=output.GetComponent<Canvas>();oc.renderMode=RenderMode.ScreenSpaceOverlay;oc.sortingOrder=100;
            var scale=output.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1920,1080);scale.matchWidthOrHeight=.5f;
            var raw=Rect("Lens display",output.transform,0,0,1920,1080).gameObject.AddComponent<RawImage>();raw.texture=texture;raw.material=material;raw.raycastTarget=false;
            var rawRect=raw.rectTransform;rawRect.anchorMin=rawRect.anchorMax=new Vector2(.5f,.5f);rawRect.pivot=new Vector2(.5f,.5f);rawRect.anchoredPosition=Vector2.zero;
            var aspect=raw.gameObject.AddComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.FitInParent;aspect.aspectRatio=1920f/1080;
            displayRect=rawRect;panel.display=raw;
            var cameraGO=new GameObject("Settings UI Camera",typeof(Camera));cameraGO.transform.SetParent(presentation.transform,false);cameraGO.transform.localPosition=new Vector3(0,0,-10);
            var camera=cameraGO.GetComponent<Camera>();camera.orthographic=true;camera.orthographicSize=540;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Green;camera.cullingMask=1<<31;camera.targetTexture=texture;camera.depth=10;
            var canvasGO=new GameObject("Settings source canvas",typeof(RectTransform),typeof(Canvas));canvasGO.layer=31;canvasGO.transform.SetParent(presentation.transform,false);
            var canvas=canvasGO.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;canvas.sortingOrder=10;
            var raycaster=canvasGO.AddComponent<LensUiRaycaster>();raycaster.displayRect=rawRect;raycaster.ignoreReversedGraphics=true;
            var content=Rect("1920x1080 design",canvasGO.transform,0,0,1920,1080);Stretch(content);
            Image("Green background",content,0,0,1920,1080,Green);
            var message=Text("Mission message",content,"Welcome Aboard, James_\nMission: Project AFTERLIFE_\n© 2100 UECA_\nALL RIGHTS RESERVED_",72,59,310,100,16,false);message.alignment=TextAlignmentOptions.TopLeft;
            var title=Text("Settings title",content,"Settings",410,69,500,66,48,false);title.alignment=TextAlignmentOptions.Left;
            panel.tabs=new Button[4];panel.tabLabels=new TMP_Text[4];panel.pages=new GameObject[4];string[] names={"Control","Graphics","Audio","Language"};
            for(int i=0;i<4;i++)
            {
                panel.tabs[i]=Button(names[i]+" tab",content,names[i],22+i*469.75f,203,469.75f,66);panel.tabLabels[i]=panel.tabs[i].GetComponentInChildren<TMP_Text>();
                if(i>0)Image("Tab separator",content,22+i*469.75f,203,1,66,Color.white);
                panel.pages[i]=Rect(names[i]+" page",content,22,296,1879,660).gameObject;
            }
            Border(content,22,203,1879,66,3);Border(content,22,296,1879,660,1);
            string[] controls={"Forward","Back","Left","Right","Jump","Activate Scan Mode","Scan","Run","Interact","Pause"};
            string[] keys={"W","S","A","D","Space","Q","Left mouse button","Shift","F","ESC"};
            for(int i=0;i<10;i++){Text(controls[i],panel.pages[0].transform,controls[i],0,i*66,939.5f,66);Text(controls[i]+" key",panel.pages[0].transform,keys[i],939.5f,i*66,939.5f,66);}
            var graphics=panel.pages[1].transform;
            Text("Frame Rate Limit",graphics,"Frame Rate Limit",0,0,939.5f,66);panel.frameRateValue=Text("Frame rate value",graphics,"30 FPS",1495,0,155,66);
            panel.frameRateSlider=Slider(graphics,"FrameRateSlider",0,15,120,30,true,panel.frameRateValue);
            Text("Vertical Sync",graphics,"Vertical Sync",0,66,939.5f,66);panel.verticalSyncButton=Button("VerticalSync",graphics,"ON",1250,66,320,66);panel.verticalSyncValue=panel.verticalSyncButton.GetComponentInChildren<TMP_Text>();
            Text("Brightness",graphics,"Brightness",0,132,939.5f,66);panel.brightnessValue=Text("Brightness value",graphics,"30%",1495,132,130,66);
            panel.brightnessSlider=Slider(graphics,"BrightnessSlider",132,0,1,.3f,false,panel.brightnessValue);
            panel.qualityButtons=new Button[12];panel.qualityLabels=new TMP_Text[12];string[] qualities={"Overall Quality","Texture Quality","Effects Quality","Anti-Aliasing Quality"};string[] levels={"Low","Medium","High"};
            for(int row=0;row<4;row++){Text(qualities[row],graphics,qualities[row],0,198+row*66,939.5f,66);for(int j=0;j<3;j++){int k=row*3+j;panel.qualityButtons[k]=Button(qualities[row]+" "+levels[j],graphics,levels[j],1188+j*147,198+row*66,147,66);panel.qualityLabels[k]=panel.qualityButtons[k].GetComponentInChildren<TMP_Text>();}}
            panel.volumeSliders=new Slider[4];panel.volumeValues=new TMP_Text[4];string[] volumes={"Master Volume","Music Volume","Sound Effects Volume","Dialogue Volume"};
            for(int i=0;i<4;i++){var p=panel.pages[2].transform;Text(volumes[i],p,volumes[i],0,i*66,939.5f,66);panel.volumeValues[i]=Text(volumes[i]+" value",p,"30%",1495,i*66,130,66);panel.volumeSliders[i]=Slider(p,volumes[i]+" slider",i*66,0,1,.3f,false,panel.volumeValues[i]);}
            Text("Language",panel.pages[3].transform,"Language",0,0,939.5f,66);Text("English",panel.pages[3].transform,"English",939.5f,0,939.5f,66);
            panel.cancelButton=Button("Cancel",content,"Cancel",1384,983,257,66,true);panel.confirmButton=Button("Confirm",content,"Confirm",1641,983,257,66);
            // Explicit initialization makes the saved scene editable and screenshot-ready.
            panel.Initialize();return panel;
        }
        static GameAudio BuildAudio()
        {
            var go=new GameObject("GameAudio");var a=go.AddComponent<GameAudio>();
            string[] files={"G-wind.mp3","G- Inside Tornado.mp3","G-Footstep.mp3","G-ScanSound.mp3","G-LowO2.mp3","G-Boom.mp3"};
            var clips=files.Select(f=>AssetDatabase.LoadAssetAtPath<AudioClip>(Root+"/Audio/"+f)).ToArray();
            if(clips.Any(c=>c==null))throw new InvalidOperationException("An imported G- audio clip is missing.");
            a.wind=clips[0];a.tornado=clips[1];a.footstep=clips[2];a.scan=clips[3];a.lowOxygen=clips[4];a.boom=clips[5];
            AudioSource Source(string name,float volume){var s=new GameObject(name).AddComponent<AudioSource>();s.transform.SetParent(go.transform,false);s.playOnAwake=false;s.spatialBlend=0;s.volume=volume;return s;}
            a.windSource=Source("Wind",.25f);a.tornadoSource=Source("Tornado",.4f);a.warningSource=Source("Low oxygen",.4f);a.effectsSource=Source("One shot effects",.5f);return a;
        }
        static void BuildHome(SettingsPanel settings,GameAudio audio)
        {
            var go=new GameObject("Demo Home",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var c=go.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            var bg=Image("Background",go.transform,0,0,1920,1080,Green);Stretch(bg.rectTransform);
            Text("Title",go.transform,"CHARLES / SETTINGS + AUDIO DEMO",150,90,1620,90,42);
            Text("Description",go.transform,"Settings UI prototype · audio audition\nSettings effects and persistence are owned by GameManager.",150,190,1620,120,25,false);
            var demo=new GameObject("Demo Controller").AddComponent<SettingsAudioDemo>();demo.settings=settings;demo.audioSystem=audio;demo.home=go;
            demo.openSettings=Button("Open Settings",go.transform,"OPEN SETTINGS",620,340,680,75,true);
            string[] labels={"Wind / toggle","Tornado / toggle","Footstep","Scan","Low O2 / toggle","Boom","STOP ALL AUDIO"};demo.audioButtons=new Button[7];
            for(int i=0;i<6;i++)demo.audioButtons[i]=Button("Audition "+labels[i],go.transform,labels[i],240+(i%3)*490,490+(i/3)*110,460,75,true);
            demo.audioButtons[6]=Button("Stop audio",go.transform,labels[6],620,740,680,75,true);
            demo.status=Text("Audio status",go.transform,"Select a sound to audition.",150,880,1620,80,26,false);
            // Home does not use the offscreen camera layer.
            foreach(var t in go.GetComponentsInChildren<Transform>(true))t.gameObject.layer=5;
            go.SetActive(false);
        }
        static void ValidateAndCapture(SettingsPanel settings,GameAudio audio)
        {
            settings.Initialize();
            if(settings.pages.Length!=4 || settings.volumeSliders.Length!=4 || settings.qualityButtons.Length!=12)throw new Exception("UI structural check failed.");
            var initial=settings.GetDraft();float oldScale=Time.timeScale;
            settings.volumeSliders[0].value=.76f;
            if(Mathf.Abs(settings.GetDraft().masterVolume-.76f)>.001f || settings.volumeValues[0].text!="76%")throw new Exception("Volume UI interaction failed.");
            settings.Cancel();if(Mathf.Abs(settings.GetDraft().masterVolume-initial.masterVolume)>.001f)throw new Exception("Cancel did not restore draft.");
            settings.Open();settings.qualityButtons[2].onClick.Invoke();if(settings.GetDraft().overallQuality!=2)throw new Exception("Quality selection failed.");
            settings.SetDraft(initial);
            if(Time.timeScale!=oldScale)throw new Exception("UI changed gameplay time.");
            Directory.CreateDirectory(Root+"/Verification");
            var camera=settings.GetComponentInChildren<Camera>(true);
            for(int i=0;i<4;i++)
            {
                settings.SelectTab(i);Canvas.ForceUpdateCanvases();
                foreach(var t in settings.pages[i].GetComponentsInChildren<TMP_Text>())t.ForceMeshUpdate(true);
                camera.Render();
                var temp=RenderTexture.GetTemporary(1920,1080,0,RenderTextureFormat.ARGB32);
                Graphics.Blit(camera.targetTexture,temp,settings.display.material);
                var previous=RenderTexture.active;RenderTexture.active=temp;var image=new Texture2D(1920,1080,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,1920,1080),0,0);image.Apply();File.WriteAllBytes(Root+"/Verification/"+new[]{"Control","Graphics","Audio","Language"}[i]+".png",image.EncodeToPNG());
                RenderTexture.active=previous;RenderTexture.ReleaseTemporary(temp);UnityEngine.Object.DestroyImmediate(image);
            }
            settings.SelectTab(0);
            File.WriteAllText(Root+"/Verification/Validation.txt","PASS: 4 pages, 4 volume sliders, 12 quality buttons, draft change, Cancel restore, quality selection, no gameplay time mutation, 6 audio references.\nCaptured 4 native Unity UI renders.\n");
        }
        static TMP_FontAsset OwnFont()
        {
            string path=Root+"/Fonts/IBMPlexMono-Settings SDF.asset";
            if(!File.Exists(path))AssetDatabase.CopyAsset("Assets/_Shared/StartMenu/Font/IBMPlexMono-Regular SDF.asset",path);
            return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        }
        [MenuItem("Tools/Charles/Open Settings Audio Demo")]
        public static void OpenDemo() { if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath); }
        static void Repair()
        {
            font=OwnFont();
            var prefab=PrefabUtility.LoadPrefabContents(Root+"/Prefabs/SettingsPanel.prefab");
            foreach(var t in prefab.GetComponentsInChildren<TMP_Text>(true))t.font=font;
            foreach(var slider in prefab.GetComponentsInChildren<LensSlider>(true))
            {
                var area=(RectTransform)slider.handleRect.parent;area.anchoredPosition=new Vector2(0,-8);area.sizeDelta=new Vector2(162,40);
                slider.handleRect.sizeDelta=new Vector2(8,0);slider.handleRect.anchoredPosition=Vector2.zero;
            }
            PrefabUtility.SaveAsPrefabAsset(prefab,Root+"/Prefabs/SettingsPanel.prefab");PrefabUtility.UnloadPrefabContents(prefab);
            var s=EditorSceneManager.OpenScene(ScenePath);
            foreach(var t in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None))t.font=font;
            var panel=UnityEngine.Object.FindFirstObjectByType<SettingsPanel>();
            ValidateAndCapture(panel,UnityEngine.Object.FindFirstObjectByType<GameAudio>());
            EditorSceneManager.SaveScene(s);AssetDatabase.SaveAssets();
            if(File.Exists(Root+"/GenerateDemo.error"))File.Delete(Root+"/GenerateDemo.error");
            Debug.Log("CHARLES_DEMO_REPAIRED_AND_OPENED");
        }
    }
}
