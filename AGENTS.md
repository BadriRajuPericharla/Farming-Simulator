# Working in this repository

## Scope and design decisions

- Treat PROJECT_VISION.md as the agreed concept. Architecture and roadmap proposals guide future work. A documentation task authorizes documentation changes only.
- Keep the game single-player and Android-first. Residents visit the farm to place orders. Players drive deliveries to town homes and shops. The overhead map represents both environments.
- Discuss open mechanics before implementing the affected system. Keep example quantities and test fixtures separate from game defaults. Record agreed decisions in the vision and update affected tests and plans.
- Preserve the finite campaign ending and existing player progress when extending content.

## Development workflow

- Read PROJECT_VISION.md, ARCHITECTURE.md and DEVELOPMENT_ROADMAP.md first. Work on the requested phase only. Keep changes small enough to test independently.
- Use Unity 6000.7.0f1 and the existing URP and Input System setup. Ask before changing packages, rendering settings or editor version unless the task already authorizes it.
- Check Git status first. Preserve unrelated work. Keep generated Library, Temp, Logs and IDE files out of changes.
- Put game assets in Assets/_Game. Move assets through Unity when possible and preserve their .meta GUIDs. Remove a leaf folder's .gitkeep when real content replaces it.
- Write readable C# with descriptive names, short methods and explicit dependencies. Prefer private serialized fields for Inspector references. Keep UnityEditor dependencies out of player builds. Add assembly definitions when needed for test discovery or meaningful isolation.
- Keep touch input usable from the first playable build. Avoid scene searches, repeated component lookups and temporary allocations in hot loops. Measure performance on Android.
- Use Codex for scoped development and reviewed automation. For manual and AI-assisted art, match the chubby characters, rounded forms, bright colors and playful motion in the vision. Check readability from third-person and overhead views.
- For authorized Blender work, review AI-generated scripts before execution. Use background mode with factory startup, explicit input/output paths and a nonzero Python error exit code. Preserve original sources. Check scale, pivots, normals, material count and phone readability before accepting exports.
- Test rules in EditMode and scene behavior in PlayMode. Include failure paths and repeated actions. Verify touch, pause/resume and performance on Android when affected. Record what passed, what failed and what could not run. Leave the phase open if its exit checks are incomplete.
- Review the final diff and untracked files. Update the roadmap when evidence supports completion. Document architectural decisions when boundaries change.
