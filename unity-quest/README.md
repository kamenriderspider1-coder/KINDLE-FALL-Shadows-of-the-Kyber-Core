# KINDLE FALL: SHADOWS OF THE KYBER CORE
## Unity Quest implementation foundation

This is a **new Unity implementation track** on branch `unity-quest-foundation`. It preserves the existing Godot project and does not overwrite it.

### Target devices and independent graphics profiles
`Assets/Scripts/DeviceGraphicsProfiles.cs` contains four separately tunable profiles:
- Quest 2: conservative mobile baseline.
- Quest Pro: higher render scale, lighting and shadows.
- Quest 3: highest render scale, LOD distance and shadow budget.
- Quest 3S: its own balanced profile, not copied from Quest 3.

The runtime attempts model-name detection. If the Android runtime reports an unknown model string, it falls back to the Quest 2 safe profile. Confirm detection strings and tune frame pacing on each physical headset before treating the profiles as validated.

### Fabrication system foundation
- 1,000 catalog configurations are generated lazily from 10 categories × 10 construction archetypes × 10 finishes. The catalog definitions do not load 1,000 meshes into memory.
- Six material tiers are defined, including Eternal Core Composite with infinite durability and an indestructible flag enforced by the damage API.
- Manufacturing is a visible timed process on a physical surface, with progress events and a finished object left on the bench.
- Manufactured objects can be picked up, configured, installed with overlap collision checks, and persisted locally as JSON.

**Important asset limitation:** this starter creates a generic 3D fabrication placeholder. It does not yet contain 1,000 individually modeled, textured, thumbnail-ready assets. Each catalog configuration needs a real prefab/model and thumbnail assignment. The current generic cube is a test stand-in, not final art.

### VR input foundation
Packages include Unity OpenXR, XR Interaction Toolkit, XR Hands and Input System. The Stratos boot scene now creates a runtime tracked head camera, controller anchors/rays, left-stick locomotion, right-stick smooth turning, sprint, jump, controller grip pickup, trigger ray interactions, and XR Hands pinch-ray interaction. The Editor setup script assigns the Android OpenXR loader, enables XR initialization on startup, configures ARM64/IL2CPP and attempts to enable available Quest/Touch/hand OpenXR features by their feature type names.

This is still a first compatibility layer, not a finished XRI interaction rig. Full XR UI input, robust controller/hand modality switching, two-hand manipulation, teleport mode, seated calibration, haptics and headset validation remain open work. The OpenXR feature configuration must be inspected in Unity Project Settings and validated against the installed package version.

### Build prerequisites
- Unity 2022.3 LTS (or a compatible supported Unity editor).
- Android Build Support, SDK/NDK and OpenJDK modules.
- Install Meta XR All-in-One SDK from Meta's official package distribution if using Meta-specific features beyond OpenXR/XR Hands.
- Configure OpenXR Android, Meta Quest support feature group, ARM64, IL2CPP, Vulkan (or validated GLES fallback), and package identifier in Project Settings.
- Create the XR Origin scene and wire the scripts to their serialized references.
- Build an Android APK, install on Quest 2, then profile each headset independently.

### Branded Stratos starter scene
The runtime workshop UI now displays the official title, **KINDLE FALL: SHADOWS OF THE KYBER CORE**, with a Stratos fabrication subtitle. A lightweight continuous day/night cycle is started automatically in the boot scene. Its default full cycle is 12 real-world minutes and it updates directional sunlight, ambient light and fog without requiring per-frame asset loading.

### Current status
This is source scaffolding with an initial Quest OpenXR runtime/input layer, **not yet a verified APK**. No Unity editor/build runner or physical Quest is available in this automation. The existing Godot APK pipeline is separate and its most recent run failed during export because Godot reported export-preset configuration errors. The Unity branch needs its own licensed Unity build environment before an APK can be produced.

### Next implementation gates
1. Import packages and compile all C# scripts in Unity.
2. Build and validate XR Origin, controller actions, hand tracking and auto-switching.
3. Build the actual workbench tablet UI and asset-backed catalog.
4. Author/stream real item prefabs and thumbnails, including category-specific placement rules.
5. Add household device behaviors, access permissions, elevators, smart glass and camera monitors.
6. Add save migration/versioning and restore validation.
7. Build APK and test Quest 2 first, then Pro, 3 and 3S.
