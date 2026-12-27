# Project audit and delivery milestones

## Repository inspected

Target branch: `quest-standalone-app`

The repository contains two distinct codebases:
- The original root-level project is a browser/Three.js/WebXR prototype with JavaScript modules and bundled Three.js files.
- `quest-standalone/` is the separate Godot 4 / OpenXR standalone Quest conversion foundation. This is the branch and folder being extended for native Quest delivery.

No production art/model/texture/audio asset library is currently present under `quest-standalone/`. Its world is assembled from primitive Godot meshes and procedural materials. The current art is a greybox/prototype, not film-quality production art.

## Current source implementation

- OpenXR interface initialization, XR origin, camera, and controller nodes.
- Basic stick movement and smooth turning source.
- A procedural Stratos outpost, simple home shell, distant settlement silhouettes, landing pad, and friendly helper droid.
- Five named planet destination entries and hologram markers: Stratos, Veyra, Nivara, Kharos, and Pelagia.
- A source-level day/night cycle that changes sun direction/energy, ambient lighting, fog color, and sky colors.
- Six simple furnishing types that can be placed from the home mode.
- Local JSON persistence for discoveries and placed furnishings.
- Desktop preview key bindings.

These are source-level claims only. Godot is not installed in the current build environment, so import/parse/runtime validation has not been completed.

## Missing compared with the requested two-part scope

- High-detail original PBR art, characters, creatures, environments, ships, interiors, animation, and sound.
- Complete galaxy/planet data, streamed world regions, biomes, settlements, interiors, missions, secrets, weather simulation, and wildlife.
- Character creator and appearance inventory.
- Full spacecraft interiors, flight physics, takeoff/landing, hyperspace transitions, navigation routes, and stations.
- Full multi-floor building editor, room/garage/workshop systems, 1,500-item furnishing catalogue, and functional fabrication workbench.
- Large modular droid catalogue and working droid construction/assignment.
- NPC schedules, dialogue, social systems, and companions.
- Ground vehicle and spacecraft interaction/customization.
- Profile, inventory, build, vehicle, and progression save architecture beyond the small discovery/furnishing save.
- Online public/private rooms, join codes, invites, player replication, reconnect behavior, and real two-headset testing.
- Device detection, Quest-specific quality tiers, dynamic resolution, foveation integration, comfort settings, and performance profiling.
- Android export preset, signing setup, APK, installation, and headset validation.

## Delivery milestones

1. **Build integrity:** install/pin Godot 4.x, import the project, fix all parser/runtime issues, and add a repeatable headless validation job.
2. **Quest boot slice:** configure Android/OpenXR export, generate an APK, install on Quest 2, verify tracking/input, and profile stable frame pacing.
3. **Stratos vertical slice:** replace primitive greybox with an original cohesive art kit; build a landing area, settlement, home interior, day/night, weather, and a friendly NPC/droid.
4. **Offline systems:** profile/save architecture, interaction framework, home construction, furniture catalogue, droid builder, NPC schedules, and vehicle interactions.
5. **Planet and ship loop:** data-driven planets, region streaming, spacecraft interior and safe travel/navigation, landing and discovery loop.
6. **Online friends proof:** backend/transport selection after compatibility review; private room codes, presence, shared exploration, reconnect, and two-headset tests. Offline mode must remain independent.
7. **Device tiers and content expansion:** Quest 2 baseline first; then higher visual settings on supported newer headsets, followed by content and regression testing.

## Scope and honest delivery rule

This branch is the intended native Quest project. Do not label a feature complete because it appears in a design document or has a menu label. A feature is complete only when implemented, run, and tested on its target. A standalone APK is not delivered until it is actually exported and installation-tested.
