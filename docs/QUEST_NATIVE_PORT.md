# Kindle Fall: Shadows of the Kyber Core
## Quest native port blueprint

**Status:** architecture and source audit only. This document is not a native Android project and does not produce an APK.

## What exists today

The current source is a browser game built with Three.js:
- `game.js` creates a `THREE.WebGLRenderer`, drives the render loop, and requests an `immersive-vr` WebXR session from the browser.
- `gfx.js`, `maps.js`, and `world.js` generate geometry, materials, skies, environments, the small planetary travel scene, ship cockpit, and home furnishing scene in JavaScript.
- `audio.js` synthesizes sound through the Web Audio API.
- Progress is stored in browser `localStorage` under `kindlefall.v1`.
- Three.js is vendored locally in `three.module.js` and `three.core.js`.

This is a useful prototype, but it is not a standalone Quest application. The current repository has no Android Gradle project, native activity, OpenXR runtime integration, Quest manifest, or APK build pipeline. A simple WebView APK would only wrap a web page and would not, by itself, provide the native OpenXR integration needed for a dependable standalone VR release.

## Recommended native direction

Build a native headset client with **Unity + OpenXR**, using the Meta XR integration for Quest-specific device features. Port the existing game systems and procedural art rather than trying to treat the current web page as a finished native app.

Keep the existing JavaScript project as the reference prototype until each replacement subsystem has been implemented and tested in the native client.

### Native application layers

1. **Platform and XR**
   - Android application lifecycle and Quest package configuration.
   - OpenXR session, headset pose, controller input, hand tracking where supported, and recentering.
   - Quest 2 as the minimum performance target; enable higher-quality settings on Quest Pro, Quest 3, Quest 3S, and compatible later devices.
   - Correct pause/resume handling when the user opens the system menu or removes the headset.

2. **Rendering and world streaming**
   - Port the generated environment concepts into native meshes, materials, and prefabs.
   - Use baked lighting where practical, GPU instancing, occlusion culling, level-of-detail groups, and bounded texture sizes.
   - Load nearby world sections and release distant sections to control memory use.
   - Maintain a stable headset frame rate; quality must scale down before frame timing becomes unstable.

3. **Offline world and exploration**
   - Make the home planet, explorable locations, spacecraft travel, home interior, and friendly NPC routines available without a network connection.
   - Keep world definitions and procedural generation deterministic so a saved location can be recreated.
   - Treat multiplayer as a separate online layer. The offline experience must not wait for a server.

4. **Player data and saves**
   - Replace direct browser `localStorage` calls with a platform-independent save interface.
   - Store player settings, selected appearance, home layout, droid configuration, discovered locations, and local world progress in app-private storage.
   - Use versioned save data and migrations so future updates do not erase older saves.
   - Save atomically and keep a recoverable backup.

5. **Comfort and accessibility**
   - Seated and standing play, adjustable player height, left-handed controls, snap or smooth turning, recentering, and configurable movement speed.
   - Optional vignette and reduced-motion settings.
   - Avoid forcing rapid camera motion during travel; provide a comfortable travel mode.

6. **Online services**
   - Multiplayer rooms, friend invitations, and shared-world synchronization are optional online services.
   - Detect offline state and return to the local world cleanly.
   - Never make core offline exploration, home editing, or local saves depend on a network request.

## Port sequence

### Phase 1: native foundation
- Create the Unity Android project and OpenXR configuration.
- Add Quest package metadata, application icon, splash screen, and device capability checks.
- Build a minimal native scene that starts, pauses, resumes, and exits correctly on Quest.
- Confirm controller tracking and headset recentering on a physical headset.

### Phase 2: offline vertical slice
- Port one small section of Stratos, the player's home, one friendly NPC, and a simple local save.
- Confirm the slice launches in airplane mode after installation.
- Test save/load after force-closing and relaunching the app.
- Profile on a real Quest 2 before expanding content.

### Phase 3: world systems
- Add the remaining offline environments, exploration travel, ship controls, home customization, droid builder, and friendly NPC schedules.
- Add content streaming and memory budgets.
- Keep each feature usable without an account or internet connection.

### Phase 4: device scaling and release
- Test Quest 2 first, then validate higher-quality device profiles on Quest Pro, Quest 3, and Quest 3S.
- Test installation, updates, permissions, suspend/resume, thermal behavior, and long sessions.
- Produce a signed release APK only after a real-device test pass.

## Acceptance checklist

- [ ] Installs as a standalone Quest application.
- [ ] Opens directly from the Quest app library.
- [ ] Starts and remains playable with Wi-Fi disabled.
- [ ] Head tracking and controller input work through OpenXR.
- [ ] Local saves survive app restart and device reboot.
- [ ] Offline world, home, and exploration features do not call a server.
- [ ] Quest 2 performance is measured on physical hardware.
- [ ] Higher-end headset profiles are tested separately.
- [ ] APK is signed, installable, and accompanied by a build/version record.

## Important distinction

A Quest Browser WebXR build and a native OpenXR APK are different deliverables. The current branch is the source prototype and migration reference. No native APK has been built or tested yet.
