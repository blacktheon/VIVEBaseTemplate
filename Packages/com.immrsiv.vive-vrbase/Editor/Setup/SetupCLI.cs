using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Batch entries: RunChecks exits 1 if any non-advisory check fails;
    /// FixAll fixes every failing non-advisory check then exits 0.</summary>
    public static class SetupCLI
    {
        public static void RunChecks()
        {
            int failures = 0;
            foreach (var check in SetupCheckRegistry.CreateAll())
            {
                bool ok;
                string details;
                try { ok = check.Evaluate(out details); }
                catch (System.Exception e) { ok = false; details = e.Message; }
                var tag = ok ? "PASS" : check.IsAdvisory ? "WARN" : "FAIL";
                Debug.Log($"[SetupCheck] {tag} | {check.Label} | {details}");
                if (!ok && !check.IsAdvisory) failures++;
            }
            Debug.Log($"[SetupCheck] done, {failures} failure(s).");
            EditorApplication.Exit(failures == 0 ? 0 : 1);
        }

        public static void FixAll()
        {
            foreach (var check in SetupCheckRegistry.CreateAll())
            {
                bool ok;
                try { ok = check.Evaluate(out _); } catch { ok = false; }
                if (ok) continue;
                if (check is BuildTargetCheck) continue; // interactive only
                Debug.Log($"[SetupCheck] fixing: {check.Label}");
                try { check.Fix(); }
                catch (System.Exception e) { Debug.LogError($"[SetupCheck] fix failed: {check.Label}: {e}"); }
            }
            AssetDatabase.SaveAssets();
            EditorApplication.Exit(0);
        }
    }
}
