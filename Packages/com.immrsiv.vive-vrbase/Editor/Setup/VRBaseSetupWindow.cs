using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    public class VRBaseSetupWindow : EditorWindow
    {
        List<SetupCheck> _checks;
        readonly Dictionary<SetupCheck, (bool ok, string details)> _results =
            new Dictionary<SetupCheck, (bool, string)>();
        readonly Dictionary<SetupCheck, string> _fixErrors =
            new Dictionary<SetupCheck, string>();
        Vector2 _scroll;

        [MenuItem("Immrsiv/VR Base Setup")]
        public static void Open() => GetWindow<VRBaseSetupWindow>("VR Base Setup");

        void OnEnable()
        {
            _checks = SetupCheckRegistry.CreateAll();
            RefreshAll();
        }

        void OnFocus()
        {
            // Checks re-evaluate only here and after fixes, not on every repaint —
            // some of them touch the asset database and quality levels.
            if (_checks != null) RefreshAll();
            Repaint();
        }

        void RefreshAll()
        {
            _results.Clear();
            int failing = 0;
            foreach (var check in _checks)
            {
                bool ok;
                string details;
                try { ok = check.Evaluate(out details); }
                catch (System.Exception e) { ok = false; details = e.Message; }
                _results[check] = (ok, details);
                if (!ok && !check.IsAdvisory) failing++;
                if (ok) _fixErrors.Remove(check);
            }
            EditorPrefs.SetBool(SetupKeys.CompleteKey, failing == 0);
        }

        void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "Immrsiv Vive VR Base — project requirements. Nothing changes without a click.",
                MessageType.Info);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            int failing = 0;
            foreach (var check in _checks)
            {
                var (ok, details) = _results.TryGetValue(check, out var r) ? r : (false, "Not evaluated.");
                if (!ok && !check.IsAdvisory) failing++;

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                var icon = ok ? "TestPassed" : check.IsAdvisory ? "console.warnicon" : "TestFailed";
                GUILayout.Label(EditorGUIUtility.IconContent(icon), GUILayout.Width(20));
                EditorGUILayout.BeginVertical();
                GUILayout.Label(check.Label, EditorStyles.boldLabel);
                GUILayout.Label(details, EditorStyles.wordWrappedMiniLabel);
                if (_fixErrors.TryGetValue(check, out var fixError))
                    EditorGUILayout.HelpBox($"Fix failed: {fixError}", MessageType.Error);
                EditorGUILayout.EndVertical();
                using (new EditorGUI.DisabledScope(ok))
                {
                    if (GUILayout.Button("Fix", GUILayout.Width(60)))
                    {
                        RunFix(check);
                        RefreshAll();
                    }
                }
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndScrollView();

            using (new EditorGUI.DisabledScope(failing == 0))
            {
                if (GUILayout.Button("Fix All", GUILayout.Height(28)))
                {
                    // Same rule as SetupCLI.FixAll: only the build-target switch is
                    // interactive-only; advisory fixes (XR validation) still run.
                    foreach (var check in _checks)
                    {
                        if (check is BuildTargetCheck) continue;
                        if (_results.TryGetValue(check, out var r) && r.ok) continue;
                        RunFix(check);
                    }
                    RefreshAll();
                }
            }
            if (failing == 0)
                EditorGUILayout.HelpBox("All required checks pass. You are ready to build VR.", MessageType.Info);
        }

        void RunFix(SetupCheck check)
        {
            try
            {
                check.Fix();
                _fixErrors.Remove(check);
            }
            catch (System.Exception e)
            {
                _fixErrors[check] = e.Message;
                Debug.LogError($"[VR Base Setup] Fix failed for '{check.Label}': {e}");
            }
        }
    }

    /// <summary>Per-project EditorPrefs keys for the setup window.</summary>
    static class SetupKeys
    {
        static string ProjectKey =>
            Application.dataPath.Replace('/', '_').Replace('\\', '_').Replace(':', '_');

        /// <summary>Set once the window has auto-opened for this project.</summary>
        public static string ShownKey => "Immrsiv.VRBase.SetupShown." + ProjectKey;

        /// <summary>True while every non-advisory check passes (refreshed on evaluate).</summary>
        public static string CompleteKey => "Immrsiv.VRBase.SetupComplete." + ProjectKey;
    }

    /// <summary>Opens the setup window once per project after the package lands.</summary>
    [InitializeOnLoad]
    static class SetupWindowAutoOpen
    {
        static SetupWindowAutoOpen()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += () =>
            {
                if (EditorPrefs.GetBool(SetupKeys.ShownKey, false)) return;
                EditorPrefs.SetBool(SetupKeys.ShownKey, true);
                VRBaseSetupWindow.Open();
            };
        }
    }
}
