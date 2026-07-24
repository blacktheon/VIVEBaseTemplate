# Task 1 review package
## Commits
f3000f7 Embed Vive OpenXR 2.5.1 as local package; drop Vive GitHub dependency

## Diff stat rollup (files by area)
1477	A Packages/com.htc.upm.vive.openxr/Samples~
497	A Packages/com.htc.upm.vive.openxr/Runtime
28	A Packages/com.htc.upm.vive.openxr/Editor
1	M Packages/packages-lock.json
1	A Packages/com.htc.upm.vive.openxr/package.json
1	M Packages/manifest.json
1	A Packages/com.htc.upm.vive.openxr/package.json.meta
1	A Packages/com.htc.upm.vive.openxr/Runtime.meta
1	R083 Assets/VIVEOpenXRInstaller.cs.meta
1	A Packages/com.htc.upm.vive.openxr/Editor.meta
1	D Assets/VIVEOpenXRInstaller.cs
1	A Packages/com.htc.upm.vive.openxr/MockRuntime~
1	A Packages/com.htc.upm.vive.openxr/LICENSE.txt.meta
1	A Packages/com.htc.upm.vive.openxr/LICENSE.txt

## Full diff of key files (manifest, lock, deleted installer)
diff --git a/Assets/VIVEOpenXRInstaller.cs b/Assets/VIVEOpenXRInstaller.cs
deleted file mode 100644
index 00a0563..0000000
--- a/Assets/VIVEOpenXRInstaller.cs
+++ /dev/null
@@ -1,170 +0,0 @@
-#if UNITY_EDITOR
-using System;
-using System.Collections;
-using System.Collections.Generic;
-using System.IO;
-using System.Threading;
-using UnityEditor;
-using UnityEditor.PackageManager;
-using UnityEngine;
-using UnityEngine.UI;
-
-[InitializeOnLoad]
-public class OpenXR_Installer : MonoBehaviour
-{
-	[MenuItem("VIVE/OpenXR Installer/Install or Update latest version")]
-	private static void AddGITPackages()
-	{
-		AddPackage("https://github.com/ViveSoftware/VIVE-OpenXR.git?path=com.htc.upm.vive.openxr");
-	}
-
-	public InputField betInput;
-	public static string inputString = "";
-
-	[MenuItem("VIVE/OpenXR Installer/Install specific version")]
-	private static void AddGITPackagesByVersion()
-	{
-		var version = EditorInputDialog.Show("Question", "Please enter the version", "");
-		if (!string.IsNullOrEmpty(version))
-		{
-			Debug.Log("version " + version);
-
-			AddPackage("https://github.com/ViveSoftware/VIVE-OpenXR.git?path=com.htc.upm.vive.openxr#versions/" + version);
-		}
-	}
-
-	public class EditorInputDialog : EditorWindow
-	{
-		string description, inputText;
-		string okButton, cancelButton;
-		bool initializedPosition = false;
-		Action onOKButton;
-
-		bool shouldClose = false;
-
-		#region OnGUI()
-		void OnGUI()
-		{
-			// Check if Esc/Return have been pressed
-			var e = Event.current;
-			if (e.type == EventType.KeyDown)
-			{
-				switch (e.keyCode)
-				{
-					// Escape pressed
-					case KeyCode.Escape:
-						shouldClose = true;
-						break;
-
-					// Enter pressed
-					case KeyCode.Return:
-					case KeyCode.KeypadEnter:
-						onOKButton?.Invoke();
-						shouldClose = true;
-						break;
-				}
-			}
-
-			if (shouldClose)
-			{  // Close this dialog
-				Close();
-				//return;
-			}
-
-			// Draw our control
-			var rect = EditorGUILayout.BeginVertical();
-
-			EditorGUILayout.Space(12);
-			EditorGUILayout.LabelField(description);
-
-			EditorGUILayout.Space(8);
-			GUI.SetNextControlName("inText");
-			inputText = EditorGUILayout.TextField("", inputText);
-			GUI.FocusControl("inText");   // Focus text field
-			EditorGUILayout.Space(12);
-
-			// Draw OK / Cancel buttons
-			var r = EditorGUILayout.GetControlRect();
-			r.width /= 2;
-			if (GUI.Button(r, okButton))
-			{
-				onOKButton?.Invoke();
-				shouldClose = true;
-			}
-
-			r.x += r.width;
-			if (GUI.Button(r, cancelButton))
-			{
-				inputText = null;   // Cancel - delete inputText
-				shouldClose = true;
-			}
-
-			EditorGUILayout.Space(8);
-			EditorGUILayout.EndVertical();
-
-			// Force change size of the window
-			if (rect.width != 0 && minSize != rect.size)
-			{
-				minSize = maxSize = rect.size;
-			}
-
-			// Set dialog position next to mouse position
-			if (!initializedPosition)
-			{
-				var mousePos = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
-				position = new Rect(mousePos.x + 32, mousePos.y, position.width, position.height);
-				initializedPosition = true;
-			}
-		}
-		#endregion OnGUI()
-
-		#region Show()
-		/// <summary>
-		/// Returns text player entered, or null if player cancelled the dialog.
-		/// </summary>
-		/// <param name="title"></param>
-		/// <param name="description"></param>
-		/// <param name="inputText"></param>
-		/// <param name="okButton"></param>
-		/// <param name="cancelButton"></param>
-		/// <returns></returns>
-		public static string Show(string title, string description, string inputText, string okButton = "OK", string cancelButton = "Cancel")
-		{
-			string ret = null;
-			//var window = EditorWindow.GetWindow<InputDialog>();
-			var window = CreateInstance<EditorInputDialog>();
-			window.titleContent = new GUIContent(title);
-			window.description = description;
-			window.inputText = inputText;
-			window.okButton = okButton;
-			window.cancelButton = cancelButton;
-			window.onOKButton += () => ret = window.inputText;
-			window.ShowModal();
-
-			return ret;
-		}
-		#endregion Show()
-	}
-
-	static bool AddPackage(string packageFolder)
-	{
-		Debug.Log("Processing package folder: " + packageFolder);
-
-			var addRequest = Client.Add(packageFolder);
-			while (!addRequest.IsCompleted)
-			{
-				Thread.Sleep(100);
-			}
-			try
-			{
-				Debug.Log("Has Error?" + addRequest.Error == null ? "No" : addRequest.Error.message);
-				Debug.Log("Has Status?" + addRequest.Status);
-				Debug.Log("Has Result?" + addRequest.Result);
-				return addRequest.Error == null;
-			}
-			catch (Exception) { }
-			return true;
-	}
-}
-#endif
-
diff --git a/Assets/VIVEOpenXRInstaller.cs.meta b/Assets/VIVEOpenXRInstaller.cs.meta
deleted file mode 100644
index 0486f78..0000000
--- a/Assets/VIVEOpenXRInstaller.cs.meta
+++ /dev/null
@@ -1,11 +0,0 @@
-fileFormatVersion: 2
-guid: 3033892277b4e04479e91aea388e55f1
-MonoImporter:
-  externalObjects: {}
-  serializedVersion: 2
-  defaultReferences: []
-  executionOrder: 0
-  icon: {instanceID: 0}
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
diff --git a/Packages/manifest.json b/Packages/manifest.json
index 7210a27..3736e46 100644
--- a/Packages/manifest.json
+++ b/Packages/manifest.json
@@ -1,7 +1,6 @@
 {
   "dependencies": {
-    "com.htc.upm.vive.openxr": "https://github.com/ViveSoftware/VIVE-OpenXR.git?path=com.htc.upm.vive.openxr",
-    "com.unity.ai.navigation": "2.0.13",
+"com.unity.ai.navigation": "2.0.13",
     "com.unity.collab-proxy": "2.12.4",
     "com.unity.ide.rider": "3.0.40",
     "com.unity.ide.visualstudio": "2.0.26",
diff --git a/Packages/packages-lock.json b/Packages/packages-lock.json
index 6a9a54e..3cf8dca 100644
--- a/Packages/packages-lock.json
+++ b/Packages/packages-lock.json
@@ -1,16 +1,15 @@
 {
   "dependencies": {
     "com.htc.upm.vive.openxr": {
-      "version": "https://github.com/ViveSoftware/VIVE-OpenXR.git?path=com.htc.upm.vive.openxr",
+      "version": "file:com.htc.upm.vive.openxr",
       "depth": 0,
-      "source": "git",
+      "source": "embedded",
       "dependencies": {
         "com.unity.xr.management": "4.2.1",
         "com.unity.inputsystem": "1.7.0",
         "com.unity.xr.openxr": "1.12.1",
         "com.unity.xr.interaction.toolkit": "2.5.4"
-      },
-      "hash": "25a5fd212420688952ead9deba735357656278ec"
+      }
     },
     "com.unity.ai.navigation": {
       "version": "2.0.13",

## Vive package.json as committed
{
  "name": "com.htc.upm.vive.openxr",
  "displayName": "VIVE OpenXR Plugin",
  "version": "2.5.1",
  "unity": "2021.3",
  "description": "The \"VIVE OpenXR Plugin\" package enables your application to run on VIVE devices. \nThis package is a bridge between VIVE devides and Unity OpenXR.\nThis package complements Unity's \"OpenXR Plugin\" package, and enables you to use extra features, as listed in the following.\n\n- Controller Input\n- Hand Tracking\n- Wrist Tracking\n- Eye Gaze\n- CompositionLayer\n- Facial Tracking\n\n\nYou can view the documentation for additional information.",
  "keywords": [
    "vr",
    "xr",
    "reality"
  ],
  "author": {
    "name": "HTC Corporation",
    "email": "vivesoftware@htc.com",
    "url": "https://www.htc.com"
  },
  "dependencies": {
    "com.unity.xr.management": "4.2.1",
    "com.unity.inputsystem": "1.7.0",
    "com.unity.xr.openxr": "1.12.1",
    "com.unity.xr.interaction.toolkit": "2.5.4"
  },
  "samples": [
    {
      "displayName": "VIVE OpenXR Samples",
      "description": "Basic sample showing how to use VIVE OpenXR.",
      "path": "Samples~/Samples"
    },
    {
      "displayName": "VIVE OpenXR Toolkits",
