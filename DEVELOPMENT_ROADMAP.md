# Development roadmap

Phase 0 is complete. All later phases are proposed and pending. Before each phase, discuss the relevant open questions in PROJECT_VISION.md. Work through one system at a time. Record the revision, test environment, steps, expected result and actual result. Fix failures and rerun affected checks before moving on.

| Phase | Scope | Exit check |
| --- | --- | --- |
| 0. Foundation | Inspect project and tools, document plans, prepare folders | Check dependency declarations, Blender background execution and folder metadata. Confirm existing assets and settings are unchanged. |
| 1. Android baseline | Open the template in the pinned editor, verify tool paths and build for a test phone | Clean compilation, successful install and launch, Mobile URP confirmed, pause/resume works and baseline performance recorded |
| 2. Player | Test third-person movement, then camera and interaction with placeholders | Touch controls work together, collisions hold and input resets after interruption |
| 3. Farm | Agree on starting resources and farming rules, then test planting, growth, harvest, storage and saving | Reach a first harvest from the agreed starting state. Verify stored quantities after restart. |
| 4. Residents and town | Explore both environments, talk to NPCs and receive orders from visitors at the farm | A farm visitor's multi-product request retains its quantities and town address across travel and reload |
| 5. Driving and delivery | Agree on controls, test truck driving, then loading, travel and delivery to homes and shops | Cargo survives travel. Invalid handovers preserve goods. Each completed delivery pays once across restart. |
| 6. Business growth | Test land purchases, crop unlocks, equipment, facility upgrades and production capacity | Complete an order and reinvest on a phone. Verify visible farm changes, capacity, balances and ownership after reload. |
| 7. Map | Switch between direct play and an isometric overview of both environments | Check unlocked and available areas before and after expansion. Verify input isolation, return to play and frame time. |
| 8a. Quests | Main and side quests, rewards and level objectives | Verify a main quest advances progress, a side quest grants its reward and repeated events never duplicate credit |
| 8b. Campaign | Agree on level requirements and ending, then introduce new crops, customers, larger orders and upgrades | Play through the agreed ending and verify a completed save can access an added test level |
| 9. Daily goals | Define reset rules, then add challenges, streaks and claims | Simulate midnight, missed days, offline restart and repeated claims |
| 10. Release | Tune assets, review identity and signing, profile and regression test | Verify fresh install and save upgrade on target devices, including sustained play and low-memory recovery |
| 11. Future updates | Extend levels, features or locations as agreed | Load earlier saves and verify earned progress, prior completion and access to new content |

## Art milestones

After movement works and asset creation is authorized, test one Blender export in Unity. Verify scale, silhouette, pivot and material cost on the phone. Repeat with one rigged character before producing batches. Recheck performance as placeholders are replaced.

## Next checkpoint

The separate visual foundation is ready for review. In Unity 6000.7.0f1 on Windows the editor builder imported 22 village FBXs, created 23 model prefabs including Sprout, and reopened FarmingLand and Town individually. Missing-script, mesh and sprite checks passed across 386 farm and 330 town transforms. Camera captures at 1280 by 720 and 1600 by 720 are in Previews. An initial additive lighting test overexposed both views. The final renders use isolated scenes.

These are Edit Mode visual checks. The stationary player, HUD controls and sample values do not implement gameplay. Verify safe areas, shadows, memory, frame times and pause/resume in an Android test build. Test truck clearance when vehicle dimensions and controls are agreed. The WorldMap plan is in ARCHITECTURE.md.

Phase 1 is pending. Choose a reference phone and confirm the intended Android application ID before distributing builds. The current identifier is the URP template default. No Unity build or device test was performed during foundation setup.

## MainGame playtest

The starter chapter covers planting, watering, harvesting, a visitor order, a workshop, production, a truck, a shop delivery and land expansion. The reward for each step is claimed on the task card. The chapter ends at the first expansion. The complete campaign and daily activities remain open.

The standalone FarmChecks harness passed 28 checks, including repeated claims and cargo payments. Unity Play Mode verified the task and order panels, restored planting credit, a blocked fence crossing and both directions through the garden gate using Tools > Farm > Check garden gate. Still test a full inventory, saving and reopening during growth, switching customers, placing near boundaries and driving to town. Keep mobile acceptance open until touch, resume and frame time are measured on Android.

### Visitor and gathering checks

All 39 standalone checks passed. In MainGame, observed Pip approach, idle and post a wheat order, verified the guide selector and saw the pending order restored after restart. Tools > Farm > Check visits and trees passed with temporary data for all three routes, payments, returns and both tree types. The check samples route positions. Android touch, performance, and routing around arbitrary user buildings remain unverified.
