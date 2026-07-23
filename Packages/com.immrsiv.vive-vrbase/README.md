# Immrsiv Vive VR Base

Internal base package for Vive OpenXR development (Unity 6000.3 + URP).

## Start a new project from the template (recommended)
1. Fork/clone the VRBaseTemplate repository.
2. Open it with Unity 6000.3.19f1. Done — everything below is already configured.

## Add to an existing Unity 6 URP project
1. Package Manager → **+** → *Install package from git URL…*
   `https://github.com/LDRSG/VRBaseTemplate.git?path=Packages/com.immrsiv.vive-vrbase`
2. The **VR Base Setup** window opens (or use menu **Immrsiv → VR Base Setup**).
3. Click **Fix All** and follow the prompts (installing the Vive package and
   changing the input handler each trigger a reload/restart — reopen the window
   and continue until everything is green).

## What you get
- UPM dependencies: XR Plugin Management 4.5.4, XR Interaction Toolkit 3.3.2,
  XR Hands 1.7.3, OpenXR 1.16.1, Input System, URP.
- VIVE OpenXR Plugin 2.5.1 installed from this repository's internal copy
  (never from Vive's GitHub).
- Samples auto-imported: XRI Starter Assets + Hands Interaction Demo,
  XR Hands HandVisualizer, VIVE OpenXR Samples + Toolkits.
- Prefabs (drag into any scene): `Runtime/Prefabs/`
  - **ViveRig** — XR Origin with controllers, hand tracking, grabbing,
    teleport + continuous locomotion, controller/hand auto-switching.
  - **Grabbable** — physics hand-interaction demo objects.
  - **Environment** — ready test environment (racetrack terrain).
- Project configuration via the setup window: Linear color space, Input System,
  Android (minSdk 29 / ARM64 / IL2CPP / GLES3), OpenXR loader + Vive features,
  VR-tuned URP assets ("VR Project Settings" sample).
