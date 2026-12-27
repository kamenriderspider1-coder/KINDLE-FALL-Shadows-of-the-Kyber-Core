# Kindle Fall: Shadows of the Kyber Core
## Standalone Quest project foundation

This is the native Godot 4 / OpenXR project in `quest-standalone/`. The original browser/Three.js prototype at the repository root is preserved.

### Target devices
- Meta Quest 2 minimum standalone target
- Meta Quest Pro
- Meta Quest 3 and 3S
- Compatible future Quest headsets, subject to OpenXR/runtime compatibility

### Implemented in source
- OpenXR initialization scaffold, XR origin, headset camera, and controller nodes
- Basic stick locomotion and smooth turning source
- Procedural Stratos outpost, landing pad, distant settlement silhouettes, and friendly helper droid
- Walk-in Stratos home shell with a doorway and six simple furnishing types
- Day/night cycle changing sun direction/energy, ambient lighting, fog, and sky colors
- Five destination entries and hologram markers: Stratos, Veyra, Nivara, Kharos, and Pelagia
- Local JSON persistence for discoveries and placed home furnishings
- Desktop preview bindings: WASD, arrow keys, E, N, H, and F

These are source-level features. They are not yet confirmed working in the Godot runtime or on a Quest headset.

### Desktop preview controls
- WASD: move
- Arrow keys: turn
- E: enter/leave home or interact
- N: cycle destination selection
- H: toggle home mode
- F: place the next furnishing while in home mode

### Automated validation
The GitHub Actions workflow `.github/workflows/quest-godot-validation.yml` imports the project with Godot 4.3.0 and attempts a short headless main-scene run on changes to this folder. A green CI run is a useful source validation check, but it does not replace OpenXR testing on a physical headset.

### Automated Quest APK export

The `.github/workflows/quest-android-apk.yml` workflow builds a debug-signed ARM64 Android APK using Godot 4.3.0, Android SDK 34, and the Quest Android export preset. Run it from GitHub Actions with **Build Quest Android APK → Run workflow**, or push a change under `quest-standalone/`. When the job succeeds, open the workflow run's **Artifacts** section and download `KINDLE-FALL-Quest-APK`.

The APK is a development build signed with a temporary debug key. It is intended for sideloading/testing, not store release. OpenXR startup and controller tracking still require testing on a physical Quest headset. The project currently uses the Godot Mobile renderer for the Android XR target.

### Build a Quest APK locally
1. Install Godot 4.3.0 and the matching Android export templates.
2. Open this folder's `project.godot` in Godot.
3. Configure the Android SDK and JDK in Editor Settings.
4. Configure the Android export preset and verify the OpenXR Android plugin/runtime setup.
5. Export an APK, install it on Quest 2, and verify tracking, controller input, comfort, and frame pacing.

### Honest delivery status
No APK has been exported yet. Android export configuration, Quest installation, controller binding verification, 72 FPS profiling on Quest 2, and newer-headset testing remain incomplete. The current environment could not run the Godot editor directly. Do not treat a successful desktop/headless check as proof that a standalone Quest build is ready.

### Next milestones
1. Validate/import the project and repair any Godot parser/runtime errors found by CI.
2. Configure Android/OpenXR export and produce the first installable APK.
3. Test Quest 2 boot, tracking, controls, comfort, and stable frame pacing.
4. Replace primitive greybox environment with original high-quality assets and expand Stratos.
5. Build out offline home construction, furnishing, friendly droids/NPCs, vehicles, and planet travel.
6. Add optional online friend rooms without making solo gameplay depend on a network connection.
7. Add per-headset visual quality tiers and validate each supported headset.

The project prioritizes exploration, building, discovery, and social play. Combat/weapon gameplay is outside the implementation scope here.

## Visual direction and multiplayer
See [BUILD_STATUS.md](docs/BUILD_STATUS.md), [PROJECT_AUDIT_AND_MILESTONES.md](docs/PROJECT_AUDIT_AND_MILESTONES.md), and [VISUAL_AND_MULTIPLAYER_DESIGN.md](docs/VISUAL_AND_MULTIPLAYER_DESIGN.md) for the current source/runtime split, audit, art direction, offline-first networking plan, and two-headset acceptance tests. Online multiplayer is designed but not yet implemented or tested.
