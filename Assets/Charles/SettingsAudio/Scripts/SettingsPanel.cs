using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Charles.SettingsAudio
{
    [Serializable] public class SettingsDraft
    {
        public float masterVolume = .3f, musicVolume = .3f, effectsVolume = .3f, dialogueVolume = .3f;
        public int frameRate = 30;
        public bool verticalSync = true;
        public float brightness = .3f;
        public int overallQuality = 1, textureQuality = 1, effectsQuality = 1, antiAliasingQuality = 1;
        public string language = "English";
        public SettingsDraft Copy() => (SettingsDraft)MemberwiseClone();
    }
    [Serializable] public class SettingsDraftEvent : UnityEvent<SettingsDraft> { }

    // Presentation only. A GameManager adapter owns applying and persisting the draft.
    public sealed class SettingsPanel : MonoBehaviour
    {
        public GameObject[] pages;
        public TMP_Text[] tabLabels;
        public Button[] tabs;
        public Slider[] volumeSliders;
        public TMP_Text[] volumeValues;
        public Slider frameRateSlider, brightnessSlider;
        public TMP_Text frameRateValue, brightnessValue, verticalSyncValue;
        public Button verticalSyncButton;
        public Button[] qualityButtons;
        public TMP_Text[] qualityLabels;
        public Button cancelButton, confirmButton;
        public GameObject presentation;
        public RawImage display;
        public SettingsDraftEvent ConfirmRequested = new SettingsDraftEvent();
        public UnityEvent CancelRequested = new UnityEvent();
        [SerializeField] private SettingsDraft draft = new SettingsDraft();
        private SettingsDraft original;
        private bool initialized;
        public SettingsDraft GetDraft() => draft.Copy();
        private void Awake() => Initialize();
        public void Initialize()
        {
            if (initialized) return;
            initialized = true;
            original = draft.Copy();
            for (int i=0;i<tabs.Length;i++) { int index=i; tabs[i].onClick.AddListener(()=>SelectTab(index)); }
            for (int i=0;i<volumeSliders.Length;i++) { int index=i; volumeSliders[i].onValueChanged.AddListener(v=>SetVolume(index,v)); }
            frameRateSlider.onValueChanged.AddListener(v=>{ draft.frameRate=Mathf.RoundToInt(v); Refresh(); });
            brightnessSlider.onValueChanged.AddListener(v=>{ draft.brightness=v; Refresh(); });
            verticalSyncButton.onClick.AddListener(()=>{ draft.verticalSync=!draft.verticalSync; Refresh(); });
            for (int i=0;i<qualityButtons.Length;i++) { int index=i; qualityButtons[i].onClick.AddListener(()=>SetQuality(index/3,index%3)); }
            cancelButton.onClick.AddListener(Cancel);
            confirmButton.onClick.AddListener(Confirm);
            SelectTab(0); Refresh();
        }
        public void Open() { Initialize(); original=draft.Copy(); presentation.SetActive(true); SelectTab(0); Refresh(); }
        public void SetDraft(SettingsDraft value) { draft=value.Copy(); original=draft.Copy(); Refresh(); }
        public void SelectTab(int index)
        {
            if (index<0 || index>=pages.Length) return;
            for(int i=0;i<pages.Length;i++) { pages[i].SetActive(i==index); tabLabels[i].fontStyle=FontStyles.Bold | (i==index?FontStyles.Underline:FontStyles.Normal); }
        }
        public void Confirm() { original=draft.Copy(); ConfirmRequested.Invoke(draft.Copy()); presentation.SetActive(false); }
        public void Cancel() { draft=original.Copy(); Refresh(); CancelRequested.Invoke(); presentation.SetActive(false); }
        private void SetVolume(int index,float value)
        {
            switch(index) { case 0:draft.masterVolume=value;break;case 1:draft.musicVolume=value;break;case 2:draft.effectsVolume=value;break;case 3:draft.dialogueVolume=value;break; } Refresh();
        }
        private void SetQuality(int row,int value)
        {
            switch(row) { case 0:draft.overallQuality=value;break;case 1:draft.textureQuality=value;break;case 2:draft.effectsQuality=value;break;case 3:draft.antiAliasingQuality=value;break; } Refresh();
        }
        public void Refresh()
        {
            float[] volumes={draft.masterVolume,draft.musicVolume,draft.effectsVolume,draft.dialogueVolume};
            for(int i=0;i<volumeSliders.Length;i++) { volumeSliders[i].SetValueWithoutNotify(volumes[i]); volumeValues[i].text=Mathf.RoundToInt(volumes[i]*100)+"%"; }
            frameRateSlider.SetValueWithoutNotify(draft.frameRate); frameRateValue.text=draft.frameRate+" FPS";
            brightnessSlider.SetValueWithoutNotify(draft.brightness); brightnessValue.text=Mathf.RoundToInt(draft.brightness*100)+"%";
            verticalSyncValue.text=draft.verticalSync?"ON":"OFF";
            int[] quality={draft.overallQuality,draft.textureQuality,draft.effectsQuality,draft.antiAliasingQuality};
            for(int i=0;i<qualityLabels.Length;i++) qualityLabels[i].fontStyle=FontStyles.Bold | (quality[i/3]==i%3?FontStyles.Underline:FontStyles.Normal);
        }
    }
}
