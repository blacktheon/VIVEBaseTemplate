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
            // The Build Settings "Texture Compression" dropdown is a separate,
            // per-machine setting from the Player Settings format list below.
            if (EditorUserBuildSettings.androidBuildSubtarget != MobileTextureSubtarget.ASTC)
                issues.Add($"Build Settings texture compression {EditorUserBuildSettings.androidBuildSubtarget} (want ASTC)");

            // Check ASTC texture compression via SerializedObject fallback
            // (PlayerSettings.Android.textureCompressionFormats may not exist in all Unity 6 builds)
            bool astcOk = false;
            try
            {
                var formats = PlayerSettings.Android.textureCompressionFormats;
                astcOk = formats.Length == 1 && formats[0] == TextureCompressionFormat.ASTC;
                if (!astcOk)
                    issues.Add("texture compression not exactly [ASTC]");
            }
            catch
            {
                // Fallback: read m_BuildTargetDefaultTextureCompressionFormat via SerializedObject
                // value 3 = ASTC
                var asset2 = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First();
                var so2 = new SerializedObject(asset2);
                var comprProp = so2.FindProperty("m_BuildTargetDefaultTextureCompressionFormat");
                if (comprProp != null && comprProp.intValue == 3)
                    astcOk = true;
                else
                    issues.Add("texture compression not exactly [ASTC] (SerializedObject fallback)");
            }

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
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            var prop = OverrideAppIdProp(out var so);
            prop.boolValue = false;
            so.ApplyModifiedProperties();
            try
            {
                PlayerSettings.Android.textureCompressionFormats =
                    new[] { TextureCompressionFormat.ASTC };
            }
            catch
            {
                // Fallback: write via SerializedObject (value 3 = ASTC)
                var asset2 = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First();
                var so2 = new SerializedObject(asset2);
                var comprProp = so2.FindProperty("m_BuildTargetDefaultTextureCompressionFormat");
                if (comprProp != null) { comprProp.intValue = 3; so2.ApplyModifiedProperties(); }
            }
            AssetDatabase.SaveAssets();
        }
    }
}
