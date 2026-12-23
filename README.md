# Kindle Fall: Shadows of the Kyber Core

A 3D browser prototype with an experimental headset-browser VR mode. The current project is the reference source for a planned standalone Meta Quest port.

## Current project status

**This branch is not yet a native Quest application and does not contain a ready-to-install APK.** The existing runtime uses Three.js, browser WebGL, browser WebXR, Web Audio, and browser `localStorage`. A native standalone release needs a separate Android/OpenXR client and real-headset testing.

## Browser prototype

The project uses locally included Three.js modules. Most scene geometry, materials, skies, and sound are generated in code.

To run on a computer, serve the folder with a local web server, for example:

```sh
python3 -m http.server
```

Then open `http://localhost:8000`. A headset-browser VR session requires a browser and secure hosting environment that support WebXR.

## Repository guide

- `game.js`: browser runtime, menus, player state, and browser WebXR integration.
- `gfx.js`: procedural geometry and visual materials.
- `maps.js`: generated environment maps and textures.
- `world.js`: prototype world locations, spacecraft travel, home interior, and furniture.
- `audio.js`: synthesized browser audio.
- `core.js`: shared game rules and simulation helpers.
- `tests/core.test.mjs`: Node.js tests for the pure JavaScript core.

## Quest port documentation

- [Native Quest port blueprint](docs/QUEST_NATIVE_PORT.md)
- [Offline and Quest readiness audit](docs/OFFLINE_AUDIT.md)

The native port plan targets Quest 2 as the baseline, with separately scaled profiles for Quest Pro, Quest 3, Quest 3S, and compatible future Quest devices. Offline exploration, home editing, friendly NPCs, and local saves are core requirements. Multiplayer is a separate optional online layer.

## Current limitations

- No Android Gradle project or native OpenXR client is present yet.
- No signed native APK has been produced or tested.
- Real Quest 2 performance has not been measured.
- The browser page now uses local system/serif font fallbacks and no longer requests Google Fonts. It still needs a web server/hosted origin and is not yet a PWA with offline caching.
- Browser saves remain in the browser profile.
- The existing prototype content is much smaller than the full planned world and customization catalog.

See the port blueprint for phased implementation and release acceptance checks.
