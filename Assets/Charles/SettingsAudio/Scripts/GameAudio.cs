using UnityEngine;

namespace Charles.SettingsAudio
{
    // Independent audio prefab; call these methods from the team's gameplay events.
    public sealed class GameAudio : MonoBehaviour
    {
        public AudioClip wind, tornado, footstep, scan, lowOxygen, boom;
        public AudioSource windSource, tornadoSource, warningSource, effectsSource;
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
        public void SetLowOxygen(bool active)=>Loop(warningSource,lowOxygen,active);
        public void PlayFootstep() { if(!paused && footstep!=null)effectsSource.PlayOneShot(footstep); }
        public void PlayScan() { if(!paused && scan!=null)effectsSource.PlayOneShot(scan); }
        public void PlayBoom() { if(!paused && boom!=null)effectsSource.PlayOneShot(boom); }
        public void SetPaused(bool value)
        {
            paused=value;
            foreach(var s in new[]{windSource,tornadoSource,warningSource,effectsSource}) { if(value)s.Pause();else s.UnPause(); }
        }
        public void StopAll() { foreach(var s in new[]{windSource,tornadoSource,warningSource,effectsSource})s.Stop(); paused=false; }
        private void OnDisable()=>StopAll();
    }
}
