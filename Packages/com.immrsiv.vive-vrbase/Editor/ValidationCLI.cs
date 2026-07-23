using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Batch-mode validation: fails (exit 1) if any template prefab
    /// has a missing script or a dangling object reference.</summary>
    public static class ValidationCLI
    {
        static readonly string[] Prefabs =
        {
            "Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Environment.prefab",
            "Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Grabbable.prefab",
            "Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/ViveRig.prefab",
        };

        [MenuItem("Immrsiv/Dev/Scan Template Prefabs For Missing References")]
        public static void ScanPrefabs()
        {
            int problems = 0;
            foreach (var path in Prefabs)
            {
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (root == null) { Debug.LogError($"[Scan] prefab not found: {path}"); problems++; continue; }

                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                {
                    var go = t.gameObject;
                    foreach (var c in go.GetComponents<Component>())
                    {
                        if (c == null)
                        {
                            Debug.LogError($"[Scan] missing script on '{GetPath(t)}' in {path}");
                            problems++;
                            continue;
                        }
                        var so = new SerializedObject(c);
                        var prop = so.GetIterator();
                        while (prop.NextVisible(true))
                        {
                            if (prop.propertyType != SerializedPropertyType.ObjectReference) continue;
                            if (prop.objectReferenceValue == null &&
                                prop.objectReferenceInstanceIDValue != 0)
                            {
                                Debug.LogError($"[Scan] missing ref '{prop.propertyPath}' on {c.GetType().Name} at '{GetPath(t)}' in {path}");
                                problems++;
                            }
                        }
                    }
                }
            }
            Debug.Log($"[Scan] complete. {problems} problem(s).");
            if (Application.isBatchMode) EditorApplication.Exit(problems == 0 ? 0 : 1);
        }

        static string GetPath(Transform t) =>
            t.parent == null ? t.name : GetPath(t.parent) + "/" + t.name;
    }
}
