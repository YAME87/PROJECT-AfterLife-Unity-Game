# Charles Dialogue — GameManager handoff

中文完整接入文档：[INTEGRATION.zh-CN.md](INTEGRATION.zh-CN.md)

Demo scene: `Assets/_Shared/Scenes/Demos/Charles_DialogueDemo.unity`.
Reusable prefab: `Assets/_Shared/Prefabs/UIs/DialogueUI.prefab`.
Content: `Data/Dialogues.json`, transcribed from dialogue.pdf, 6 sequences / 29 entries.

## Integration

Drag DialogueUI.prefab into the gameplay scene. Use the scene's existing EventSystem with InputSystemUIInputModule. The prefab contains its own Canvas, no demo selection buttons or camera. Assign its DialogueSystem component to a serialized field on your integration controller:

```csharp
using Charles.Dialogue;
[SerializeField] DialogueSystem dialogue;

void Start() {
    dialogue.started.AddListener(OnDialogueStarted);
    dialogue.completed.AddListener(OnDialogueCompleted);
    dialogue.cancelled.AddListener(OnDialogueCancelled);
    dialogue.cueRequested.AddListener(OnSceneCue);
}

// At a story trigger. Only mark the trigger accepted when Play returns true.
bool accepted = dialogue.Play("dead_body_1");
```

The final line above belongs inside your trigger method. `Play` returns false when busy or the ID is unknown; callers should retry or queue it. There is no automatic singleton, trigger-once policy, save system, or GameManager dependency. Use instance UnityEvents in Inspector or code; remove code listeners when your controller is destroyed.

| ID | Suggested trigger |
| --- | --- |
| landing | Opening / landing sequence |
| dead_body_1 | First interaction with corpse I |
| shining_device | First discovery of glowing device |
| dead_body_2 | First interaction with corpse II |
| tornado | First tornado encounter |
| ending | Final required scan completed, BEFORE results |

Space or NEXT advances. Cancel emits `cancelled`, never `completed`. Natural completion hides the panel and emits `completed(id)` once. Teammate owns disabling movement/scan, cursor visibility/lock, oxygen countdown, pausing/resuming, once-only flags, and the ending transition. UI works without scaled-time animation, including while Time.timeScale=0.

Current GameManager immediately switches to MissionComplete, and GameResultUI immediately shows results. Add a dialogue/ending intermediate state or gate result display until `completed("ending")`. PauseGame alone is insufficient if MissionComplete is already set. Do not restore gameplay after the ending callback; transition to final results.

## Cinematic hooks

`cueRequested` fires as the relevant entry is displayed. Cue keys:
- landing.monitor, landing.shake_warning, landing.crash, landing.cabin_lights
- body_1.reveal, device.blue_glow, body_2.reveal, tornado.scanner_crackle
- ending.scan_complete, ending.beep, ending.blood, ending.black, ending.jade_cabin, ending.final_black

After `completed("landing")`, open the outer hatch and play sirens. These hooks do not implement animations, models, sound effects, or camera cuts. Ending SCENE/SOUND entries are visible demo placeholders so the planned progression can be reviewed. GameManager should replace/control cinematic stages and input timing for the final presentation. 24 spoken lines now have supplied voice recordings; cinematic SOUND/SCENE entries remain placeholders.

`Agent 44` has been removed at the author’s request. `UECA thank you` and `[PLANET NAME]` remain pending narrative confirmation. Spoken text is verbatim; bracketed stage placeholders are editorial demo cues.

## Development

All additions now live under Assets/_Shared, sorted by asset type. No shared scene or gameplay script edits are required to review this demo. Commit this folder and its .meta files. Builder refuses to overwrite an existing demo scene. Verification runs only on request / Tools > Charles > Verify Dialogue Demo, never on normal Play.

## Voice playback

24 numbered MP3 recordings are stored in Audio and bound on the prefab and demo scene. Each JSON entry has a voice key; DialogueSystem.voices maps it to an AudioClip. Opening monitor and SCENE/SOUND placeholders have no voice. The End_3 corresponds to the Jade welcome line, not the beep placeholder. Showing a spoken line automatically plays its clip through a 2D AudioSource. Advancing, cancellation, completion, and disabling the component stop and clear the old clip. Audio continues when Time.timeScale=0 or AudioListener.pause=true. Progression remains Space/NEXT; finishing a clip does not advance automatically. AudioSource volume can be connected to the game’s dialogue volume/mixer by the integrator.
