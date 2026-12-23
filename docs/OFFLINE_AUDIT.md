# Offline and Quest readiness audit

Audit target: `quest-native-foundation` branch, based on the source currently present in this repository.

## Confirmed from source

| Area | Current implementation | Native/offline implication |
|---|---|---|
| Rendering | Three.js WebGL renderer in `game.js` | Rendering and XR lifecycle need a native client port for a true OpenXR app. |
| VR entry | Browser `navigator.xr.requestSession('immersive-vr', ...)` | Depends on a headset browser exposing WebXR. This is not native OpenXR integration. |
| Graphics library | Local `three.module.js` and `three.core.js` | The core 3D library is vendored locally. |
| Environment assets | Procedural geometry, canvas textures, and generated skies in JavaScript | No large external art pack is required for the audited world-generation path. |
| Audio | Web Audio API oscillators, filters, and generated noise | Must be reimplemented with a native audio system during the native port. |
| Save data | Browser `localStorage`, key `kindlefall.v1` | Saves belong to the browser profile and are not yet managed by an Android app save layer. |
| World travel | `world.js` includes six world IDs and a simple spacecraft travel scene | A basic prototype exists; it is not the larger multi-planet design specification. |
| Home | Basic room and a small set of procedural furniture pieces | A starting point only; not the requested full-scale building catalog. |
| Network use | No game-data fetch call or remote asset dependency was found in the inspected gameplay modules; the Google Fonts stylesheet has been removed. | The audited prototype assets are local/generated. A web server is still needed to open the module-based app, and browser offline relaunch is not yet packaged as a PWA. |
| Multiplayer | README says online multiplayer is not built | Shared rooms require a separate service and should remain optional. |

## Offline blockers and work

1. **Browser launch/caching:** the module-based page still needs a web server or hosted origin. It has no service worker/PWA cache, so this change does not make the browser version independently installable or guarantee offline relaunch.
2. **Browser-owned saves:** introduce a versioned save adapter for the native client. Do not rely on a browser profile as the long-term Quest save system.
3. **WebXR dependency:** the current VR path is browser WebXR. A standalone native release needs an OpenXR client and Quest Android packaging.
4. **Device performance:** the README records only emulated Quest 2 VR checks and says real Quest 2 frame rate has not been measured. Physical-device profiling is mandatory.
5. **Content scale:** current source has six world identifiers, a basic home, and a small procedural furnishing set. This is not yet the full planet, furniture, droid, and vehicle scope described in the design brief.

## Safe first native slice

The first port milestone should focus on non-combat systems:
- Launch/menu and comfort settings.
- Stratos exploration scene and basic locomotion.
- Spacecraft cockpit and non-combat travel between existing prototype locations.
- Home interior and placement/removal of the current furniture types.
- Friendly NPC interaction.
- Local save/load with airplane-mode verification.

Combat-oriented systems are outside the scope of this port milestone.

## Verification still required

- Build and install on a physical Quest 2.
- Launch after installation with Wi-Fi disabled.
- Verify save/load after a force-close and headset restart.
- Record frame timing, memory use, and thermal behavior during a sustained session.
- Validate each additional headset separately rather than assuming identical performance.
