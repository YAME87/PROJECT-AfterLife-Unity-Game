using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Charles.SettingsAudio
{
    public sealed class SettingsAudioDemo : MonoBehaviour
    {
        public SettingsPanel settings;
        public GameAudio audioSystem;
        public GameObject home;
        public Button openSettings;
        public Button[] audioButtons;
        public TMP_Text status;
        private bool wind,tornado,warning;
        private void Start()
        {
            Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
            settings.Initialize();
            openSettings.onClick.AddListener(()=>{home.SetActive(false);settings.Open();});
            settings.ConfirmRequested.AddListener(d=>{home.SetActive(true);status.text="UI draft confirmed. GameManager integration pending.";});
            settings.CancelRequested.AddListener(()=>{home.SetActive(true);status.text="Draft cancelled. Select a sound to audition.";});
            audioButtons[0].onClick.AddListener(()=>{wind=!wind;audioSystem.SetWind(wind);status.text="Wind: "+(wind?"playing":"stopped");});
            audioButtons[1].onClick.AddListener(()=>{tornado=!tornado;audioSystem.SetInsideTornado(tornado);status.text="Tornado: "+(tornado?"playing":"stopped");});
            audioButtons[2].onClick.AddListener(()=>{audioSystem.PlayFootstep();status.text="Footstep";});
            audioButtons[3].onClick.AddListener(()=>{audioSystem.PlayScan();status.text="Scan";});
            audioButtons[4].onClick.AddListener(()=>{warning=!warning;audioSystem.SetLowOxygen(warning);status.text="Low oxygen: "+(warning?"playing":"stopped");});
            audioButtons[5].onClick.AddListener(()=>{audioSystem.PlayBoom();status.text="Boom";});
            audioButtons[6].onClick.AddListener(()=>{audioSystem.StopAll();wind=tornado=warning=false;status.text="All audio stopped.";});
            home.SetActive(false);settings.Open();
        }
    }
}
