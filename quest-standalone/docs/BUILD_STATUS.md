# Build status

## Implemented in source (runtime validation pending)
- [x] Separate Godot 4 project folder, isolated from the browser prototype
- [x] OpenXR initialization scaffold and tracked headset/controller nodes
- [x] Basic stick locomotion and smooth turning source
- [x] Procedural Stratos outpost, home shell, destination holograms, landing pad, and helper droid
- [x] Stratos day/night lighting, ambient-light, fog, and sky-color cycle
- [x] Five named destination entries: Stratos, Veyra, Nivara, Kharos, Pelagia
- [x] Local JSON save/load for discoveries and placed home furnishings
- [x] Six simple home furnishing types with desktop and controller-trigger placement paths
- [x] Desktop preview bindings in source (WASD, arrows, E, N, H, F)

## Not implemented yet
- [ ] Godot editor import and GDScript parse validation (automated GitHub Actions workflow added; awaiting a successful run)
- [ ] Android export preset, signing configuration, and export toolchain
- [ ] Exported standalone APK
- [ ] Quest 2 installation and controller-binding test
- [ ] Quest 2 72 FPS profiling, thermal testing, and comfort review
- [ ] Quest Pro / Quest 3 / Quest 3S validation and per-device quality tiers
- [ ] Original production-quality character, environment, spacecraft, wildlife, and interior art assets
- [ ] Full planet streaming, physical ship flight, takeoff/landing, and hyperspace travel
- [ ] Full home editor, room construction, large furniture catalogue, and workbench fabrication
- [ ] Functional modular droid construction and NPC routines
- [ ] Vehicle driving/piloting systems
- [ ] Online room service, invites, avatar replication, and two-headset network test
- [ ] Hand-tracking support, accessibility/comfort settings, and remappable in-headset controls

## Validation note

The source additions above have not been run in Godot in this environment because the Godot editor/CLI is not installed here. They are source-level changes, not proof of runtime behavior. No APK is present and no Quest headset test has been performed.
