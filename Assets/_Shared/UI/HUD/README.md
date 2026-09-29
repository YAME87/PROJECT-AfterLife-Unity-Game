# Kings HUD

This is a responsive UGUI HUD inspired by the supplied underwater reference.

## Add it to a scene

1. Wait for Unity to finish compiling.
2. Open the target scene.
3. Choose `GameObject > UI > Kings HUD Panel`.
4. Save the scene.

The command reuses an existing screen-space Canvas. If none exists, it creates a
Canvas configured for a 1920 x 1080 reference resolution.

## Connect gameplay data

Keep a reference to `Kings.UI.HudPanel`, then call:

```csharp
hud.SetProgress(currentOxygen / maxOxygen);
hud.SetRemainingSeconds(timeLeft);
hud.SetInformation("OXYGEN LOW", "Return to the habitat");
hud.SetChecklistItem(0, "COLLECT BLUE SAMPLE", true);
```

`SetProgress` accepts a value from 0 to 1. The bar changes from green to amber
and then red. The built-in countdown uses unscaled time, so it remains accurate
if gameplay time scale changes.

## Editing

HUD content and colours are serialized on the `Kings HUD` object. After editing
the checklist in the Inspector, use the component context menu `Rebuild HUD` to
refresh the generated child objects.

Drag any Unity Font asset imported from a `.ttf` or `.otf` file into the
`Source Font` field to replace all HUD typography. Rebuilding the HUD creates a
dynamic TextMeshPro SDF asset beside the source font, keeping text sharp while
the Canvas scales. The progress bar uses one constant colour and a 21 px corner
radius; neither changes with its value.
