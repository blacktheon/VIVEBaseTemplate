### Task 7: Vive package installer check + samples importer check

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ViveDependencyCheck.cs`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/SamplesImportedCheck.cs`
- Modify: `SetupCheck.cs` registry (add both at the FRONT of the list — they must fix first)

**Interfaces:**
- Consumes: embedded Vive package path convention from Task 1.
- Produces: `ViveDependencyCheck`, `SamplesImportedCheck` registered first.

- [ ] **Step 1: Write ViveDependencyCheck**

`.../Checks/ViveDependencyCheck.cs`:
```csharp
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.PackageManager;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Ensures the internal Vive OpenXR 2.5.1 copy is installed.
    /// The install URL is derived from how com.immrsiv.vive-vrbase itself was
    /// added to the manifest, so no repo URL is hardcoded.</summary>
    public class ViveDependencyCheck : SetupCheck
    {
        const string VivePackage = "com.htc.upm.vive.openxr";
        const string SelfPackage = "com.immrsiv.vive-vrbase";
        const string ManifestPath = "Packages/manifest.json";

        public override string Label => "VIVE OpenXR Plugin 2.5.1 (internal copy)";

        public override bool Evaluate(out string details)
        {
            bool installed = Directory.Exists($"Packages/{VivePackage}") ||
                             AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(
                                 $"Packages/{VivePackage}/package.json") != null;
            details = installed
                ? "Installed."
                : "Not installed. Fix adds it from the same repository this package came from.";
            return installed;
        }

        public override void Fix()
        {
            var manifest = File.ReadAllText(ManifestPath);
            var selfEntry = Regex.Match(manifest,
                $"\"{Regex.Escape(SelfPackage)}\"\\s*:\\s*\"([^\"]+)\"");
            if (!selfEntry.Success)
                throw new System.InvalidOperationException(
                    $"{SelfPackage} not found in manifest.json — is it embedded? Then copy " +
                    $"the sibling {VivePackage} folder into Packages/ manually.");

            var source = selfEntry.Groups[1].Value;
            string viveSource;
            if (source.StartsWith("file:"))
            {
                // file:<path>/com.immrsiv.vive-vrbase -> sibling folder
                viveSource = Regex.Replace(source, $"{Regex.Escape(SelfPackage)}/?$", VivePackage);
            }
            else if (source.Contains("?path="))
            {
                // git URL: swap the path query, keep any #revision suffix
                viveSource = Regex.Replace(source,
                    @"(\?path=)[^#]+", $"$1/Packages/{VivePackage}");
            }
            else
                throw new System.InvalidOperationException(
                    $"Cannot derive Vive package location from '{source}'. Add " +
                    $"{VivePackage} to manifest.json manually (same repo, ?path=/Packages/{VivePackage}).");

            var insertion = $"\"{VivePackage}\": \"{viveSource}\",\n    \"{SelfPackage}\"";
            manifest = manifest.Replace($"\"{SelfPackage}\"", insertion);
            File.WriteAllText(ManifestPath, manifest);
            Client.Resolve();
        }
    }
}
```

- [ ] **Step 2: Write SamplesImportedCheck**

`.../Checks/SamplesImportedCheck.cs`:
```csharp
using System.Collections.Generic;
using System.Linq;
using UnityEditor.PackageManager.UI;

namespace Immrsiv.VRBase.Editor
{
    public class SamplesImportedCheck : SetupCheck
    {
        // package id -> required sample displayNames (verified against each package.json)
        static readonly (string package, string[] samples)[] Required =
        {
            ("com.unity.xr.interaction.toolkit", new[] { "Starter Assets", "Hands Interaction Demo" }),
            ("com.unity.xr.hands",               new[] { "HandVisualizer" }),
            ("com.htc.upm.vive.openxr",          new[] { "VIVE OpenXR Samples", "VIVE OpenXR Toolkits" }),
        };

        public override string Label => "Required package samples imported";

        static IEnumerable<Sample> Missing()
        {
            foreach (var (package, names) in Required)
            {
                var samples = Sample.FindByPackage(package, null).ToList();
                foreach (var name in names)
                {
                    var sample = samples.FirstOrDefault(s => s.displayName == name);
                    // Unknown sample (package missing) is reported by ViveDependencyCheck /
                    // package resolve, not here; skip nulls.
                    if (sample.displayName == name && !sample.isImported)
                        yield return sample;
                }
            }
        }

        public override bool Evaluate(out string details)
        {
            var missing = Missing().Select(s => s.displayName).ToList();
            details = missing.Count == 0
                ? "All 5 samples imported."
                : "Missing: " + string.Join(", ", missing);
            return missing.Count == 0;
        }

        public override void Fix()
        {
            foreach (var sample in Missing().ToList())
            {
                UnityEngine.Debug.Log($"[VR Base Setup] importing sample '{sample.displayName}'");
                sample.Import();
            }
        }
    }
}
```

- [ ] **Step 3: Register both checks first**

Registry order now:
```csharp
            new ViveDependencyCheck(),
            new SamplesImportedCheck(),
            new ColorSpaceCheck(),
            new InputHandlerCheck(),
            new AndroidPlayerCheck(),
```

- [ ] **Step 4: Verify both PASS in this project**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.SetupCLI.RunChecks -logFile Logs\task7.log; $LASTEXITCODE`
Expected: exit 0, five PASS lines (`VIVE OpenXR Plugin` installed = embedded folder; the 5 samples are already imported under `Assets/Samples/`).

- [ ] **Step 5: Commit**

```powershell
git add Packages/com.immrsiv.vive-vrbase/Editor
git commit -m "Add Vive dependency installer and sample importer checks"
```

---

