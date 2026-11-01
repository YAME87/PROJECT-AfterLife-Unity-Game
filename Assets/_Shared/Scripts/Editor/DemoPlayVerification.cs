using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Charles.SettingsAudio.Editor
{
    [InitializeOnLoad]
    public static class DemoPlayVerification
    {
        static double next;
        static DemoPlayVerification(){EditorApplication.playModeStateChanged+=State;}
        [MenuItem("Tools/Charles/Verify Demo in Play Mode")]
        public static void Verify()
        {
            SessionState.SetBool("CharlesVerifyDemo",true);
            if(EditorApplication.isPlaying)State(PlayModeStateChange.EnteredPlayMode);
            else EditorApplication.isPlaying=true;
        }
        static void State(PlayModeStateChange state)
        {
            if(state!=PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool("CharlesVerifyDemo",false))return;
            SessionState.SetBool("CharlesVerifyDemo",false);
            next=EditorApplication.timeSinceStartup+2;EditorApplication.update+=Check;
        }
        static void Check()
        {
            if(EditorApplication.timeSinceStartup<next)return;
            EditorApplication.update-=Check;
            if(!EditorApplication.isPlaying)return;
            var p=UnityEngine.Object.FindFirstObjectByType<SettingsPanel>();if(p==null)return;
            string root="Assets/_Shared/Docs/SettingsAudios/Verifications/";
            try
            {
                var demo=UnityEngine.Object.FindFirstObjectByType<SettingsAudioDemo>();
                string info="Screen="+Screen.width+"x"+Screen.height+" presentation="+p.presentation.activeInHierarchy+" display="+p.display.gameObject.activeInHierarchy+" texture="+p.display.texture+" displayRect="+p.display.rectTransform.rect+"\n";
                foreach(var c in p.GetComponentsInChildren<Canvas>(true))info+="Canvas "+c.name+" active="+c.gameObject.activeInHierarchy+" enabled="+c.enabled+" mode="+c.renderMode+" size="+((RectTransform)c.transform).rect+"\n";
                foreach(var c in p.GetComponentsInChildren<Camera>(true))info+="Camera "+c.name+" active="+c.gameObject.activeInHierarchy+" enabled="+c.enabled+" rect="+c.pixelRect+" target="+c.targetTexture+"\n";
                File.WriteAllText(root+"PlayDiagnostics.txt",info);
                // Exercise the runtime listeners rather than editor construction state.
                for(int i=0;i<p.tabs.Length;i++){p.tabs[i].onClick.Invoke();if(!p.pages[i].activeSelf)throw new Exception("Tab "+i+" failed.");}
                p.volumeSliders[0].value=.65f;if(p.volumeValues[0].text!="65%")throw new Exception("Volume listener failed.");
                p.cancelButton.onClick.Invoke();if(!demo.home.activeSelf || p.presentation.activeSelf)throw new Exception("Cancel/home flow failed.");
                demo.openSettings.onClick.Invoke();if(!p.presentation.activeSelf || demo.home.activeSelf)throw new Exception("Reopen failed.");
                p.confirmButton.onClick.Invoke();if(!demo.home.activeSelf)throw new Exception("Confirm/home failed.");
                var a=demo.audioSystem;
                a.SetWind(true);a.SetInsideTornado(true);a.SetLowOxygen(true);
                if(!a.windSource.isPlaying || !a.tornadoSource.isPlaying || !a.warningSource.isPlaying)throw new Exception("Loop playback failed.");
                a.PlayFootstep();a.PlayScan();a.PlayBoom();if(!a.effectsSource.isPlaying)throw new Exception("One-shot playback failed.");
                a.StopAll();if(a.windSource.isPlaying || a.tornadoSource.isPlaying || a.warningSource.isPlaying || a.effectsSource.isPlaying)throw new Exception("Stop failed.");
                demo.openSettings.onClick.Invoke();p.SelectTab(0);
                File.WriteAllText(root+"PlayVerification.txt","PASS: Play Mode tab listeners, slider values, Cancel/home, reopen, Confirm/home, all six audio clips playback, StopAll.\n");
                ScreenCapture.CaptureScreenshot(Path.GetFullPath(root+"PlayMode.png"));
                Debug.Log("CHARLES_PLAY_VERIFICATION_PASSED");
            }
            catch(Exception e){File.WriteAllText(root+"PlayVerification.txt","FAIL: "+e);Debug.LogException(e);}
        }
    }
}
