# Charles Settings + Audio

Open `Scenes/Charles_SettingsAudioDemo.unity` and enter Play Mode. The settings screen opens first. Cancel or Confirm returns to the demo home, where OPEN SETTINGS reopens it and seven audio buttons audition or stop the imported G- clips.

## Ownership

Settings are UI drafts only. Sliders, vertical sync and quality options update their presentation. Confirm emits a copied SettingsDraft through ConfirmRequested; Cancel restores the opening draft and emits CancelRequested. Nothing changes QualitySettings, Screen, mixer volumes, input bindings, localization, or PlayerPrefs. Control is a read-only key reference. Language faithfully displays English; additional languages must come from the team's localization system.

Use `SettingsPanel.SetDraft(currentSettings)` before `Open()`. Connect ConfirmRequested to your GameManager's apply/save method, and both closing events to the menu's presentation flow. Keep only one settings panel instance active at a time; its offscreen UI RenderTexture is shared. Reserve Unity layer 31 for this prefab's camera/source canvas; it is intentionally unnamed so ProjectSettings does not need changing. The prefab includes its own camera and output Canvas; the destination scene must contain one EventSystem with InputSystemUIInputModule.

GameAudio is a separate prefab with six assigned AudioClips and four AudioSources. Call SetWind(bool), SetInsideTornado(bool), SetLowOxygen(bool), PlayFootstep(), PlayScan(), PlayBoom(), SetPaused(bool), and StopAll() from gameplay events. No autoplay; audition starts only when requested. Continuous sounds loop; effects are one-shots. In the final game, call footsteps only while grounded and actually moving, scanning at the chosen scan event, low-O2 on threshold changes, tornado on enter/exit, and boom at the chip-detonation event. This demo does not edit or wire the team's forest scene or GameManager. The audio UI sliders are deliberately disconnected from audio playback.

## Design

Figma file LbcinOA5IsZPOmdOREfg8W, UI page 1:17: Control 2038:234, Graphics 2038:303, Audio 2038:373, Language 2038:443. Reference 1920 × 1080, #22A83C, IBM Plex Mono. The Figma lens mapping (0.03 strength, zero chromatic aberration) is ported to a native Unity shader with corresponding pointer transforms. The visible spelling Brightness corrects the Figma typo Briteness.

The dynamic SDF font and atlas are copied into Fonts so rendering does not change the shared SDF asset. Source font dependency: Assets/_Shared/StartMenu/Font/IBMPlexMono-Regular.ttf. Keep the source font and all new .meta files when merging.

All work is isolated under Assets/Charles/SettingsAudio. Existing scenes, scripts, build scene list, package manifest and project settings are untouched. Add this scene to a build only if the team wants to ship the demo. Tools > Charles > Build Settings Audio Demo generates the assets only when the demo scene does not already exist, to protect hand edits.

Verification contains four native Unity renders, the editor interaction report, and the Play Mode verification report. Actual mouse clicking selected Graphics, dragging Brightness changed its displayed value from 30% to 80%, and Cancel returned to the audio home. Tools > Charles > Verify Demo in Play Mode reruns the runtime checks explicitly; normal Play Mode does not trigger an automatic audio test. PreviousUntitled.unity preserves the unsaved scene that was open before generation.
