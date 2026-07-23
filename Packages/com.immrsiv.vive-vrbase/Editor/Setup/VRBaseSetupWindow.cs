using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    public class VRBaseSetupWindow : EditorWindow
    {
        List<SetupCheck> _checks;
        Vector2 _scroll;

        [MenuItem("Immrsiv/VR Base Setup")]
        public static void Open() => GetWindow<VRBaseSetupWindow>("VR Base Setup");

        void OnEnable() => _checks = SetupCheckRegistry.CreateAll();
        void OnFocus() => Repaint();

        void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "Immrsiv Vive VR Base — project requirements. Nothing changes without a click.",
                MessageType.Info);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            int failing = 0;
            foreach (var check in _checks)
            {
                bool ok;
                string details;
                try { ok = check.Evaluate(out details); }
                catch (System.Exception e) { ok = false; details = e.Message; }
                if (!ok && !check.IsAdvisory) failing++;

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                var icon = ok ? "TestPassed" : check.IsAdvisory ? "console.warnicon" : "TestFailed";
                GUILayout.Label(EditorGUIUtility.IconContent(icon), GUILayout.Width(20));
                EditorGUILayout.BeginVertical();
                GUILayout.Label(check.Label, EditorStyles.boldLabel);
                GUILayout.Label(details, EditorStyles.wordWrappedMiniLabel);
                EditorGUILayout.EndVertical();
                using (new EditorGUI.DisabledScope(ok))
                {
                    if (GUILayout.Button("Fix", GUILayout.Width(60)))
                        RunFix(check);
                }
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndScrollView();

            using (new EditorGUI.DisabledScope(failing == 0))
            {
                if (GUILayout.Button("Fix All", GUILayout.Height(28)))
                {
                    foreach (var check in _checks)
                        if (!check.IsAdvisory && !SafeEvaluate(check))
                            RunFix(check);
                }
            }
            if (failing == 0)
                EditorGUILayout.HelpBox("All required checks pass. You are ready to build VR.", MessageType.Info);
        }

        static bool SafeEvaluate(SetupCheck c)
        {
            try { return c.Evaluate(out _); } catch { return false; }
        }

        static void RunFix(SetupCheck check)
        {
            try { check.Fix(); }
            catch (System.Exception e)
            {
                Debug.LogError($"[VR Base Setup] Fix failed for '{check.Label}': {e}");
            }
        }
    }

    /// <summary>Opens the setup window once per project after the package lands.</summary>
    [InitializeOnLoad]
    static class SetupWindowAutoOpen
    {
        const string Key = "Immrsiv.VRBase.SetupShown";
        static SetupWindowAutoOpen()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += () =>
            {
                var projectKey = Key + "." + Application.dataPath.GetHashCode();
                if (EditorPrefs.GetBool(projectKey, false)) return;
                EditorPrefs.SetBool(projectKey, true);
                VRBaseSetupWindow.Open();
            };
        }
    }
}
