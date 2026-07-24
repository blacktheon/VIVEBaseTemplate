# Immrsiv VR Base Template

**A complete, batteries-included VR development template for HTC Vive Focus 3 — fork it and build, or import one package into your own project and let the setup window do the rest.**

![Unity](https://img.shields.io/badge/Unity-6000.3.19f1-black?logo=unity&logoColor=white)
![URP](https://img.shields.io/badge/URP-17.3.0-1a7fc1)
![VIVE OpenXR](https://img.shields.io/badge/VIVE%20OpenXR-2.5.1%20(frozen%20copy)-6b4fbb)
![Platform](https://img.shields.io/badge/Target-Focus%203%20%C2%B7%20PC%20VR%20streaming-2ea44f)
![Internal](https://img.shields.io/badge/Use-Internal-orange)

This repository is two things at once:

1. **A ready-to-run VR project** — clone it, open it in Unity, press Play.
2. **The home of `com.immrsiv.vive-vrbase`** — a UPM package that turns *any* Unity 6 URP project into the same fully-configured VR setup with minimum clicks.

---

## 🚀 Two ways to start

### Option A — Fork the template (new projects)

```text
1. Fork or clone this repository
2. Open it with Unity 6000.3.19f1
3. Done. Every setting, package and sample is already in place.
```

### Option B — Import the package (existing Unity 6 URP projects)

```text
1. Package Manager → [+] → "Install package from git URL…"

   https://github.com/LDRSG/VRBaseTemplate.git?path=Packages/com.immrsiv.vive-vrbase

2. The VR Base Setup window opens automatically
   (or open it any time via  Immrsiv → VR Base Setup)

3. Click  Fix All  — twice (see below) — until every row is green
```

The setup window audits your project against this template's reference configuration and shows exactly what differs. **Nothing changes without a click.**

<p align="center">
  <img src="docs/images/vr-base-setup-window.png" width="720" alt="VR Base Setup window in a freshly-imported project: red rows are one Fix away, the Fix All button at the bottom fixes everything at once"/>
  <br/>
  <em>A freshly-imported project: each ❌ row shows current vs. expected state with its own <b>Fix</b> button —<br/>or press <b>Fix All</b> at the bottom and let it configure everything in one go.</em>
</p>

> **Why twice?** The first **Fix All** installs the VIVE OpenXR plugin, which triggers a script reload. The second pass imports the Vive samples and applies the remaining settings. If the *Active input handling* row was red, Unity also asks for one editor restart. Keep clicking **Fix All** until everything is ✅ — the window re-checks itself every time it regains focus.

---

## 📦 What you get

### Packages, resolved automatically

| Package | Version | How it's installed |
|---|---|---|
| XR Plugin Management | 4.5.4 | UPM dependency |
| XR Interaction Toolkit | 3.3.2 | UPM dependency |
| XR Hands | 1.7.3 | UPM dependency |
| OpenXR Plugin | 1.16.1 | UPM dependency |
| Input System | 1.19.0 | UPM dependency |
| Universal Render Pipeline | 17.3.0 | UPM dependency |
| **VIVE OpenXR Plugin** | **2.5.1** | **From this repo's frozen internal copy** — never downloaded from Vive's servers |

Plus five samples, imported for you by the setup window: XRI **Starter Assets** + **Hands Interaction Demo**, XR Hands **HandVisualizer**, and Vive **OpenXR Samples** + **OpenXR Toolkits**.

### Drag-and-drop prefabs

Find them under `Packages/Immrsiv Vive VR Base/Runtime/Prefabs/`:

| Prefab | What it does |
|---|---|
| **ViveRig** | Complete XR Origin: Focus 3 controllers, hand tracking with automatic controller ⇄ hand switching, ray + grab interactors, teleport (trigger-activated) and continuous locomotion, snap turn |
| **Grabbable** | Physics-based hand-interaction playground — mug, dice, door, steering wheel, buttons — using Vive's Realistic Hand Interaction |
| **Environment** | A ready outdoor test environment (racetrack, terrain, water) so you can be driving your rig around in seconds |

### Project configuration — the 13 checks

| ✅ | Check | Enforced state |
|---|---|---|
| 1 | VIVE OpenXR Plugin | 2.5.1 installed from this repository (URL derived automatically — works from GitHub *and* local clones) |
| 2 | Package samples | All five samples imported |
| 3 | Sample materials | All imported sample materials use URP shaders (re-imports samples if built-in Standard materials are detected — no pink objects) |
| 4 | Preset Manager | XRI Left/Right controller presets registered as defaults with Left/Right filters |
| 5 | Color space | Linear |
| 6 | Input handling | Input System Package (new) |
| 7 | Company name | Immrsiv *(your product name is left alone)* |
| 8 | Android player | minSdk 29 · ARM64 · IL2CPP · OpenGLES3 only (no Vulkan) · ASTC textures (Player **and** Build Settings) · Landscape Left |
| 9 | XR Plug-in Management | OpenXR loader enabled for both Standalone (PC streaming) and Android (headset) |
| 10 | OpenXR | VIVE XR Support feature group checked on both platforms · Single Pass Instanced / Multi-view render mode · Focus 3 / Cosmos controller + Hand Interaction profiles + Hand Tracking |
| 11 | XR Project Validation | Unity's own validation issues auto-fixed *(advisory)* |
| 12 | URP | VR-tuned pipeline assets wired into Graphics + every quality level — PC (HDR) and Mobile (MSAA 4×, HDR off) |
| 13 | Build target | Android suggested *(advisory — asks before switching)* |

---

## 🗂 Repository layout

```text
├─ Assets/                          The template project (scenes, imported samples, settings)
├─ Packages/
│  ├─ com.immrsiv.vive-vrbase/      ★ The distributable package
│  │  ├─ Runtime/Prefabs/           ViveRig · Grabbable · Environment
│  │  ├─ Runtime/Scripts/           Controller/hand switching, teleport activation
│  │  ├─ Editor/Setup/              The VR Base Setup window + 11 checks + batch CLI
│  │  └─ Samples~/                  "VR Project Settings" (URP assets for consumers)
│  └─ com.htc.upm.vive.openxr/      Frozen VIVE OpenXR 2.5.1 (internal copy)
├─ docs/superpowers/                Design spec & implementation plan
└─ .superpowers/sdd/                Execution audit trail (task reports, reviews)
```

---

## ⚠️ Notes & gotchas

- **Don't import the "VR Project Settings" sample inside this template project.** It exists for consumer projects (the setup window imports it there automatically). The originals already live in `Assets/Settings`; importing the copies here would create duplicate-GUID conflicts.
- **Editor streaming (PC VR):** the Standalone OpenXR loader + VIVE feature group are enabled so you can test via Vive streaming without leaving the editor.
- **Cloning is chunky (~1 GB):** the repo carries the frozen Vive plugin and template art. Package Manager clones it once per machine and caches it.
- **CI / automation:** every check is scriptable — see [CLAUDE.md](CLAUDE.md) for the batch-mode commands (`SetupCLI.RunChecks`, `SetupCLI.FixAll`, `ValidationCLI.ScanPrefabs`).

## 📚 More documentation

- Package details: [Packages/com.immrsiv.vive-vrbase/README.md](Packages/com.immrsiv.vive-vrbase/README.md)
- Design spec: [docs/superpowers/specs/](docs/superpowers/specs/)
- Implementation plan: [docs/superpowers/plans/](docs/superpowers/plans/)

---

<p align="center"><sub>Maintained by <b>Eugene</b> · Immrsiv · internal use</sub></p>
