# Quest VR compatibility setup

## Runtime support layer added
- Runtime headset camera and controller pose tracking through Unity XR InputDevices.
- Left stick locomotion, right stick smooth turning, left-stick-click sprint.
- Right A confirms, right B invokes jump, left X opens character menu, left Y opens map.
- Controller grip attempts a physics pickup and releases on grip-up.
- Right A and trigger/controller rays, plus hand pinch rays, can invoke QuestWorldInteractable components. Fabrication catalog entries now have collider-backed interactables so the tablet list can be selected in VR.
- XR Hands subsystem is queried for thumb-tip/index-tip pinch input.
- Four independent graphics profiles remain in DeviceGraphicsProfiles.

## Android OpenXR loader
The Editor script at Assets/Editor/ConfigureQuestOpenXR.cs creates/updates Android XR Plug-in Management settings, assigns the Unity OpenXR loader and enables Initialize XR on Startup. It runs on Editor load and is also available under KINDLE FALL > Configure Quest OpenXR (Android).

## Required OpenXR feature validation
OpenXR feature settings are versioned provider assets and should be checked in the Unity Editor after package import. In Project Settings > XR Plug-in Management > OpenXR (Android), enable:
- Meta Quest Support
- Hand Tracking Subsystem
- Meta Hand Tracking Aim
- Oculus Touch Controller Profile
- Hand Interaction Profile

Then use Project Validation to resolve all Android/OpenXR warnings. Unity's official XRI hands sample requires OpenXR, XR Hands, XR Interaction Toolkit and the Quest feature group; see https://docs.unity.cn/Packages/com.unity.xr.interaction.toolkit@3.0/manual/samples-hands-interaction-demo.html

## Important limits
This is a first runtime input/rig foundation, not certification of headset compatibility. It does not yet provide full XRI grab interactables, a two-hand scale/rotate manipulator, teleport locomotion, UI raycaster integration, or a complete hand/controller modality manager. The runtime needs to be compiled in Unity and tested on each actual headset. The graphics numbers are targets, not measured results.
