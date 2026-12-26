# Technical architecture

The target is a single-player Android game built with Unity LTS, URP and C#. The repository currently pins 6000.7.0f1. Confirm the LTS version choice before planning any editor migration. The design below is proposed and will be tested incrementally.

## Inspected baseline

Unity 6000.7.0f1 with C#, URP 17.7.0, Input System 6.7.0 and uGUI 2.7.0. The lockfile includes Test Framework 1.9.0. The main scene is `Assets/_Game/Scenes/MainGame.unity`. Both layouts share one camera and one landscape canvas. ConnectedWorld handles the road boundary, regional HUD and camera follow. MeadowDemo supplies the player. AppleMeadow retains its separate demo loop. MainGame delegates to ConnectedWorld, split across FarmHud, FarmTrade, FarmPlacement and FarmVisuals. The map uses the same camera in orthographic mode. FarmState stores the inventory, plots, structures, cargo and UTC deadlines. Changes are written to homestead-v1.json in Application.persistentDataPath with a backup. Preserve goods and structure index order across saves until migrations exist.

## Visual scenes and future WorldMap

FarmingLand and Town each own their geometry, lighting, camera and landscape HUD. Use their authored scene files for visual review. Empty transforms identify future facilities, meeting points and delivery stops. The HUD uses illustrative content only. Its safe-area root adapts to changes in screen dimensions.

Plan WorldMap as a third independent scene with an orthographic camera tilted down over a miniature landscape. Put the farm to the west and town to the east, joined by a road and bridge. Reserve northern and southern branches for future regions. Use simplified landmark prefabs and region IDs. Keep full-size environments unloaded while the map is visible. Later, read owned parcels and unlocks from session data, and restore the previous scene and view on return. The DailyChallenge and Streak prefabs are available for the map sidebar. Travel, unlock rules and map actions remain undecided.

Android selects Mobile quality and its Mobile_RPAsset. PC quality has its own URP asset. Graphics has no global pipeline fallback. Verify the active pipeline on device before considering changes. Android currently targets ARM64 with IL2CPP, minimum API 26 and automatic target API.

## Project layout

Keep existing template assets, input actions and renderer settings at their current paths. New Unity content belongs under `Assets/_Game/`.

| Folder | Responsibility |
| --- | --- |
| Runtime | C# grouped by feature as each system arrives |
| Data | Definitions for crops, residents, destinations, orders, quests, levels and upgrades |
| Scenes | Future startup, farm and town scenes |
| Prefabs | Reusable world objects, characters and vehicles |
| Art | Models, Materials, Textures and Animations |
| UI, Audio | Interface assets and sound assets |
| Editor | Unity editor utilities only |
| Tests/EditMode | Rule and save tests |
| Tests/PlayMode | Scene, input and integration tests |

Keep editable sources in `ArtSource/Blender/` and automation in `Tools/Blender/` at repository root. Export reviewed runtime assets into Art. This keeps Unity imports independent of Blender installation.

## Proposed runtime boundaries

Keep the farm and town under separate layout roots in MainGame. Walking between them keeps the same player and session alive. Preserve state independently before adding any future scene transitions.

| Feature | Owns |
| --- | --- |
| Player and vehicles | Third-person movement, interactions, driving and routing touch input to the active mode |
| World and map | Farm and town travel, arrival points and a shared overview of owned and available land |
| Residents | Dialogue, farm visits and links between customers and town addresses |
| Farming and production | Planting, growth, harvest and facility output |
| Inventory | Product counts and transfers to truck cargo |
| Orders and delivery | Requested products and quantities, customer, destination and fulfillment status |
| Economy | Wallet, purchases and reward payments |
| Farm development | Land ownership, equipment, building upgrades and production capacity |
| Quests | Main and side objectives, progress and completion |
| Progression | Level objectives, unlocks and campaign completion |
| Daily | Challenge dates, streaks and claimed rewards |

Keep rules in small plain C# classes. MonoBehaviours translate Unity input into actions and display results. UI reads state and requests actions through the same feature methods. Map mode shares world state and suspends third-person controls while active.

## Cross-system behavior

When a resident visits the farm, link the order to stable customer and destination IDs. Keep its product quantities independent of the visiting character's scene object. Carry the order and loaded inventory across travel so town delivery works after the farm unloads.

For a completed delivery, validate the destination and required cargo before changing state. Apply cargo consumption, fulfillment and payment together. Let quests, level objectives and daily challenges count the same completion once each. Repeated taps or a reload must never duplicate a reward.

Use the same ownership and upgrade records to drive production capacity, visible changes on the farm and map markers. A lightweight overview can represent both environments without keeping both scenes loaded. Keep the choice of map actions and vehicle controls separate from these records.

## Data and persistence

Use stable IDs for authored ScriptableObject definitions. Keep changing quantities, plot states, cargo, order IDs, wallet and unlocks in a versioned save. Avoid scene references in saves. Write a temporary snapshot and retain a last known good copy. Test interrupted writes and migration before shipping additional levels.

Persist equipment, building improvements, quest progress, daily claims and completed level IDs. Track completed milestones independently of the last available level so a content update can add a new chapter without erasing the previous ending.

Pass time into daily rules and any time-based farming rules so tests can advance it deterministically. Decide reset timezone and offline behavior before implementing streaks.

## Mobile performance

Record device, build configuration, frame times, memory and allocations on a representative Android phone. Compare the same route after each milestone, especially transitions and map views. Set budgets from measurements. Reuse materials, limit unnecessary per-frame work and profile before adding pooling or scene streaming.

FarmGarden builds the runtime perimeter, gate, resident interactions and task panel for MainGame. FarmState owns the objective counters and grants rewards once per chapter. Old saves start the new objectives at chapter zero and keep their stored inventory and buildings.

FarmResidents samples a town road route from saved visit progress and drives six rigid parts on each character. Re-export the three FBXs with village.py -- --residents in Blender background mode. FarmState locks the item at arrival, advances the rotation after payment and stores UTC tree deadlines. Static trees use farm coordinates as keys. Placed trees use the saved building index. Migrate those keys before rearranging the farm or deleting buildings. FarmGuide provides camera-relative bearings and road or garden waypoints.
