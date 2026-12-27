# Kindle Fall: Shadows of the Kyber Core
## Standalone Quest project foundation

This is a new Godot 4 / OpenXR project in its own folder, separate from the browser prototype.

### Target devices
- Meta Quest 2 minimum performance target
- Meta Quest Pro
- Meta Quest 3
- Meta Quest 3S
- Compatible future Quest headsets, subject to runtime compatibility

### Included in this first prototype
- OpenXR startup scaffold and tracked headset/controllers
- Basic locomotion and smooth turning
- Procedural Stratos outpost
- Personal-home placeholder
- Five planet destination holograms
- Local JSON save/load for discovered destinations
- Desktop preview controls when no OpenXR runtime is available
- No network dependency for the prototype scene

### Desktop preview
WASD moves, arrow keys turn, E interacts/enters home, N cycles destinations.

### Build
1. Install Godot 4.x and its Android export templates.
2. Open this folder's project.godot.
3. Run in desktop mode to inspect the prototype.
4. Configure the Android SDK/JDK in Godot editor settings.
5. Configure an Android export preset with OpenXR enabled, export an APK, and test it on a Quest headset.

### Honest build status
This repository contains source code, not an exported APK. The latest source changes have not been parsed or run in Godot in this environment. A configured Android export toolchain, OpenXR validation, Quest 2 performance profiling, and physical headset testing are still required. This is an unverified foundation prototype, not a tested Quest build or the complete planned game.

### Planned milestones
1. Stabilize OpenXR startup, controller bindings, comfort options, and Android export.
2. Expand Stratos with streamed exploration, day/night, and weather.
3. Add offline NPC schedules, friendly droid companions, wildlife, and discoveries.
4. Build the home editor, furniture catalog, and local persistence.
5. Add spacecraft interiors, takeoff/landing, navigation, and planet travel.
6. Expand the planet catalog and environmental variety.
7. Add optional online social rooms separately from offline gameplay.
8. Profile and scale visuals separately for Quest 2 and newer headsets.

The project prioritizes peaceful exploration, building, discovery, and social play.


## Visual direction and multiplayer
See [BUILD_STATUS.md](docs/BUILD_STATUS.md) for the source/runtime validation split and [VISUAL_AND_MULTIPLAYER_DESIGN.md](docs/VISUAL_AND_MULTIPLAYER_DESIGN.md) for the cinematic art direction, headset-specific visual budgets, offline-first networking architecture, private room design, and two-headset acceptance tests. Online multiplayer is designed but not yet implemented or tested.
