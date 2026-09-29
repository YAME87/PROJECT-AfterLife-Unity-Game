# UI Handoff Report — HUD & Start Menu

## 1. Delivery summary

- Owner: UI Design / Charles
- Unity branch: `dev/Charles`
- Submitted commit: `a1d2b83` (`HUD`)
- Unity scene: `Assets/StartScene.unity`
- Figma source: [UI (Copy) — Main page / Frame 1](https://figma.com/design/LbcinOA5IsZPOmdOREfg8W/UI--Copy-?node-id=2039-651)
- Reference resolution: `1920 × 1080`
- UI technology: Unity Canvas + TextMeshPro

Delivered UI systems:

1. In-game HUD: oxygen/progress bar, timer, information text, and objectives checklist.
2. Start menu typography: system message, title, and menu labels.
3. Required fonts, TextMeshPro SDF assets, and title glow materials.

Background imagery from the Figma start-menu frame is intentionally not included. Only typography, colour, layout, and title effects were implemented.

## 2. Current committed scene state

The committed `StartScene.unity` currently contains:

```text
HUD Canvas
├── Kings HUD          [ACTIVE]
└── Kings Start Menu   [INACTIVE]
```

For a normal game boot flow, the Game Manager may want to reverse these defaults:

```text
Kings HUD          = inactive
Kings Start Menu   = active
```

Then the `GAMESTART` button should hide the start menu and show the HUD.

## 3. Runtime files

### `Assets/_Shared/HUD/Scripts/HudPanel.cs`

Main runtime component for the in-game HUD. It creates and refreshes:

- Fixed-colour oxygen/progress bar
- Countdown/time text
- Information title and detail
- Objectives heading, checkboxes, and labels

Public integration API:

```csharp
void SetProgress(float value);
void SetRemainingSeconds(float value);
void SetInformation(string title, string detail = "");
void SetChecklistItem(int index, string label, bool completed);
```

`SetProgress` expects a normalized value between `0` and `1`. It clamps values automatically.

```csharp
hud.SetProgress(currentOxygen / maxOxygen);
```

The progress-bar colour deliberately does not change according to oxygen level. Please preserve this behaviour unless the UI design is revised.

### `Assets/_Shared/HUD/Scripts/RoundedRectangleGraphic.cs`

Reusable rounded-rectangle graphic helper. It belongs to the HUD package and should remain in the project even if the current progress-bar implementation does not directly require changes to it.

### `Assets/_Shared/StartMenu/Scripts/StartMenuPanel.cs`

Runtime component that builds the Figma-matched start-menu text:

- `Welcome Aboard, James_ ...`
- `PROJECT AFTERLIFE`
- `GAMESTART / SETTINGS / EXIT`
- Cascadia Mono title typography
- IBM Plex Mono supporting typography
- Two TextMeshPro SDF glow layers for the title

This component currently implements the visual design only. It does not create clickable `Button` components or contain scene-loading logic.

## 4. Editor-only files

### `Assets/_Shared/HUD/Editor/HudPanelEditor.cs`

Provides Unity Editor tooling:

- `GameObject > UI > Kings HUD Panel`
- Component context menu: `Rebuild HUD`
- Automatic TextMeshPro SDF font generation

### `Assets/_Shared/StartMenu/Editor/StartMenuPanelEditor.cs`

Provides Unity Editor tooling:

- `GameObject > UI > Kings Start Menu`
- Component context menu: `Rebuild Start Menu`
- `Tools > Kings UI > Show and Rebuild Start Menu`
- Automatic SDF font and title-glow material generation

Files in an `Editor` folder are development utilities and are excluded from runtime builds by Unity. Keep them in the repository so designers and developers can rebuild the visual hierarchy.

## 5. Font and material dependencies

Keep the complete folders and all `.meta` files:

```text
Assets/_Shared/HUD/Font/
Assets/_Shared/StartMenu/Font/
```

Important assets include:

- `IBMPlexMono-Medium.ttf`
- `IBMPlexMono-Medium SDF.asset`
- `IBMPlexMono-Regular.ttf`
- `IBMPlexMono-Regular SDF.asset`
- `CascadiaMono-Regular.ttf`
- `CascadiaMono-Regular SDF.asset`
- `CascadiaMono-Regular SDF - Glow Wide.mat`
- `CascadiaMono-Regular SDF - Glow Tight.mat`

Do not regenerate, rename, move, or delete these files casually. The scene uses Unity GUID references stored in the accompanying `.meta` files.

The project also needs TextMeshPro Essentials under `Assets/TextMesh Pro/` unless the destination branch already has the same resources.

## 6. Game Manager integration

### Oxygen/progress value

Example controller:

```csharp
using Kings.UI;
using UnityEngine;

public sealed class GameUiController : MonoBehaviour
{
    [SerializeField] private HudPanel hud;
    [SerializeField] private StartMenuPanel startMenu;

    public void UpdateOxygen(float currentOxygen, float maxOxygen)
    {
        float normalized = maxOxygen > 0f
            ? currentOxygen / maxOxygen
            : 0f;

        hud.SetProgress(normalized);
    }

    public void UpdateTime(float remainingSeconds)
    {
        hud.SetRemainingSeconds(remainingSeconds);
    }

    public void UpdateMissionMessage(string title, string detail)
    {
        hud.SetInformation(title, detail);
    }

    public void UpdateObjective(int index, string label, bool completed)
    {
        hud.SetChecklistItem(index, label, completed);
    }

    public void StartGame()
    {
        startMenu.gameObject.SetActive(false);
        hud.gameObject.SetActive(true);
    }
}
```

If oxygen/time is controlled by gameplay code, consider disabling the HUD component's Inspector option `Count Down`. Otherwise the HUD also decreases `remainingSeconds` internally using unscaled time.

### Start-menu buttons

Recommended behaviour:

- `GAMESTART`: hide `Kings Start Menu`, show `Kings HUD`, then start/load gameplay.
- `SETTINGS`: open the settings panel.
- `EXIT`: call the project's platform-appropriate quit flow.

The three labels are currently one visual TextMeshPro block. The Game Manager can either:

1. Update `StartMenuPanel.BuildMenu()` so each entry is generated as its own Button; or
2. Add transparent hit areas and connect their `OnClick` events to a separate controller.

Prefer option 1 if the UI will be rebuilt frequently.

## 7. Important rebuild warning

Both visual components generate their child objects from code. Calling `Build`, `Rebuild HUD`, or `Rebuild Start Menu` clears the existing generated child hierarchy and creates it again.

Therefore:

- Do not place persistent gameplay scripts or hand-made button objects inside the generated children unless the build code also creates them.
- Do not rely on manual RectTransform edits to generated children; a rebuild will overwrite them.
- Put integration logic on a separate manager/controller object, or extend the relevant `Build...()` method.
- Inspector data on the root `HudPanel` and `StartMenuPanel` components is the intended design configuration surface.

## 8. Suggested first integration test

1. Open `Assets/StartScene.unity`.
2. Set `Kings Start Menu` active and `Kings HUD` inactive.
3. Enter Play Mode and verify the start-menu typography and title glow.
4. Trigger `StartGame()` and verify menu-to-HUD switching.
5. Send oxygen values `1.0`, `0.5`, and `0.0`; verify only the fill amount changes.
6. Test `SetRemainingSeconds`, `SetInformation`, and all checklist indices.
7. Test at `1920 × 1080` and at the team's supported aspect ratios.
8. Confirm the Console contains no missing-font, missing-material, or null-reference errors.

## 9. Ownership boundary

UI delivery covers:

- Visual hierarchy
- Typography
- SDF font assets
- Colours and glow treatment
- Layout and responsive Canvas scaling
- HUD update API

Game Manager integration covers:

- Live oxygen/game-state data
- Scene loading and game-start flow
- Settings implementation
- Exit behaviour
- Button navigation, controller/keyboard input, and audio feedback
- Final menu/HUD state management

