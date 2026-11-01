using UnityEngine;

namespace Charles.SettingsAudio
{
    // Independent audio prefab; call these methods from the team's gameplay events.
    public sealed class GameAudio : MonoBehaviour
    {
        public AudioClip wind, tornado, footstep, scan, lowOxygen, criticalOxygen, boom;
        public AudioSource windSource, tornadoSource, warningSource, criticalSource, effectsSource;
        [Range(0f,1f)] public float footstepVolume=.6f;
        public bool playWindOnStart;
        private bool paused;
        private void Start() { if(playWindOnStart) SetWind(true); }
        private void Loop(AudioSource source,AudioClip clip,bool active)
        {
            if(!active) { source.Stop();return; }
            if(clip==null || source.isPlaying) return;
            source.clip=clip;source.loop=true;source.Play(); if(paused)source.Pause();
        }
        public void SetWind(bool active)=>Loop(windSource,wind,active);
        public void SetInsideTornado(bool active)=>Loop(tornadoSource,tornado,active);
        public void SetLowOxygen(bool active,bool critical=false)
        {
            Loop(warningSource,lowOxygen,active);
            Loop(criticalSource,criticalOxygen,active&&critical);
        }
        public void PlayFootstep() { if(!paused && footstep!=null)effectsSource.PlayOneShot(footstep,footstepVolume); }
        public void PlayScan() { if(!paused && scan!=null)effectsSource.PlayOneShot(scan); }
        public void PlayBoom() { if(!paused && boom!=null)effectsSource.PlayOneShot(boom); }
        public void SetPaused(bool value)
        {
            paused=value;
            foreach(var s in new[]{windSource,tornadoSource,warningSource,criticalSource,effectsSource}) { if(value)s.Pause();else s.UnPause(); }
        }
        public void StopAll() { foreach(var s in new[]{windSource,tornadoSource,warningSource,criticalSource,effectsSource})s.Stop(); paused=false; }
        private void OnDisable()=>StopAll();
    }
}
