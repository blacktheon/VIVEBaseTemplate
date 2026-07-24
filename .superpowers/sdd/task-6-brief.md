### Task 6: Player-settings checks (color space, input handler, Android)

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ColorSpaceCheck.cs`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/InputHandlerCheck.cs`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/AndroidPlayerCheck.cs`
- Modify: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCheck.cs` (uncomment registry entries)

**Interfaces:**
- Consumes: `SetupCheck` base from Task 5.
- Produces: `ColorSpaceCheck`, `InputHandlerCheck`, `AndroidPlayerCheck` classes registered in `SetupCheckRegistry.CreateAll()`.

- [ ] **Step 1: Write ColorSpaceCheck**

`.../Checks/ColorSpaceCheck.cs`:
```csharp
using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    public class ColorSpaceCheck : SetupCheck
    {
        public override string Label => "Color space: Linear";

        public override bool Evaluate(out string details)
        {
            details = $"Current: {PlayerSettings.colorSpace}, expected: Linear";
            return PlayerSettings.colorSpace == ColorSpace.Linear;
        }

        public override void Fix() => PlayerSettings.colorSpace = ColorSpace.Linear;
    }
}
```

- [ ] **Step 2: Write InputHandlerCheck**

`.../Checks/InputHandlerCheck.cs`:
```csharp
using System.Linq;
using UnityEditor;

namespace Immrsiv.VRBase.Editor
{
    public class InputHandlerCheck : SetupCheck
    {
        public override string Label => "Active input handling: Input System Package (new)";

        // 0 = Input Manager (old), 1 = Input System (new), 2 = Both
        static SerializedProperty GetProp(out SerializedObject so)
        {
            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First();
            so = new SerializedObject(asset);
            return so.FindProperty("activeInputHandler");
        }

        public override bool Evaluate(out string details)
        {
            var prop = GetProp(out _);
            details = $"Current: {prop.intValue} (0=old, 1=new, 2=both), expected: 1. Changing this requires an editor restart.";
            return prop.intValue == 1;
        }

        public override void Fix()
        {
            var prop = GetProp(out var so);
            prop.intValue = 1;
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }
    }
}
```

- [ ] **Step 3: Write AndroidPlayerCheck**

`.../Checks/AndroidPlayerCheck.cs`:
```csharp
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

namespace Immrsiv.VRBase.Editor
{
    public class AndroidPlayerCheck : SetupCheck
    {
        public override string Label =>
            "Android player: minSdk 29, ARM64, IL2CPP, GLES3 (no Vulkan), ASTC, Landscape Left";

        static SerializedProperty OverrideAppIdProp(out SerializedObject so)
        {
            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First();
            so = new SerializedObject(asset);
            return so.FindProperty("overrideDefaultApplicationIdentifier");
        }

        public override bool Evaluate(out string details)
        {
            var issues = new List<string>();
            if ((int)PlayerSettings.Android.minSdkVersion < 29)
                issues.Add($"minSdk {(int)PlayerSettings.Android.minSdkVersion} (want 29)");
            if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
                issues.Add($"architectures {PlayerSettings.Android.targetArchitectures} (want ARM64)");
            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP)
                issues.Add("scripting backend not IL2CPP");
            var apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            if (PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.Android) ||
                apis.Length != 1 || apis[0] != GraphicsDeviceType.OpenGLES3)
                issues.Add("graphics APIs not exactly [OpenGLES3] (remove Vulkan)");
            if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeLeft)
                issues.Add($"orientation {PlayerSettings.defaultInterfaceOrientation} (want LandscapeLeft)");
            if (OverrideAppIdProp(out _).boolValue)
                issues.Add("'Override default package name' is checked (want unchecked)");
            var formats = PlayerSettings.Android.textureCompressionFormats;
            if (formats.Length != 1 || formats[0] != TextureCompressionFormat.ASTC)
                issues.Add("texture compression not exactly [ASTC]");

            details = issues.Count == 0 ? "All Android player settings match."
                                        : "Wrong: " + string.Join("; ", issues);
            return issues.Count == 0;
        }

        public override void Fix()
        {
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)29;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                new[] { GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            var prop = OverrideAppIdProp(out var so);
            prop.boolValue = false;
            so.ApplyModifiedProperties();
            PlayerSettings.Android.textureCompressionFormats =
                new[] { TextureCompressionFormat.ASTC };
            AssetDatabase.SaveAssets();
        }
    }
}
```
(`TextureCompressionFormat` is `UnityEditor.TextureCompressionFormat`; `PlayerSettings.Android.textureCompressionFormats` writes the versioned `m_BuildTargetDefaultTextureCompressionFormat` field — value 3 = ASTC, matching this project. If that property doesn't exist in 6000.3, fall back to a SerializedObject edit of the same field.)

- [ ] **Step 3b: Write CompanyNameCheck**

`.../Checks/CompanyNameCheck.cs`:
```csharp
using UnityEditor;

namespace Immrsiv.VRBase.Editor
{
    public class CompanyNameCheck : SetupCheck
    {
        public override string Label => "Company name: Immrsiv";

        public override bool Evaluate(out string details)
        {
            details = $"Current: '{PlayerSettings.companyName}', expected: 'Immrsiv'. " +
                      "(Product name is per-project and not enforced.)";
            return PlayerSettings.companyName == "Immrsiv";
        }

        public override void Fix() => PlayerSettings.companyName = "Immrsiv";
    }
}
```

- [ ] **Step 4: Register the four checks**

In `SetupCheck.cs` registry, replace the commented list with:
```csharp
        public static List<SetupCheck> CreateAll() => new List<SetupCheck>
        {
            new ColorSpaceCheck(),
            new InputHandlerCheck(),
            new CompanyNameCheck(),
            new AndroidPlayerCheck(),
        };
```
(Later tasks extend this list; final order is the one in Task 9 Step 4.)

- [ ] **Step 5: Verify all four PASS in this project**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.SetupCLI.RunChecks -logFile Logs\task6.log; $LASTEXITCODE`
Expected: exit 0; log contains four `[SetupCheck] PASS` lines and `0 failure(s)`. This project is the ground truth — a FAIL here means the check reads the wrong thing (fix the check, not the project).

- [ ] **Step 6: Commit**

```powershell
git add Packages/com.immrsiv.vive-vrbase/Editor
git commit -m "Add color space, input handler, company name and Android player setup checks"
```

---

