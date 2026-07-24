### Task 2: Scaffold com.immrsiv.vive-vrbase

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/package.json`
- Create: `Packages/com.immrsiv.vive-vrbase/Runtime/Immrsiv.VRBase.asmdef`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Immrsiv.VRBase.Editor.asmdef`

**Interfaces:**
- Consumes: nothing.
- Produces: assemblies `Immrsiv.VRBase` (runtime) and `Immrsiv.VRBase.Editor` (editor-only) that later tasks put code into; the package.json `samples` entry "VR Project Settings" that Task 4 fills and Task 9 imports.

- [ ] **Step 1: Write package.json**

`Packages/com.immrsiv.vive-vrbase/package.json`:
```json
{
  "name": "com.immrsiv.vive-vrbase",
  "version": "1.0.0",
  "displayName": "Immrsiv Vive VR Base",
  "description": "Internal VR base template: XR package prerequisites, ready-made VR prefabs (Environment, Grabbable, ViveRig) and a project setup window for Vive OpenXR development.",
  "unity": "6000.3",
  "dependencies": {
    "com.unity.xr.management": "4.5.4",
    "com.unity.xr.interaction.toolkit": "3.3.2",
    "com.unity.xr.hands": "1.7.3",
    "com.unity.xr.openxr": "1.16.1",
    "com.unity.inputsystem": "1.19.0",
    "com.unity.render-pipelines.universal": "17.3.0"
  },
  "samples": [
    {
      "displayName": "VR Project Settings",
      "description": "URP pipeline assets, renderers and volume profile preconfigured for VR (PC + Mobile).",
      "path": "Samples~/VR Project Settings"
    }
  ]
}
```

- [ ] **Step 2: Write the runtime asmdef**

`Packages/com.immrsiv.vive-vrbase/Runtime/Immrsiv.VRBase.asmdef`:
```json
{
  "name": "Immrsiv.VRBase",
  "rootNamespace": "Immrsiv.VRBase",
  "references": [
    "Unity.XR.Interaction.Toolkit",
    "Unity.InputSystem"
  ],
  "autoReferenced": true
}
```
(References cover the two migrated scripts: `TeleportActivatorController` uses `UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor`; both use `UnityEngine.InputSystem`.)

- [ ] **Step 3: Write the editor asmdef**

`Packages/com.immrsiv.vive-vrbase/Editor/Immrsiv.VRBase.Editor.asmdef`:
```json
{
  "name": "Immrsiv.VRBase.Editor",
  "rootNamespace": "Immrsiv.VRBase.Editor",
  "references": [
    "Unity.XR.Management",
    "Unity.XR.Management.Editor",
    "Unity.XR.OpenXR",
    "Unity.XR.OpenXR.Editor",
    "Unity.XR.CoreUtils",
    "Unity.XR.CoreUtils.Editor",
    "Unity.RenderPipelines.Core.Runtime",
    "Unity.RenderPipelines.Universal.Runtime"
  ],
  "includePlatforms": ["Editor"],
  "autoReferenced": true
}
```

- [ ] **Step 4: Verify Unity imports the package and compiles**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -logFile Logs\task2.log; $LASTEXITCODE`
Expected: exit 0, and `Select-String Logs\task2.log -Pattern 'error CS|Compilation failed'` finds nothing. `packages-lock.json` now lists `com.immrsiv.vive-vrbase` with `"source": "embedded"`.

- [ ] **Step 5: Commit**

```powershell
git add Packages/com.immrsiv.vive-vrbase Packages/packages-lock.json
git commit -m "Scaffold com.immrsiv.vive-vrbase package with XR dependencies"
```

---

