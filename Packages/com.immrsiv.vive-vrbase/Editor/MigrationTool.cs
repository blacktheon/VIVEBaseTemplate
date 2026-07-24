using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>One-shot tool that moves the template prefabs and every
    /// Assets-side dependency into this package, preserving GUIDs.</summary>
    public static class MigrationTool
    {
        const string PackageRoot = "Packages/com.immrsiv.vive-vrbase";
        static readonly string[] RootPrefabs =
        {
            "Assets/Prefabs/Environment.prefab",
            "Assets/Prefabs/Grabbable.prefab",
            "Assets/Prefabs/ViveRig.prefab",
        };

        [MenuItem("Immrsiv/Dev/Migrate Template Assets Into Package")]
        public static void Run()
        {
            // One-shot guard: in a consumer project (or after migration) the source
            // prefabs no longer live under Assets/, and running would be a no-op.
            if (!RootPrefabs.Any(File.Exists))
            {
                Debug.Log("[Migration] Nothing to migrate: no template prefabs under " +
                          "Assets/Prefabs. This one-shot dev tool only applies to the " +
                          "original template layout.");
                if (Application.isBatchMode) EditorApplication.Exit(0);
                return;
            }

            var deps = AssetDatabase.GetDependencies(RootPrefabs, true)
                .Where(p => p.StartsWith("Assets/", StringComparison.Ordinal))
                .Where(p => !p.StartsWith("Assets/Samples/", StringComparison.Ordinal))
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            Debug.Log($"[Migration] {deps.Count} assets to move:\n" + string.Join("\n", deps));

            // Pre-create all destination folders BEFORE StartAssetEditing so that
            // CreateFolder calls are not deferred (deferred CreateFolder calls fail
            // because AssetDatabase.IsValidFolder returns false for just-created parents).
            foreach (var src in deps)
            {
                var dest = DestinationFor(src);
                EnsureFolder(Path.GetDirectoryName(dest).Replace('\\', '/'));
            }
            AssetDatabase.Refresh();

            var errors = new List<string>();
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var src in deps)
                {
                    var dest = DestinationFor(src);
                    var error = AssetDatabase.MoveAsset(src, dest);
                    if (!string.IsNullOrEmpty(error))
                        errors.Add($"{src} -> {dest}: {error}");
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            if (errors.Count > 0)
            {
                Debug.LogError("[Migration] FAILED moves:\n" + string.Join("\n", errors));
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
            else
            {
                Debug.Log("[Migration] All assets moved successfully.");
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
        }

        static string DestinationFor(string assetPath)
        {
            var fileName = Path.GetFileName(assetPath);
            if (RootPrefabs.Contains(assetPath))
                return $"{PackageRoot}/Runtime/Prefabs/{fileName}";
            if (assetPath.EndsWith(".cs", StringComparison.Ordinal))
                return $"{PackageRoot}/Runtime/Scripts/{fileName}";
            var rel = assetPath.Substring("Assets/".Length);
            return $"{PackageRoot}/Runtime/Art/{rel}";
        }

        static void EnsureFolder(string folder)
        {
            // AssetDatabase.CreateFolder works inside embedded packages; walk down the path.
            if (AssetDatabase.IsValidFolder(folder)) return;
            var parent = Path.GetDirectoryName(folder).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}
