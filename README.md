# Farming-Simulator

## Main game

Open **Assets/_Game/Scenes/MainGame.unity** and press Play. Walk straight ahead from the farm along the road to reach town. Use WASD, arrow keys or the lower-left joystick. Approach the gate on the left and press E or the hand button to plant and harvest. Select crops with Seeds, check stock with Bag, and open Farm for construction and vehicles. Tap the coin counter for supplies, the pin for the map and the gear for effects and saving. Wheat takes two minutes. Water once to halve the remaining time. MainGame saves locally between sessions.

MainGame is an independent snapshot of the two layouts. Edit it directly for changes to the playable world. The earlier scenes below are retained for comparison.

## Visual foundation

Open **Assets/_Game/Scenes/FarmingLand.unity** or **Town.unity** individually in Unity 6000.7.0f1. Use the Game tab for a landscape preview. The static farmer establishes scale. Buttons, currency, XP and objectives are design samples. The joystick has no movement binding. DailyChallenge and Streak live in Assets/_Game/UI for the future map.

The village kit uses metres, ground-level origins and one UV palette material. Find the prefab instances in Assets/_Game/Prefabs/Village. The shared household kit includes a barn for later expansion. It is deliberately absent from the starting farm.

### Optional authoring workflow

1. Run Blender 4.2 from the repository root with `--background --factory-startup --disable-autoexec --python-exit-code 1 --python Tools/Blender/village.py`. This replaces Village.blend, the Village FBXs and their palette. Keep hand edits in separate source files.
2. To redraw the original HUD sprites on Windows, run Tools/Draw.ps1 with PowerShell 7. Existing Unity UI prefabs can also be edited directly.
3. To regenerate the layouts, first preserve any custom edits. Open a single saved staging scene such as AppleMeadow. **Tools > Meadow > Build visual scenes** overwrites both environment scenes, model prefabs and daily cards. It reuses existing control prefabs. It saves preview PNGs and VillageValidation.txt under Logs and restores the staging scene.

See ARCHITECTURE.md for the separate WorldMap plan.

## Apple Meadow prototype

Open Assets/_Game/Scenes/AppleMeadow.unity and press Play. The scene creates its scenery and character at runtime.

Move with WASD, arrow keys or the lower-left pad. Near the brown bed, press E or use the action button. Wait five seconds for the tomatoes to grow, then harvest. Timing and controls are provisional. Leaving Play Mode resets the counter.

## Rebuilding the art

The checked-in FBX works without external tools. To regenerate it from the saved Sprout model and Bob source, run these commands at the project root with Bob 1.3.1 and Blender 4.2.1 available. The export replaces MeadowKit.fbx. Keep mesh names and palette IDs in sync with MeadowArt.cs.

```powershell
bob eval ArtSource/Bob/Meadow.pipe --scene --out Logs/Meadow.glb
blender --background --factory-startup --disable-autoexec --python-exit-code 1 --python Tools/Blender/export_meadow.py
```

Tap the task card below Farming Land for your current objective and to claim its reward. The customer on the right side of the road changes after each sale. Approach a resident and press E or tap the hand. The new perimeter, residents and live counters appear in Play Mode.

### Finding your next action

In MainGame, tap the dark banner above the farmer to choose a destination. Follow directions relative to the camera, then use the hand or E. Choose Current task to resume the introduction. If every bed is ripe during Water a bed, harvest one, plant again, then use the watering can on that bed.

Choose Farm customer to track the meeting point. Wait for the visitor, approach, then use the hand and Serve. A successful sale sends the visitor home. Choose Pick apples or Gather planks to locate a ready tree. Collected supplies appear in Bag. Sell apples through the coin counter. Keep planks for expansion.
