# Final whole-branch review package (base 3e9fcfa = master, head = feature/vrbase-package HEAD)
## Commits
67c869b Verify import workflow end-to-end in scratch project
33a2f7c Document fork and import workflows
57d9398 Add URP, XR validation and build target checks; complete setup registry
5a04fa7 Add XR loader and OpenXR feature setup checks
0dd57ab Add Vive dependency installer and sample importer checks
e46831e Add color space, input handler, company name and Android player setup checks
22479a7 Add VR Base setup window framework with batch CLI
1a0b9b5 Ship URP VR settings as importable package sample
fd0b531 Normalize MAT_Hand.mat path (remove redundant Art/Art folder)
ecaa597 Move template prefabs and asset dependencies into com.immrsiv.vive-vrbase
d48af9b Scaffold com.immrsiv.vive-vrbase package with XR dependencies
eb4277a Fix Task 1 review findings: track Vive UnityPackages~ payload, manifest indent
f3000f7 Embed Vive OpenXR 2.5.1 as local package; drop Vive GitHub dependency

## Stat rollup by area
989	A Packages/com.htc.upm.vive.openxr/Samples~/Samples
488	A Packages/com.htc.upm.vive.openxr/Samples~/Toolkits
181	A Packages/com.htc.upm.vive.openxr/Runtime/Features
144	A Packages/com.htc.upm.vive.openxr/Runtime/Toolkits
90	R Assets/ThirdParty/NWH/Common
36	A Packages/com.htc.upm.vive.openxr/Runtime/Models
32	A Packages/com.htc.upm.vive.openxr/Runtime/Profiles
30	A Packages/com.htc.upm.vive.openxr/Runtime/Common
29	A Packages/com.immrsiv.vive-vrbase/Editor/Setup
28	A Packages/com.immrsiv.vive-vrbase/Runtime/Art
21	A Packages/com.htc.upm.vive.openxr/Runtime/CompositionLayer
16	R Assets/ThirdParty/NWH/Vehicle Physics 2
11	A Packages/com.htc.upm.vive.openxr/Runtime/Editor
10	A Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings
8	A Packages/com.htc.upm.vive.openxr/Runtime/Prefabs
7	A Packages/com.htc.upm.vive.openxr/Runtime/Android
4	A Packages/com.htc.upm.vive.openxr/Editor/Preferences
4	A Packages/com.htc.upm.vive.openxr/Editor/CompositionLayer
3	A Packages/com.htc.upm.vive.openxr/Runtime/Resources
1	A Packages/com.htc.upm.vive.openxr/Runtime/VIVERig.cs
1	A Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs.meta
1	A Packages/com.htc.upm.vive.openxr/UnityPackages~/DRM.unitypackage
1	A Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs
1	A Packages/com.htc.upm.vive.openxr/Runtime/VIVERig.cs.meta
1	A Packages/com.immrsiv.vive-vrbase/Editor/Immrsiv.VRBase.Editor.asmdef

## Full diff (excluding the mechanical Vive package copy and binary NWH art moves; .meta files of moved assets included)
diff --git a/.gitignore b/.gitignore
index c10ae99..e497f46 100644
--- a/.gitignore
+++ b/.gitignore
@@ -47,6 +47,9 @@ sysinfo.txt
 *.apk
 *.unitypackage
 
+# Keep embedded Vive package payloads
+!Packages/com.htc.upm.vive.openxr/**/*.unitypackage
+
 # macOS
 .DS_Store
 .project
diff --git a/Assets/Art/Materials/MAT_Hand.mat b/Assets/Art/Materials/MAT_Hand.mat
deleted file mode 100644
index 1064597..0000000
--- a/Assets/Art/Materials/MAT_Hand.mat
+++ /dev/null
@@ -1,142 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: MAT_Hand
-  m_Shader: {fileID: 4800000, guid: 933532a4fcc9baf4fa0491de14d08ed7, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - _ALPHAPREMULTIPLY_ON
-  - _EMISSION
-  - _SURFACE_TYPE_TRANSPARENT
-  m_InvalidKeywords: []
-  m_LightmapFlags: 2
-  m_EnableInstancingVariants: 0
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: 3000
-  stringTagMap:
-    RenderType: Transparent
-  disabledShaderPasses:
-  - MOTIONVECTORS
-  - DepthOnly
-  - SHADOWCASTER
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BaseMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _BumpMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailAlbedoMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailMask:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailNormalMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _EmissionMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MetallicGlossMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _OcclusionMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _ParallaxMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _SpecGlossMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_Lightmaps:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_LightmapsInd:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_ShadowMasks:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _AddPrecomputedVelocity: 0
-    - _AlphaClip: 0
-    - _AlphaToMask: 0
-    - _Blend: 0
-    - _BlendModePreserveSpecular: 1
-    - _BumpScale: 1
-    - _ClearCoatMask: 0
-    - _ClearCoatSmoothness: 0
-    - _Cull: 2
-    - _Cutoff: 0.5
-    - _DetailAlbedoMapScale: 1
-    - _DetailNormalMapScale: 1
-    - _DstBlend: 10
-    - _DstBlendAlpha: 10
-    - _EnvironmentReflections: 1
-    - _GlossMapScale: 0
-    - _Glossiness: 0
-    - _GlossyReflections: 0
-    - _Metallic: 0
-    - _OcclusionStrength: 1
-    - _Parallax: 0.005
-    - _QueueOffset: 0
-    - _ReceiveShadows: 1
-    - _Smoothness: 0.5
-    - _SmoothnessTextureChannel: 0
-    - _SpecularHighlights: 1
-    - _SrcBlend: 1
-    - _SrcBlendAlpha: 1
-    - _Surface: 1
-    - _WorkflowMode: 1
-    - _XRMotionVectorsPass: 1
-    - _ZWrite: 0
-    m_Colors:
-    - _BaseColor: {r: 0.4485582, g: 0.8409355, b: 0.9056604, a: 0.56078434}
-    - _Color: {r: 0.4485582, g: 0.8409355, b: 0.9056604, a: 0.56078434}
-    - _EmissionColor: {r: 0.08256612, g: 0.33622167, b: 0.39955148, a: 1}
-    - _SpecColor: {r: 0.19999996, g: 0.19999996, b: 0.19999996, a: 1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
---- !u!114 &2633117529659755676
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: Unity.RenderPipelines.Universal.Editor::UnityEditor.Rendering.Universal.AssetVersion
-  version: 10
diff --git a/Assets/ThirdParty/NWH/Common/Materials/TerrainMaterial.mat b/Assets/ThirdParty/NWH/Common/Materials/TerrainMaterial.mat
deleted file mode 100644
index 9843e78..0000000
--- a/Assets/ThirdParty/NWH/Common/Materials/TerrainMaterial.mat
+++ /dev/null
@@ -1,168 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!114 &-6283719912700871145
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: TerrainMaterial
-  m_Shader: {fileID: 4800000, guid: 69c1f799e772cb6438f56c23efccb782, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords: []
-  m_InvalidKeywords: []
-  m_LightmapFlags: 4
-  m_EnableInstancingVariants: 0
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Control:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailAlbedoMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailMask:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailNormalMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _EmissionMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Mask0:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Mask1:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Mask2:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Mask3:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MetallicGlossMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Normal0:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Normal1:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Normal2:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Normal3:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _OcclusionMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _ParallaxMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Splat0:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Splat1:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Splat2:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _Splat3:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _TerrainHolesTexture:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _BumpScale: 1
-    - _Cutoff: 0.5
-    - _DetailNormalMapScale: 1
-    - _DstBlend: 0
-    - _EnableHeightBlend: 0
-    - _EnableInstancedPerPixelNormal: 1
-    - _GlossMapScale: 1
-    - _Glossiness: 0.5
-    - _GlossyReflections: 1
-    - _HeightTransition: 0
-    - _Metallic: 0
-    - _Metallic0: 0
-    - _Metallic1: 0
-    - _Metallic2: 0
-    - _Metallic3: 0
-    - _Mode: 0
-    - _NumLayersCount: 1
-    - _OcclusionStrength: 1
-    - _Parallax: 0.02
-    - _Shininess: 0.039
-    - _Smoothness0: 0.5
-    - _Smoothness1: 0.5
-    - _Smoothness2: 0.5
-    - _Smoothness3: 0.5
-    - _SmoothnessTextureChannel: 0
-    - _SpecularHighlights: 1
-    - _SrcBlend: 1
-    - _UVSec: 0
-    - _ZWrite: 1
-    m_Colors:
-    - _BaseColor: {r: 1, g: 1, b: 1, a: 1}
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _EmissionColor: {r: 0, g: 0, b: 0, a: 1}
-    - _SpecColor: {r: 0.509434, g: 0.509434, b: 0.509434, a: 1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
diff --git a/Assets/ThirdParty/NWH/Common/Materials/TerrainMaterial.mat.meta b/Assets/ThirdParty/NWH/Common/Materials/TerrainMaterial.mat.meta
deleted file mode 100644
index 1521cd4..0000000
--- a/Assets/ThirdParty/NWH/Common/Materials/TerrainMaterial.mat.meta
+++ /dev/null
@@ -1,15 +0,0 @@
-fileFormatVersion: 2
-guid: 1e7fd05a4f92bf7458e985197cac2b97
-NativeFormatImporter:
-  externalObjects: {}
-  mainObjectFileID: 2100000
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Materials/TerrainMaterial.mat
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/CliffLayer.asset b/Assets/ThirdParty/NWH/Common/TerrainLayers/CliffLayer.asset
deleted file mode 100644
index 8e82e08..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/CliffLayer.asset
+++ /dev/null
@@ -1,22 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!1953259897 &8574412962073106934
-TerrainLayer:
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: CliffLayer
-  m_DiffuseTexture: {fileID: 2800000, guid: c3dc08ba4ee6724408b97ffa914d9f1b, type: 3}
-  m_NormalMapTexture: {fileID: 2800000, guid: 0c89e3d4cb037ac44bf6a0001b124013, type: 3}
-  m_MaskMapTexture: {fileID: 0}
-  m_TileSize: {x: 40, y: 40}
-  m_TileOffset: {x: 0, y: 0}
-  m_Specular: {r: 0, g: 0, b: 0, a: 0}
-  m_Metallic: 0
-  m_Smoothness: 0
-  m_NormalScale: 1.1
-  m_DiffuseRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_DiffuseRemapMax: {x: 1, y: 1, z: 1, w: 1}
-  m_MaskMapRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_MaskMapRemapMax: {x: 1, y: 1, z: 1, w: 1}
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/CliffLayer.asset.meta b/Assets/ThirdParty/NWH/Common/TerrainLayers/CliffLayer.asset.meta
deleted file mode 100644
index 46bf01d..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/CliffLayer.asset.meta
+++ /dev/null
@@ -1,15 +0,0 @@
-fileFormatVersion: 2
-guid: 25407184264cf234f8106e60e62dedec
-NativeFormatImporter:
-  externalObjects: {}
-  mainObjectFileID: 8574412962073106934
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/TerrainLayers/CliffLayer.asset
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/ConcreteLayer.asset b/Assets/ThirdParty/NWH/Common/TerrainLayers/ConcreteLayer.asset
deleted file mode 100644
index 5e92728..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/ConcreteLayer.asset
+++ /dev/null
@@ -1,22 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!1953259897 &8574412962073106934
-TerrainLayer:
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: ConcreteLayer
-  m_DiffuseTexture: {fileID: 2800000, guid: 6c5689ca6ae5ae34ca2cdc2cc94a6760, type: 3}
-  m_NormalMapTexture: {fileID: 2800000, guid: f092022a180135e4093a7949bd10ec25, type: 3}
-  m_MaskMapTexture: {fileID: 0}
-  m_TileSize: {x: 10, y: 10}
-  m_TileOffset: {x: 0, y: 0}
-  m_Specular: {r: 0.8962264, g: 0.8962264, b: 0.8962264, a: 0}
-  m_Metallic: 0
-  m_Smoothness: 0
-  m_NormalScale: 2.66
-  m_DiffuseRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_DiffuseRemapMax: {x: 1, y: 1, z: 1, w: 1}
-  m_MaskMapRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_MaskMapRemapMax: {x: 1, y: 1, z: 1, w: 1}
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/ConcreteLayer.asset.meta b/Assets/ThirdParty/NWH/Common/TerrainLayers/ConcreteLayer.asset.meta
deleted file mode 100644
index 50cb03e..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/ConcreteLayer.asset.meta
+++ /dev/null
@@ -1,15 +0,0 @@
-fileFormatVersion: 2
-guid: eb7159b3730e90046bf30ca518465bd4
-NativeFormatImporter:
-  externalObjects: {}
-  mainObjectFileID: 8574412962073106934
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/TerrainLayers/ConcreteLayer.asset
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/DirtLayer.asset b/Assets/ThirdParty/NWH/Common/TerrainLayers/DirtLayer.asset
deleted file mode 100644
index 93f1697..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/DirtLayer.asset
+++ /dev/null
@@ -1,22 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!1953259897 &8574412962073106934
-TerrainLayer:
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: DirtLayer
-  m_DiffuseTexture: {fileID: 2800000, guid: 6f2ca5c5cddbe6c499eb52b85c38f224, type: 3}
-  m_NormalMapTexture: {fileID: 2800000, guid: ef8864d54d4194f478b17a7d02ae51d3, type: 3}
-  m_MaskMapTexture: {fileID: 0}
-  m_TileSize: {x: 10, y: 10}
-  m_TileOffset: {x: 0, y: 0}
-  m_Specular: {r: 0, g: 0, b: 0, a: 0}
-  m_Metallic: 0
-  m_Smoothness: 0
-  m_NormalScale: 1
-  m_DiffuseRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_DiffuseRemapMax: {x: 1, y: 1, z: 1, w: 1}
-  m_MaskMapRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_MaskMapRemapMax: {x: 1, y: 1, z: 1, w: 1}
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/DirtLayer.asset.meta b/Assets/ThirdParty/NWH/Common/TerrainLayers/DirtLayer.asset.meta
deleted file mode 100644
index 00fcd4f..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/DirtLayer.asset.meta
+++ /dev/null
@@ -1,15 +0,0 @@
-fileFormatVersion: 2
-guid: f1c9cdfb6d2476b418e23367d2a9c57d
-NativeFormatImporter:
-  externalObjects: {}
-  mainObjectFileID: 8574412962073106934
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/TerrainLayers/DirtLayer.asset
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/GrassLayer.asset b/Assets/ThirdParty/NWH/Common/TerrainLayers/GrassLayer.asset
deleted file mode 100644
index 934f15d..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/GrassLayer.asset
+++ /dev/null
@@ -1,22 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!1953259897 &8574412962073106934
-TerrainLayer:
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: GrassLayer
-  m_DiffuseTexture: {fileID: 2800000, guid: fcfbfc6b1daf83947ba279e7583505b1, type: 3}
-  m_NormalMapTexture: {fileID: 2800000, guid: 4b4f0744ca12f5b4aab13539cf773565, type: 3}
-  m_MaskMapTexture: {fileID: 0}
-  m_TileSize: {x: 12, y: 12}
-  m_TileOffset: {x: 0, y: 0}
-  m_Specular: {r: 0, g: 0, b: 0, a: 0}
-  m_Metallic: 0.186
-  m_Smoothness: 0
-  m_NormalScale: 1
-  m_DiffuseRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_DiffuseRemapMax: {x: 1, y: 1, z: 1, w: 1}
-  m_MaskMapRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_MaskMapRemapMax: {x: 1, y: 1, z: 1, w: 1}
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/GrassLayer.asset.meta b/Assets/ThirdParty/NWH/Common/TerrainLayers/GrassLayer.asset.meta
deleted file mode 100644
index 1047f89..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/GrassLayer.asset.meta
+++ /dev/null
@@ -1,15 +0,0 @@
-fileFormatVersion: 2
-guid: fd2f58da67d5021488bf53a241540791
-NativeFormatImporter:
-  externalObjects: {}
-  mainObjectFileID: 8574412962073106934
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/TerrainLayers/GrassLayer.asset
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/IceLayer.terrainlayer b/Assets/ThirdParty/NWH/Common/TerrainLayers/IceLayer.terrainlayer
deleted file mode 100644
index e9c1deb..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/IceLayer.terrainlayer
+++ /dev/null
@@ -1,22 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!1953259897 &8574412962073106934
-TerrainLayer:
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: IceLayer
-  m_DiffuseTexture: {fileID: 2800000, guid: f08c1887c583f004c85787e47cb2c0bc, type: 3}
-  m_NormalMapTexture: {fileID: 2800000, guid: b18421765e63ed54a8e2d0d49caec591, type: 3}
-  m_MaskMapTexture: {fileID: 0}
-  m_TileSize: {x: 111, y: 111}
-  m_TileOffset: {x: 0, y: 0}
-  m_Specular: {r: 1, g: 1, b: 1, a: 0}
-  m_Metallic: 0
-  m_Smoothness: 0.536
-  m_NormalScale: 1
-  m_DiffuseRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_DiffuseRemapMax: {x: 1, y: 1, z: 1, w: 1}
-  m_MaskMapRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_MaskMapRemapMax: {x: 1, y: 1, z: 1, w: 1}
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/IceLayer.terrainlayer.meta b/Assets/ThirdParty/NWH/Common/TerrainLayers/IceLayer.terrainlayer.meta
deleted file mode 100644
index 8773e54..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/IceLayer.terrainlayer.meta
+++ /dev/null
@@ -1,15 +0,0 @@
-fileFormatVersion: 2
-guid: c1b5c4b35b6d9ba4aa865dd7461e5a28
-NativeFormatImporter:
-  externalObjects: {}
-  mainObjectFileID: 8574412962073106934
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/TerrainLayers/IceLayer.terrainlayer
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/SandLayer.asset b/Assets/ThirdParty/NWH/Common/TerrainLayers/SandLayer.asset
deleted file mode 100644
index b43a041..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/SandLayer.asset
+++ /dev/null
@@ -1,22 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!1953259897 &8574412962073106934
-TerrainLayer:
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: SandLayer
-  m_DiffuseTexture: {fileID: 2800000, guid: e989e2b469c982f42a8a2a56847ff96a, type: 3}
-  m_NormalMapTexture: {fileID: 2800000, guid: f6d5bd4a97e49e845b1c480255a40d79, type: 3}
-  m_MaskMapTexture: {fileID: 0}
-  m_TileSize: {x: 24, y: 24}
-  m_TileOffset: {x: 0, y: 0}
-  m_Specular: {r: 0, g: 0, b: 0, a: 0}
-  m_Metallic: 0.446
-  m_Smoothness: 0
-  m_NormalScale: 1
-  m_DiffuseRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_DiffuseRemapMax: {x: 1, y: 1, z: 1, w: 1}
-  m_MaskMapRemapMin: {x: 0, y: 0, z: 0, w: 0}
-  m_MaskMapRemapMax: {x: 1, y: 1, z: 1, w: 1}
diff --git a/Assets/ThirdParty/NWH/Common/TerrainLayers/SandLayer.asset.meta b/Assets/ThirdParty/NWH/Common/TerrainLayers/SandLayer.asset.meta
deleted file mode 100644
index c0d91da..0000000
--- a/Assets/ThirdParty/NWH/Common/TerrainLayers/SandLayer.asset.meta
+++ /dev/null
@@ -1,15 +0,0 @@
-fileFormatVersion: 2
-guid: 50c279fdfa459bb408aaf3a88a919b49
-NativeFormatImporter:
-  externalObjects: {}
-  mainObjectFileID: 8574412962073106934
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/TerrainLayers/SandLayer.asset
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffAlbedo.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffAlbedo.png
deleted file mode 100644
index 61a369e..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffAlbedo.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffAlbedo.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffAlbedo.png.meta
deleted file mode 100644
index dcafc11..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffAlbedo.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: c3dc08ba4ee6724408b97ffa914d9f1b
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 1
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 0
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/CliffAlbedo.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffNormal.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffNormal.png
deleted file mode 100644
index 33bab28..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffNormal.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffNormal.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffNormal.png.meta
deleted file mode 100644
index 30ec427..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/CliffNormal.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: 0c89e3d4cb037ac44bf6a0001b124013
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 0
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 1
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/CliffNormal.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteAlbedo.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteAlbedo.png
deleted file mode 100644
index 88f9338..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteAlbedo.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteAlbedo.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteAlbedo.png.meta
deleted file mode 100644
index be8e5bf..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteAlbedo.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: 6c5689ca6ae5ae34ca2cdc2cc94a6760
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 1
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 0
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/ConcreteAlbedo.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteNormal.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteNormal.png
deleted file mode 100644
index 748ef8e..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteNormal.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteNormal.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteNormal.png.meta
deleted file mode 100644
index b82b707..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteNormal.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: f092022a180135e4093a7949bd10ec25
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 0
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 1
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/ConcreteNormal.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtAlbedo.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtAlbedo.png
deleted file mode 100644
index a37ee1d..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtAlbedo.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtAlbedo.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtAlbedo.png.meta
deleted file mode 100644
index bbc0e6c..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtAlbedo.png.meta
+++ /dev/null
@@ -1,167 +0,0 @@
-fileFormatVersion: 2
-guid: 6f2ca5c5cddbe6c499eb52b85c38f224
-TextureImporter:
-  internalIDToNameTable:
-  - first:
-      41386430: 2186277476908879412
-    second: ImportLogs
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 1
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 0
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/DirtAlbedo.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtNormal.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtNormal.png
deleted file mode 100644
index fed3324..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtNormal.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtNormal.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtNormal.png.meta
deleted file mode 100644
index 6886d39..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/DirtNormal.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: ef8864d54d4194f478b17a7d02ae51d3
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 0
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 1
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/DirtNormal.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassAlbedo.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassAlbedo.png
deleted file mode 100644
index e0d7bcd..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassAlbedo.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassAlbedo.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassAlbedo.png.meta
deleted file mode 100644
index fbaa057..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassAlbedo.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: fcfbfc6b1daf83947ba279e7583505b1
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 1
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 0
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 0
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/GrassAlbedo.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassNormal.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassNormal.png
deleted file mode 100644
index 584e588..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassNormal.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassNormal.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassNormal.png.meta
deleted file mode 100644
index 2abf986..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/GrassNormal.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: 4b4f0744ca12f5b4aab13539cf773565
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 0
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 1
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/GrassNormal.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/IceAlbedo.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/IceAlbedo.png
deleted file mode 100644
index f5d3572..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/IceAlbedo.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/IceAlbedo.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/IceAlbedo.png.meta
deleted file mode 100644
index 7d42ca1..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/IceAlbedo.png.meta
+++ /dev/null
@@ -1,176 +0,0 @@
-fileFormatVersion: 2
-guid: f08c1887c583f004c85787e47cb2c0bc
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 1
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 0
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 0
-  cookieLightType: 0
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Server
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 0
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/IceAlbedo.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/IceNormal.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/IceNormal.png
deleted file mode 100644
index afb2bbd..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/IceNormal.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/IceNormal.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/IceNormal.png.meta
deleted file mode 100644
index 3cfa92c..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/IceNormal.png.meta
+++ /dev/null
@@ -1,176 +0,0 @@
-fileFormatVersion: 2
-guid: b18421765e63ed54a8e2d0d49caec591
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 0
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 1
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 0
-  cookieLightType: 0
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Server
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 0
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/IceNormal.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadAlbedo.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadAlbedo.png
deleted file mode 100644
index ff4498f..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadAlbedo.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadAlbedo.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadAlbedo.png.meta
deleted file mode 100644
index 0603abd..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadAlbedo.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: 3d018e0becfa9be4ca47a311a4b4aacb
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 1
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 0
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 2
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/RoadAlbedo.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtAlbedo.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtAlbedo.png
deleted file mode 100644
index db0c98d..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtAlbedo.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtAlbedo.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtAlbedo.png.meta
deleted file mode 100644
index 6616889..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtAlbedo.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: 17de507fb25ea9342b689d6aeb24f17c
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 1
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 0
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/RoadDirtAlbedo.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtNormal.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtNormal.png
deleted file mode 100644
index 245cfbd..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtNormal.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtNormal.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtNormal.png.meta
deleted file mode 100644
index b6f7a65..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtNormal.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: e069cbc0ab578234c8cdf8d386c29219
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 0
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 1
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/RoadDirtNormal.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadNormal.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadNormal.png
deleted file mode 100644
index 9e0d7a9..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadNormal.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadNormal.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadNormal.png.meta
deleted file mode 100644
index 8046a28..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/RoadNormal.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: 4c1829ddd1235b44181c7fc348903b06
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 0
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 1
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/RoadNormal.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/SandAlbedo.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/SandAlbedo.png
deleted file mode 100644
index 550be44..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/SandAlbedo.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/SandAlbedo.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/SandAlbedo.png.meta
deleted file mode 100644
index c17bb3c..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/SandAlbedo.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: e989e2b469c982f42a8a2a56847ff96a
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 1
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 0
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: 3
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/SandAlbedo.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/SandNormal.png b/Assets/ThirdParty/NWH/Common/Textures/Ground/SandNormal.png
deleted file mode 100644
index 63ade6e..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Textures/Ground/SandNormal.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Textures/Ground/SandNormal.png.meta b/Assets/ThirdParty/NWH/Common/Textures/Ground/SandNormal.png.meta
deleted file mode 100644
index fcd15d8..0000000
--- a/Assets/ThirdParty/NWH/Common/Textures/Ground/SandNormal.png.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: f6d5bd4a97e49e845b1c480255a40d79
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 0
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 0
-  spriteTessellationDetail: -1
-  textureType: 1
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WebGL
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Windows Store Apps
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Textures/Ground/SandNormal.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond01AlbedoAlpha.psd b/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond01AlbedoAlpha.psd
deleted file mode 100644
index 3ef205f..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond01AlbedoAlpha.psd and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond01AlbedoAlpha.psd.meta b/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond01AlbedoAlpha.psd.meta
deleted file mode 100644
index f6efe13..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond01AlbedoAlpha.psd.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: 2c528fec5d95e4ac28cf46399b887662
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 1
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 2
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: -1
-  maxTextureSize: 1024
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 2
-    aniso: 1
-    mipBias: 0
-    wrapU: 1
-    wrapV: 1
-    wrapW: 1
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 1
-  spriteTessellationDetail: -1
-  textureType: 0
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 128
-    resizeAlgorithm: 0
-    textureFormat: 33
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 1
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 128
-    resizeAlgorithm: 0
-    textureFormat: 65
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 1
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: BlackBerry
-    maxTextureSize: 128
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 0
-    allowsAlphaSplitting: 0
-    overridden: 1
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WP8
-    maxTextureSize: 128
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 0
-    allowsAlphaSplitting: 0
-    overridden: 1
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 1
-  pSDShowRemoveMatteOption: 1
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Vegetation/Foliage/GrassFrond01AlbedoAlpha.psd
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond02AlbedoAlpha.psd b/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond02AlbedoAlpha.psd
deleted file mode 100644
index 524c925..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond02AlbedoAlpha.psd and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond02AlbedoAlpha.psd.meta b/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond02AlbedoAlpha.psd.meta
deleted file mode 100644
index d4f7200..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond02AlbedoAlpha.psd.meta
+++ /dev/null
@@ -1,164 +0,0 @@
-fileFormatVersion: 2
-guid: d6cdc79ec19714fcd980ca3f6ac01a0a
-TextureImporter:
-  internalIDToNameTable: []
-  externalObjects: {}
-  serializedVersion: 12
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 1
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  vTOnly: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: -1
-  maxTextureSize: 1024
-  textureSettings:
-    serializedVersion: 2
-    filterMode: 2
-    aniso: 1
-    mipBias: 0
-    wrapU: 0
-    wrapV: 0
-    wrapW: 0
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 1
-  spriteTessellationDetail: -1
-  textureType: 0
-  textureShape: 1
-  singleChannelComponent: 0
-  flipbookRows: 1
-  flipbookColumns: 1
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  ignorePngGamma: 0
-  applyGammaDecoding: 1
-  cookieLightType: 1
-  platformSettings:
-  - serializedVersion: 3
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: iPhone
-    maxTextureSize: 128
-    resizeAlgorithm: 0
-    textureFormat: 33
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 1
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Android
-    maxTextureSize: 128
-    resizeAlgorithm: 0
-    textureFormat: 65
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 1
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: BlackBerry
-    maxTextureSize: 128
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 0
-    allowsAlphaSplitting: 0
-    overridden: 1
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: WP8
-    maxTextureSize: 128
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 0
-    allowsAlphaSplitting: 0
-    overridden: 1
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  - serializedVersion: 3
-    buildTarget: Standalone
-    maxTextureSize: 1024
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 1
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-    forceMaximumCompressionQuality_BC6H_BC7: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    internalID: 0
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-    secondaryTextures: []
-  spritePackingTag: 
-  pSDRemoveMatte: 1
-  pSDShowRemoveMatteOption: 1
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Vegetation/Foliage/GrassFrond02AlbedoAlpha.psd
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/Mayflower.png b/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/Mayflower.png
deleted file mode 100644
index 2b7ac8c..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/Mayflower.png and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/Mayflower.png.meta b/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/Mayflower.png.meta
deleted file mode 100644
index 2349fbf..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/Foliage/Mayflower.png.meta
+++ /dev/null
@@ -1,106 +0,0 @@
-fileFormatVersion: 2
-guid: aed48f02712e68e469000945c11f334d
-TextureImporter:
-  fileIDToRecycleName: {}
-  externalObjects: {}
-  serializedVersion: 9
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    sRGBTexture: 1
-    linearTexture: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapsPreserveCoverage: 0
-    alphaTestReferenceValue: 0.5
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: 0.25
-    normalMapFilter: 0
-  isReadable: 0
-  streamingMipmaps: 0
-  streamingMipmapsPriority: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 6
-  cubemapConvolution: 0
-  seamlessCubemap: 0
-  textureFormat: 1
-  maxTextureSize: 2048
-  textureSettings:
-    serializedVersion: 2
-    filterMode: -1
-    aniso: -1
-    mipBias: -100
-    wrapU: -1
-    wrapV: -1
-    wrapW: -1
-  nPOTScale: 1
-  lightmap: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: 0.5, y: 0.5}
-  spritePixelsToUnits: 100
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spriteGenerateFallbackPhysicsShape: 1
-  alphaUsage: 1
-  alphaIsTransparency: 1
-  spriteTessellationDetail: -1
-  textureType: 0
-  textureShape: 1
-  singleChannelComponent: 0
-  maxTextureSizeSet: 0
-  compressionQualitySet: 0
-  textureFormatSet: 0
-  platformSettings:
-  - serializedVersion: 2
-    buildTarget: DefaultTexturePlatform
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 0
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-  - serializedVersion: 2
-    buildTarget: Standalone
-    maxTextureSize: 2048
-    resizeAlgorithm: 0
-    textureFormat: -1
-    textureCompression: 1
-    compressionQuality: 50
-    crunchedCompression: 0
-    allowsAlphaSplitting: 0
-    overridden: 0
-    androidETC2FallbackOverride: 0
-  spriteSheet:
-    serializedVersion: 2
-    sprites: []
-    outline: []
-    physicsShape: []
-    bones: []
-    spriteID: 
-    vertices: []
-    indices: 
-    edges: []
-    weights: []
-  spritePackingTag: 
-  pSDRemoveMatte: 0
-  pSDShowRemoveMatteOption: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Common/Vegetation/Foliage/Mayflower.png
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark.tga b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark.tga
deleted file mode 100644
index 0cf92f9..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark.tga and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark.tga.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark.tga.meta
deleted file mode 100644
index a7999d7..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark.tga.meta
+++ /dev/null
@@ -1,52 +0,0 @@
-fileFormatVersion: 2
-guid: 9654cfdd87d7daf429b8931c28d7a93c
-TextureImporter:
-  fileIDToRecycleName: {}
-  serializedVersion: 2
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    linearTexture: 0
-    correctGamma: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: .25
-    normalMapFilter: 0
-  isReadable: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 0
-  cubemapConvolution: 0
-  cubemapConvolutionSteps: 8
-  cubemapConvolutionExponent: 1.5
-  seamlessCubemap: 0
-  textureFormat: -1
-  maxTextureSize: 1024
-  textureSettings:
-    filterMode: -1
-    aniso: -1
-    mipBias: -1
-    wrapMode: -1
-  nPOTScale: 1
-  lightmap: 0
-  rGBM: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: .5, y: .5}
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spritePixelsToUnits: 100
-  alphaIsTransparency: 0
-  textureType: -1
-  buildTargetSettings: []
-  spriteSheet:
-    sprites: []
-  spritePackingTag: 
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark_Normal.tga b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark_Normal.tga
deleted file mode 100644
index bdcad32..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark_Normal.tga and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark_Normal.tga.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark_Normal.tga.meta
deleted file mode 100644
index 38fdb0b..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark_Normal.tga.meta
+++ /dev/null
@@ -1,52 +0,0 @@
-fileFormatVersion: 2
-guid: 2b46b029d8dc37049aebb484e79998ff
-TextureImporter:
-  fileIDToRecycleName: {}
-  serializedVersion: 2
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    linearTexture: 1
-    correctGamma: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 1
-    heightScale: .25
-    normalMapFilter: 0
-  isReadable: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 0
-  cubemapConvolution: 0
-  cubemapConvolutionSteps: 8
-  cubemapConvolutionExponent: 1.5
-  seamlessCubemap: 0
-  textureFormat: -1
-  maxTextureSize: 1024
-  textureSettings:
-    filterMode: -1
-    aniso: -1
-    mipBias: -1
-    wrapMode: -1
-  nPOTScale: 1
-  lightmap: 0
-  rGBM: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: .5, y: .5}
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spritePixelsToUnits: 100
-  alphaIsTransparency: 0
-  textureType: 1
-  buildTargetSettings: []
-  spriteSheet:
-    sprites: []
-  spritePackingTag: 
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/Billboard.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/Billboard.mat
deleted file mode 100644
index c8f9079..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/Billboard.mat	
+++ /dev/null
@@ -1,57 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Billboard
-  m_Shader: {fileID: 4800000, guid: 5ec81c81908db34429b4f6ddecadd3bd, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 0
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 6c2afc8a038f69f4aa35c25dcd94fd55, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: 612b65e0cd1576e4bbba0516d756a99d, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cutoff: 0.33
-    - _WindQuality: 1
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
---- !u!114 &6933792119483101387
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/Billboard.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/Billboard.mat.meta
deleted file mode 100644
index 2810d1b..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/Billboard.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: e625f56663597ef4899f86b588b4d506
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_0.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_0.mat
deleted file mode 100644
index b752c14..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_0.mat	
+++ /dev/null
@@ -1,63 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Branches_0
-  m_Shader: {fileID: 4800000, guid: 0f4122b9a743b744abe2fb6a0a88868b, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  - GEOM_TYPE_BRANCH
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 1
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 2b46b029d8dc37049aebb484e79998ff, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailTex:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: 9654cfdd87d7daf429b8931c28d7a93c, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cull: 2
-    - _Cutoff: 0.33
-    - _WindQuality: 4
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
---- !u!114 &51210067940290218
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_0.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_0.mat.meta
deleted file mode 100644
index 4eeb568..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_0.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: d4880c932a8e12b48a3039233e9634a0
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_1.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_1.mat
deleted file mode 100644
index b53af47..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_1.mat	
+++ /dev/null
@@ -1,63 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!114 &-3759066372033680097
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Branches_1
-  m_Shader: {fileID: 4800000, guid: 0f4122b9a743b744abe2fb6a0a88868b, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  - GEOM_TYPE_BRANCH_DETAIL
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 1
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 2b46b029d8dc37049aebb484e79998ff, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailTex:
-        m_Texture: {fileID: 2800000, guid: 9654cfdd87d7daf429b8931c28d7a93c, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: 9654cfdd87d7daf429b8931c28d7a93c, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cull: 2
-    - _Cutoff: 0.33
-    - _WindQuality: 4
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_1.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_1.mat.meta
deleted file mode 100644
index 42ece53..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_1.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: fdb77c3917027234db7a7792019eda2e
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Fronds_2.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Fronds_2.mat
deleted file mode 100644
index 099e022..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Fronds_2.mat	
+++ /dev/null
@@ -1,63 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!114 &-3890060168460110519
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Fronds_2
-  m_Shader: {fileID: 4800000, guid: 0f4122b9a743b744abe2fb6a0a88868b, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  - GEOM_TYPE_FROND
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 1
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 855926cb3532dc14c87b1e6d589334b2, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailTex:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: ea9799c461d3f6e4eb0be2264829282d, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cull: 0
-    - _Cutoff: 0.33
-    - _WindQuality: 4
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Fronds_2.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Fronds_2.mat.meta
deleted file mode 100644
index 6d9d6be..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Fronds_2.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: 0aa00c0212e047047aa5a1ce93b07f49
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Leaves_3.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Leaves_3.mat
deleted file mode 100644
index 4d4d3a8..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Leaves_3.mat	
+++ /dev/null
@@ -1,63 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!114 &-5930900971749652042
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Leaves_3
-  m_Shader: {fileID: 4800000, guid: 0f4122b9a743b744abe2fb6a0a88868b, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  - GEOM_TYPE_LEAF
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 1
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 855926cb3532dc14c87b1e6d589334b2, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailTex:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: ea9799c461d3f6e4eb0be2264829282d, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cull: 0
-    - _Cutoff: 0.33
-    - _WindQuality: 4
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Leaves_3.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Leaves_3.mat.meta
deleted file mode 100644
index 7850152..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Leaves_3.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: 2bcb00d145ec17e4cad096cedfd84138
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_0.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_0.mat
deleted file mode 100644
index 09a21b8..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_0.mat	
+++ /dev/null
@@ -1,63 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Branches_0
-  m_Shader: {fileID: 4800000, guid: 0f4122b9a743b744abe2fb6a0a88868b, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  - GEOM_TYPE_BRANCH
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 1
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 2b46b029d8dc37049aebb484e79998ff, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailTex:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: 9654cfdd87d7daf429b8931c28d7a93c, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cull: 2
-    - _Cutoff: 0.33
-    - _WindQuality: 4
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
---- !u!114 &6600524942056350024
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_0.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_0.mat.meta
deleted file mode 100644
index c8ab75e..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_0.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: 54ee8e39b634b6d45aae528b6b24e879
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_1.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_1.mat
deleted file mode 100644
index a10ef4b..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_1.mat	
+++ /dev/null
@@ -1,63 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Branches_1
-  m_Shader: {fileID: 4800000, guid: 0f4122b9a743b744abe2fb6a0a88868b, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  - GEOM_TYPE_BRANCH_DETAIL
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 1
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 2b46b029d8dc37049aebb484e79998ff, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailTex:
-        m_Texture: {fileID: 2800000, guid: 9654cfdd87d7daf429b8931c28d7a93c, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: 9654cfdd87d7daf429b8931c28d7a93c, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cull: 2
-    - _Cutoff: 0.33
-    - _WindQuality: 4
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
---- !u!114 &2761940521964050035
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_1.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_1.mat.meta
deleted file mode 100644
index b25f46d..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_1.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: fecc9f713338e4943a8c38775af8c046
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Fronds_2.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Fronds_2.mat
deleted file mode 100644
index ccd28df..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Fronds_2.mat	
+++ /dev/null
@@ -1,63 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Fronds_2
-  m_Shader: {fileID: 4800000, guid: 0f4122b9a743b744abe2fb6a0a88868b, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  - GEOM_TYPE_FROND
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 1
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 855926cb3532dc14c87b1e6d589334b2, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailTex:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: ea9799c461d3f6e4eb0be2264829282d, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cull: 0
-    - _Cutoff: 0.33
-    - _WindQuality: 4
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
---- !u!114 &7508111412259728410
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Fronds_2.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Fronds_2.mat.meta
deleted file mode 100644
index 05e530e..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Fronds_2.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: e183610e060210e44ac38d34e83c54d1
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Leaves_3.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Leaves_3.mat
deleted file mode 100644
index f254b21..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Leaves_3.mat	
+++ /dev/null
@@ -1,63 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!114 &-8673928345183505367
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Leaves_3
-  m_Shader: {fileID: 4800000, guid: 0f4122b9a743b744abe2fb6a0a88868b, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  - GEOM_TYPE_LEAF
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 1
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 855926cb3532dc14c87b1e6d589334b2, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailTex:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: ea9799c461d3f6e4eb0be2264829282d, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cull: 0
-    - _Cutoff: 0.33
-    - _WindQuality: 4
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Leaves_3.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Leaves_3.mat.meta
deleted file mode 100644
index ab54e54..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Leaves_3.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: e6751882f7503bd4f9c6c3902e8b6188
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_0.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_0.mat
deleted file mode 100644
index c70797b..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_0.mat	
+++ /dev/null
@@ -1,63 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!114 &-7183201606813544729
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Branches_0
-  m_Shader: {fileID: 4800000, guid: 0f4122b9a743b744abe2fb6a0a88868b, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  - GEOM_TYPE_BRANCH
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 1
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 2b46b029d8dc37049aebb484e79998ff, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailTex:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: 9654cfdd87d7daf429b8931c28d7a93c, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cull: 2
-    - _Cutoff: 0.33
-    - _WindQuality: 4
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_0.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_0.mat.meta
deleted file mode 100644
index 1b24636..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_0.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: dffa6c1325fd30b41819f03be58b91e7
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_1.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_1.mat
deleted file mode 100644
index 88ffc42..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_1.mat	
+++ /dev/null
@@ -1,63 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!114 &-1891251188347225600
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Branches_1
-  m_Shader: {fileID: 4800000, guid: 0f4122b9a743b744abe2fb6a0a88868b, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  - GEOM_TYPE_BRANCH_DETAIL
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 1
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 2b46b029d8dc37049aebb484e79998ff, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailTex:
-        m_Texture: {fileID: 2800000, guid: 9654cfdd87d7daf429b8931c28d7a93c, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: 9654cfdd87d7daf429b8931c28d7a93c, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cull: 2
-    - _Cutoff: 0.33
-    - _WindQuality: 4
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_1.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_1.mat.meta
deleted file mode 100644
index 02aabff..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_1.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: 57df284b8a7c87b4894ac5f9c86e0be9
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Leaves_3.mat b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Leaves_3.mat
deleted file mode 100644
index 548311a..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Leaves_3.mat	
+++ /dev/null
@@ -1,63 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!114 &-4172857610731925964
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Leaves_3
-  m_Shader: {fileID: 4800000, guid: 0f4122b9a743b744abe2fb6a0a88868b, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - EFFECT_BUMP
-  - EFFECT_HUE_VARIATION
-  - GEOM_TYPE_LEAF
-  m_InvalidKeywords: []
-  m_LightmapFlags: 5
-  m_EnableInstancingVariants: 1
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap: {}
-  disabledShaderPasses: []
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 855926cb3532dc14c87b1e6d589334b2, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailTex:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: ea9799c461d3f6e4eb0be2264829282d, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _Cull: 0
-    - _Cutoff: 0.33
-    - _WindQuality: 4
-    m_Colors:
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _HueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Leaves_3.mat.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Leaves_3.mat.meta
deleted file mode 100644
index b3bf19b..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Leaves_3.mat.meta	
+++ /dev/null
@@ -1,5 +0,0 @@
-fileFormatVersion: 2
-guid: c487fc8e98a2a42488a6c0a36ccaec27
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop.spm b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop.spm
deleted file mode 100644
index 4a0e57f..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop.spm and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop.spm.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop.spm.meta
deleted file mode 100644
index 3cbda27..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop.spm.meta
+++ /dev/null
@@ -1,51 +0,0 @@
-fileFormatVersion: 2
-guid: 469edab27ab6d004d84af2c4a851bd7f
-SpeedTreeImporter:
-  serializedVersion: 4
-  mainColor: {r: 1, g: 1, b: 1, a: 1}
-  hueVariation: {r: 1, g: 0.5, b: 0, a: 0.1}
-  alphaTestRef: 0.33
-  bestWindQuality: 4
-  hasBillboard: 1
-  lODSettings:
-  - height: 0.5
-    castShadows: 1
-    receiveShadows: 1
-    useLightProbes: 1
-    reflectionProbeUsage: 1
-    enableBump: 1
-    enableHue: 1
-    windQuality: 4
-  - height: 0.25
-    castShadows: 1
-    receiveShadows: 1
-    useLightProbes: 1
-    reflectionProbeUsage: 1
-    enableBump: 1
-    enableHue: 1
-    windQuality: 4
-  - height: 0.125
-    castShadows: 1
-    receiveShadows: 1
-    useLightProbes: 1
-    reflectionProbeUsage: 1
-    enableBump: 1
-    enableHue: 1
-    windQuality: 4
-  - height: 0.01
-    castShadows: 0
-    receiveShadows: 0
-    useLightProbes: 0
-    reflectionProbeUsage: 0
-    enableBump: 1
-    enableHue: 1
-    windQuality: 1
-  enableSmoothLODTransition: 1
-  animateCrossFading: 1
-  billboardTransitionCrossFadeWidth: 0.25
-  fadeOutWidth: 0.25
-  scaleFactor: 0.3048
-  materialVersion: 3
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas.tga b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas.tga
deleted file mode 100644
index 9293333..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas.tga and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas.tga.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas.tga.meta
deleted file mode 100644
index f2f4dfb..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas.tga.meta
+++ /dev/null
@@ -1,52 +0,0 @@
-fileFormatVersion: 2
-guid: ea9799c461d3f6e4eb0be2264829282d
-TextureImporter:
-  fileIDToRecycleName: {}
-  serializedVersion: 2
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    linearTexture: 0
-    correctGamma: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: .25
-    normalMapFilter: 0
-  isReadable: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 0
-  cubemapConvolution: 0
-  cubemapConvolutionSteps: 8
-  cubemapConvolutionExponent: 1.5
-  seamlessCubemap: 0
-  textureFormat: -1
-  maxTextureSize: 1024
-  textureSettings:
-    filterMode: -1
-    aniso: -1
-    mipBias: -1
-    wrapMode: -1
-  nPOTScale: 1
-  lightmap: 0
-  rGBM: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: .5, y: .5}
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spritePixelsToUnits: 100
-  alphaIsTransparency: 0
-  textureType: -1
-  buildTargetSettings: []
-  spriteSheet:
-    sprites: []
-  spritePackingTag: 
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards.tga b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards.tga
deleted file mode 100644
index 0dd2880..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards.tga and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards.tga.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards.tga.meta
deleted file mode 100644
index 73296c9..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards.tga.meta
+++ /dev/null
@@ -1,52 +0,0 @@
-fileFormatVersion: 2
-guid: 612b65e0cd1576e4bbba0516d756a99d
-TextureImporter:
-  fileIDToRecycleName: {}
-  serializedVersion: 2
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    linearTexture: 0
-    correctGamma: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: .25
-    normalMapFilter: 0
-  isReadable: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 0
-  cubemapConvolution: 0
-  cubemapConvolutionSteps: 8
-  cubemapConvolutionExponent: 1.5
-  seamlessCubemap: 0
-  textureFormat: -1
-  maxTextureSize: 1024
-  textureSettings:
-    filterMode: -1
-    aniso: -1
-    mipBias: -1
-    wrapMode: -1
-  nPOTScale: 1
-  lightmap: 0
-  rGBM: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: .5, y: .5}
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spritePixelsToUnits: 100
-  alphaIsTransparency: 0
-  textureType: -1
-  buildTargetSettings: []
-  spriteSheet:
-    sprites: []
-  spritePackingTag: 
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards_Normal.tga b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards_Normal.tga
deleted file mode 100644
index 5fb036e..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards_Normal.tga and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards_Normal.tga.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards_Normal.tga.meta
deleted file mode 100644
index e4d290f..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards_Normal.tga.meta
+++ /dev/null
@@ -1,52 +0,0 @@
-fileFormatVersion: 2
-guid: 6c2afc8a038f69f4aa35c25dcd94fd55
-TextureImporter:
-  fileIDToRecycleName: {}
-  serializedVersion: 2
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    linearTexture: 1
-    correctGamma: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 1
-    heightScale: .25
-    normalMapFilter: 0
-  isReadable: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 0
-  cubemapConvolution: 0
-  cubemapConvolutionSteps: 8
-  cubemapConvolutionExponent: 1.5
-  seamlessCubemap: 0
-  textureFormat: -1
-  maxTextureSize: 1024
-  textureSettings:
-    filterMode: -1
-    aniso: -1
-    mipBias: -1
-    wrapMode: -1
-  nPOTScale: 1
-  lightmap: 0
-  rGBM: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: .5, y: .5}
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spritePixelsToUnits: 100
-  alphaIsTransparency: 0
-  textureType: 1
-  buildTargetSettings: []
-  spriteSheet:
-    sprites: []
-  spritePackingTag: 
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Normal.tga b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Normal.tga
deleted file mode 100644
index 7c16c4d..0000000
Binary files a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Normal.tga and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Normal.tga.meta b/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Normal.tga.meta
deleted file mode 100644
index 5c01697..0000000
--- a/Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Normal.tga.meta
+++ /dev/null
@@ -1,52 +0,0 @@
-fileFormatVersion: 2
-guid: 855926cb3532dc14c87b1e6d589334b2
-TextureImporter:
-  fileIDToRecycleName: {}
-  serializedVersion: 2
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    linearTexture: 1
-    correctGamma: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapFadeDistanceStart: 1
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 1
-    heightScale: .25
-    normalMapFilter: 0
-  isReadable: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 0
-  cubemapConvolution: 0
-  cubemapConvolutionSteps: 8
-  cubemapConvolutionExponent: 1.5
-  seamlessCubemap: 0
-  textureFormat: -1
-  maxTextureSize: 1024
-  textureSettings:
-    filterMode: -1
-    aniso: -1
-    mipBias: -1
-    wrapMode: -1
-  nPOTScale: 1
-  lightmap: 0
-  rGBM: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: .5, y: .5}
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spritePixelsToUnits: 100
-  alphaIsTransparency: 0
-  textureType: 1
-  buildTargetSettings: []
-  spriteSheet:
-    sprites: []
-  spritePackingTag: 
-  userData: 
-  assetBundleName: 
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Flare50mm.psd b/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Flare50mm.psd
deleted file mode 100644
index 4136f76..0000000
Binary files a/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Flare50mm.psd and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Flare50mm.psd.meta b/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Flare50mm.psd.meta
deleted file mode 100644
index b9c5f7f..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Flare50mm.psd.meta	
+++ /dev/null
@@ -1,59 +0,0 @@
-fileFormatVersion: 2
-guid: 23a02ac18d11c9ffa0009c58a8ad6659
-TextureImporter:
-  fileIDToRecycleName: {}
-  serializedVersion: 2
-  mipmaps:
-    mipMapMode: 0
-    enableMipMap: 1
-    linearTexture: 0
-    correctGamma: 0
-    fadeOut: 0
-    borderMipMap: 0
-    mipMapFadeDistanceStart: 2
-    mipMapFadeDistanceEnd: 3
-  bumpmap:
-    convertToNormalMap: 0
-    externalNormalMap: 0
-    heightScale: .100000001
-    normalMapFilter: 0
-  isReadable: 0
-  grayScaleToAlpha: 0
-  generateCubemap: 0
-  cubemapConvolution: 0
-  cubemapConvolutionSteps: 8
-  cubemapConvolutionExponent: 1.5
-  seamlessCubemap: 0
-  textureFormat: -1
-  maxTextureSize: 512
-  textureSettings:
-    filterMode: 1
-    aniso: 1
-    mipBias: 0
-    wrapMode: 0
-  nPOTScale: 1
-  lightmap: 0
-  rGBM: 0
-  compressionQuality: 50
-  spriteMode: 0
-  spriteExtrude: 1
-  spriteMeshType: 1
-  alignment: 0
-  spritePivot: {x: .5, y: .5}
-  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
-  spritePixelsToUnits: 100
-  alphaIsTransparency: 0
-  textureType: 0
-  buildTargetSettings: []
-  spriteSheet:
-    sprites: []
-  spritePackingTag: 
-  userData: 
-  assetBundleName: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Vehicle Physics 2/Effects/Flares/Flare50mm.psd
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Sun.flare b/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Sun.flare
deleted file mode 100644
index 03b3f36..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Sun.flare	
+++ /dev/null
@@ -1,47 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!121 &12100000
-Flare:
-  m_ObjectHideFlags: 0
-  m_PrefabParentObject: {fileID: 0}
-  m_PrefabInternal: {fileID: 0}
-  m_Name: Sun
-  m_FlareTexture: {fileID: 2800000, guid: 23a02ac18d11c9ffa0009c58a8ad6659, type: 3}
-  m_TextureLayout: 1
-  m_Elements:
-  - m_ImageIndex: 9
-    m_Position: 0
-    m_Size: 50
-    m_Color: {r: 1, g: 1, b: 1, a: 1}
-    m_UseLightColor: 1
-    m_Rotate: 0
-    m_Zoom: 1
-    m_Fade: 1
-  - m_ImageIndex: 0
-    m_Position: 0
-    m_Size: 50
-    m_Color: {r: .0941176489, g: .0941176489, b: .0941176489, a: 1}
-    m_UseLightColor: 1
-    m_Rotate: 1
-    m_Zoom: 1
-    m_Fade: 1
-  - m_ImageIndex: 5
-    m_Position: 0
-    m_Size: 20
-    m_Color: {r: .0313725509, g: .0196078438, b: .0196078438, a: 1}
-    m_UseLightColor: 1
-    m_Rotate: 0
-    m_Zoom: 0
-    m_Fade: 1
-  - m_ImageIndex: 3
-    m_Position: 0
-    m_Size: 10.2500019
-    m_Color: {r: .447058827, g: 0, b: .00784313772, a: 1}
-    m_UseLightColor: 1
-    m_Rotate: 0
-    m_Zoom: 0
-    m_Fade: 1
-  m_UseFog: 1
---- !u!1002 &12100001
-EditorExtensionImpl:
-  serializedVersion: 6
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Sun.flare.meta b/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Sun.flare.meta
deleted file mode 100644
index ef17852..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Sun.flare.meta	
+++ /dev/null
@@ -1,12 +0,0 @@
-fileFormatVersion: 2
-guid: 09ebe82dbd1113c3d000dc0b8d76c639
-NativeFormatImporter:
-  userData: 
-  assetBundleName: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Vehicle Physics 2/Effects/Flares/Sun.flare
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/Prefabs/Water/Water.mat b/Assets/ThirdParty/NWH/Vehicle Physics 2/Prefabs/Water/Water.mat
deleted file mode 100644
index 9d17aae..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/Prefabs/Water/Water.mat	
+++ /dev/null
@@ -1,157 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!114 &-2263498244282469025
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: Water
-  m_Shader: {fileID: 4800000, guid: 933532a4fcc9baf4fa0491de14d08ed7, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords: []
-  m_InvalidKeywords: []
-  m_LightmapFlags: 4
-  m_EnableInstancingVariants: 0
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap:
-    RenderType: Opaque
-  disabledShaderPasses:
-  - MOTIONVECTORS
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BaseMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 100, y: 100}
-        m_Offset: {x: 0, y: 0}
-    - _BumpMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailAlbedoMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 0.01, y: 0.01}
-        m_Offset: {x: 0, y: 0}
-    - _DetailMask:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailNormalMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailNormals:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _EmissionMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 100, y: 100}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 100, y: 100}
-        m_Offset: {x: 0, y: 0}
-    - _MetallicGlossMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MinuteDetailNormals:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _OcclusionMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _ParallaxMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _SpecGlossMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _WaveNormals:
-        m_Texture: {fileID: 2800000, guid: a6305365f42015f4491499a7674917eb, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_Lightmaps:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_LightmapsInd:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_ShadowMasks:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _AlphaClip: 0
-    - _AlphaToMask: 0
-    - _Blend: 0
-    - _BlendModePreserveSpecular: 1
-    - _BumpScale: 1
-    - _ClearCoatMask: 0
-    - _ClearCoatSmoothness: 0
-    - _Cull: 2
-    - _Cutoff: 0.5
-    - _DetailAlbedoMapScale: 1
-    - _DetailIntensity: 1
-    - _DetailNormalMapScale: 1
-    - _DetailScrollSpeed: 0
-    - _DstBlend: 0
-    - _DstBlendAlpha: 0
-    - _EnvironmentReflections: 1
-    - _GlossAmount: 0
-    - _GlossMapScale: 1
-    - _Glossiness: 1
-    - _GlossyReflections: 1
-    - _Metallic: 0.293
-    - _MinuteDetailIntensity: 1
-    - _MinuteDetailScrollSpeed: 0
-    - _Mode: 0
-    - _OcclusionStrength: 1
-    - _Parallax: 0.02
-    - _QueueOffset: 0
-    - _ReceiveShadows: 1
-    - _Smoothness: 1
-    - _SmoothnessTextureChannel: 0
-    - _SpecularHighlights: 1
-    - _SrcBlend: 1
-    - _SrcBlendAlpha: 1
-    - _Surface: 0
-    - _UVSec: 0
-    - _WaveIntensity: 1
-    - _WaveScrollSpeed: 0
-    - _WorkflowMode: 1
-    - _ZWrite: 1
-    m_Colors:
-    - _BaseColor: {r: 0.19312915, g: 0.33285287, b: 0.39622638, a: 1}
-    - _Color: {r: 0.19312912, g: 0.33285284, b: 0.39622635, a: 1}
-    - _EmissionColor: {r: 0.25, g: 0.25, b: 0.25, a: 1}
-    - _SpecColor: {r: 0.19999996, g: 0.19999996, b: 0.19999996, a: 1}
-    - _SpecularColor: {r: 0.5, g: 0.5, b: 0.5, a: 1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/Prefabs/Water/Water.mat.meta b/Assets/ThirdParty/NWH/Vehicle Physics 2/Prefabs/Water/Water.mat.meta
deleted file mode 100644
index 5e51c19..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/Prefabs/Water/Water.mat.meta	
+++ /dev/null
@@ -1,15 +0,0 @@
-fileFormatVersion: 2
-guid: 62d30a44c3ad9ce48ad7a05018d10e8e
-NativeFormatImporter:
-  externalObjects: {}
-  mainObjectFileID: 2100000
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Vehicle Physics 2/Prefabs/Water/Water.mat
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.fbx b/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.fbx
deleted file mode 100644
index 4e4f22a..0000000
Binary files a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.fbx and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.fbx.meta b/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.fbx.meta
deleted file mode 100644
index bf8d90a..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.fbx.meta	
+++ /dev/null
@@ -1,127 +0,0 @@
-fileFormatVersion: 2
-guid: d7871dba4aa3f134cb99f126b4cdafaa
-ModelImporter:
-  serializedVersion: 23
-  fileIDToRecycleName:
-    100000: //RootNode
-    100002: surface
-    100004: Camera
-    100006: DirtRoad
-    100008: Light
-    100010: Camera.001
-    100012: Light.001
-    400000: //RootNode
-    400002: surface
-    400004: Camera
-    400006: DirtRoad
-    400008: Light
-    400010: Camera.001
-    400012: Light.001
-    2000000: Camera
-    2000002: Camera.001
-    2100000: DirtRoad
-    2100002: Default_Material
-    2100004: DirtRoad.001
-    2300000: //RootNode
-    2300002: surface
-    2300004: DirtRoad
-    3300000: //RootNode
-    3300002: surface
-    3300004: DirtRoad
-    4300000: DirtRoad
-    4300002: surface
-    10800000: Light
-    10800002: Light.001
-  externalObjects: {}
-  materials:
-    importMaterials: 1
-    materialName: 0
-    materialSearch: 1
-    materialLocation: 1
-  animations:
-    legacyGenerateAnimations: 4
-    bakeSimulation: 0
-    resampleCurves: 1
-    optimizeGameObjects: 0
-    motionNodeName: 
-    rigImportErrors: 
-    rigImportWarnings: 
-    animationImportErrors: 
-    animationImportWarnings: 
-    animationRetargetingWarnings: 
-    animationDoRetargetingWarnings: 0
-    importAnimatedCustomProperties: 0
-    importConstraints: 0
-    animationCompression: 1
-    animationRotationError: 0.5
-    animationPositionError: 0.5
-    animationScaleError: 0.5
-    animationWrapMode: 0
-    extraExposedTransformPaths: []
-    extraUserProperties: []
-    clipAnimations: []
-    isReadable: 1
-  meshes:
-    lODScreenPercentages: []
-    globalScale: 1
-    meshCompression: 0
-    addColliders: 0
-    useSRGBMaterialColor: 1
-    importVisibility: 1
-    importBlendShapes: 1
-    importCameras: 1
-    importLights: 1
-    swapUVChannels: 0
-    generateSecondaryUV: 0
-    useFileUnits: 1
-    optimizeMeshForGPU: 1
-    keepQuads: 0
-    weldVertices: 1
-    preserveHierarchy: 0
-    indexFormat: 0
-    secondaryUVAngleDistortion: 8
-    secondaryUVAreaDistortion: 15.000001
-    secondaryUVHardAngle: 88
-    secondaryUVPackMargin: 4
-    useFileScale: 1
-    previousCalculatedGlobalScale: 1
-    hasPreviousCalculatedGlobalScale: 0
-  tangentSpace:
-    normalSmoothAngle: 60
-    normalImportMode: 0
-    tangentImportMode: 3
-    normalCalculationMode: 4
-    legacyComputeAllNormalsFromSmoothingGroupsWhenMeshHasBlendShapes: 0
-    blendShapeNormalImportMode: 1
-    normalSmoothingSource: 0
-  importAnimation: 1
-  copyAvatar: 0
-  humanDescription:
-    serializedVersion: 2
-    human: []
-    skeleton: []
-    armTwist: 0.5
-    foreArmTwist: 0.5
-    upperLegTwist: 0.5
-    legTwist: 0.5
-    armStretch: 0.05
-    legStretch: 0.05
-    feetSpacing: 0
-    rootMotionBoneName: 
-    hasTranslationDoF: 0
-    hasExtraRoot: 0
-    skeletonHasParents: 1
-  lastHumanDescriptionAvatarSource: {instanceID: 0}
-  animationType: 0
-  humanoidOversampling: 1
-  additionalBone: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.fbx
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.mat b/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.mat
deleted file mode 100644
index 5bbf628..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.mat	
+++ /dev/null
@@ -1,138 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!114 &-1173198257300558583
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: DirtRoad
-  m_Shader: {fileID: 4800000, guid: 933532a4fcc9baf4fa0491de14d08ed7, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - _NORMALMAP
-  m_InvalidKeywords: []
-  m_LightmapFlags: 4
-  m_EnableInstancingVariants: 0
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap:
-    RenderType: Opaque
-  disabledShaderPasses:
-  - MOTIONVECTORS
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BaseMap:
-        m_Texture: {fileID: 2800000, guid: 17de507fb25ea9342b689d6aeb24f17c, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: e069cbc0ab578234c8cdf8d386c29219, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailAlbedoMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailMask:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailNormalMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _EmissionMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: 17de507fb25ea9342b689d6aeb24f17c, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _MetallicGlossMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _OcclusionMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _ParallaxMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _SpecGlossMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_Lightmaps:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_LightmapsInd:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_ShadowMasks:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _AlphaClip: 0
-    - _AlphaToMask: 0
-    - _Blend: 0
-    - _BlendModePreserveSpecular: 1
-    - _BumpScale: 1
-    - _ClearCoatMask: 0
-    - _ClearCoatSmoothness: 0
-    - _Cull: 2
-    - _Cutoff: 0.5
-    - _DetailAlbedoMapScale: 1
-    - _DetailNormalMapScale: 1
-    - _DstBlend: 0
-    - _DstBlendAlpha: 0
-    - _EnvironmentReflections: 1
-    - _GlossMapScale: 1
-    - _Glossiness: 0
-    - _GlossyReflections: 1
-    - _Metallic: 0
-    - _Mode: 0
-    - _OcclusionStrength: 1
-    - _Parallax: 0.02
-    - _QueueOffset: 0
-    - _ReceiveShadows: 1
-    - _Smoothness: 0
-    - _SmoothnessTextureChannel: 0
-    - _SpecularHighlights: 1
-    - _SrcBlend: 1
-    - _SrcBlendAlpha: 1
-    - _Surface: 0
-    - _UVSec: 0
-    - _WorkflowMode: 1
-    - _ZWrite: 1
-    m_Colors:
-    - _BaseColor: {r: 1, g: 1, b: 1, a: 1}
-    - _Color: {r: 1, g: 1, b: 1, a: 1}
-    - _EmissionColor: {r: 0, g: 0, b: 0, a: 1}
-    - _SpecColor: {r: 0.19999996, g: 0.19999996, b: 0.19999996, a: 1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.mat.meta b/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.mat.meta
deleted file mode 100644
index 833e966..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.mat.meta	
+++ /dev/null
@@ -1,15 +0,0 @@
-fileFormatVersion: 2
-guid: 0c78eca34b242634aace7ac9903cd368
-NativeFormatImporter:
-  externalObjects: {}
-  mainObjectFileID: 2100000
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.mat
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Materials/road_material.mat b/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Materials/road_material.mat
deleted file mode 100644
index ea0af15..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Materials/road_material.mat	
+++ /dev/null
@@ -1,138 +0,0 @@
-%YAML 1.1
-%TAG !u! tag:unity3d.com,2011:
---- !u!114 &-632779816604994933
-MonoBehaviour:
-  m_ObjectHideFlags: 11
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_GameObject: {fileID: 0}
-  m_Enabled: 1
-  m_EditorHideFlags: 0
-  m_Script: {fileID: 11500000, guid: d0353a89b1f911e48b9e16bdc9f2e058, type: 3}
-  m_Name: 
-  m_EditorClassIdentifier: 
-  version: 10
---- !u!21 &2100000
-Material:
-  serializedVersion: 8
-  m_ObjectHideFlags: 0
-  m_CorrespondingSourceObject: {fileID: 0}
-  m_PrefabInstance: {fileID: 0}
-  m_PrefabAsset: {fileID: 0}
-  m_Name: road_material
-  m_Shader: {fileID: 4800000, guid: 933532a4fcc9baf4fa0491de14d08ed7, type: 3}
-  m_Parent: {fileID: 0}
-  m_ModifiedSerializedProperties: 0
-  m_ValidKeywords:
-  - _NORMALMAP
-  m_InvalidKeywords: []
-  m_LightmapFlags: 4
-  m_EnableInstancingVariants: 0
-  m_DoubleSidedGI: 0
-  m_CustomRenderQueue: -1
-  stringTagMap:
-    RenderType: Opaque
-  disabledShaderPasses:
-  - MOTIONVECTORS
-  m_LockedProperties: 
-  m_SavedProperties:
-    serializedVersion: 3
-    m_TexEnvs:
-    - _BaseMap:
-        m_Texture: {fileID: 2800000, guid: 3d018e0becfa9be4ca47a311a4b4aacb, type: 3}
-        m_Scale: {x: 1, y: 0.2}
-        m_Offset: {x: 0, y: 0}
-    - _BumpMap:
-        m_Texture: {fileID: 2800000, guid: 4c1829ddd1235b44181c7fc348903b06, type: 3}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailAlbedoMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 5}
-        m_Offset: {x: 0, y: 0}
-    - _DetailMask:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _DetailNormalMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _EmissionMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 0.2}
-        m_Offset: {x: 0, y: 0}
-    - _MainTex:
-        m_Texture: {fileID: 2800000, guid: 3d018e0becfa9be4ca47a311a4b4aacb, type: 3}
-        m_Scale: {x: 1, y: 0.2}
-        m_Offset: {x: 0, y: 0}
-    - _MetallicGlossMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _OcclusionMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _ParallaxMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - _SpecGlossMap:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_Lightmaps:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_LightmapsInd:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    - unity_ShadowMasks:
-        m_Texture: {fileID: 0}
-        m_Scale: {x: 1, y: 1}
-        m_Offset: {x: 0, y: 0}
-    m_Ints: []
-    m_Floats:
-    - _AlphaClip: 0
-    - _AlphaToMask: 0
-    - _Blend: 0
-    - _BlendModePreserveSpecular: 1
-    - _BumpScale: 1
-    - _ClearCoatMask: 0
-    - _ClearCoatSmoothness: 0
-    - _Cull: 2
-    - _Cutoff: 0.5
-    - _DetailAlbedoMapScale: 1
-    - _DetailNormalMapScale: 1
-    - _DstBlend: 0
-    - _DstBlendAlpha: 0
-    - _EnvironmentReflections: 1
-    - _GlossMapScale: 0
-    - _Glossiness: 0
-    - _GlossyReflections: 1
-    - _Metallic: 0
-    - _Mode: 0
-    - _OcclusionStrength: 1
-    - _Parallax: 0.0185
-    - _QueueOffset: 0
-    - _ReceiveShadows: 1
-    - _Smoothness: 0
-    - _SmoothnessTextureChannel: 0
-    - _SpecularHighlights: 1
-    - _SrcBlend: 1
-    - _SrcBlendAlpha: 1
-    - _Surface: 0
-    - _UVSec: 0
-    - _WorkflowMode: 1
-    - _ZWrite: 1
-    m_Colors:
-    - _BaseColor: {r: 0.8490566, g: 0.8490566, b: 0.8490566, a: 1}
-    - _Color: {r: 0.8490566, g: 0.8490566, b: 0.8490566, a: 1}
-    - _EmissionColor: {r: 0, g: 0, b: 0, a: 0}
-    - _SpecColor: {r: 0.19999996, g: 0.19999996, b: 0.19999996, a: 1}
-  m_BuildTextureStacks: []
-  m_AllowLocking: 1
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Materials/road_material.mat.meta b/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Materials/road_material.mat.meta
deleted file mode 100644
index 70d494a..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Materials/road_material.mat.meta	
+++ /dev/null
@@ -1,15 +0,0 @@
-fileFormatVersion: 2
-guid: b778ea50911410d488474b849f2c9a66
-NativeFormatImporter:
-  externalObjects: {}
-  mainObjectFileID: 2100000
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Materials/road_material.mat
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Racetrack.fbx b/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Racetrack.fbx
deleted file mode 100644
index f361772..0000000
Binary files a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Racetrack.fbx and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Racetrack.fbx.meta b/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Racetrack.fbx.meta
deleted file mode 100644
index 8387bd2..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Racetrack.fbx.meta	
+++ /dev/null
@@ -1,274 +0,0 @@
-fileFormatVersion: 2
-guid: 0f7b742293ecd554ead9622542ee2546
-ModelImporter:
-  serializedVersion: 20300
-  internalIDToNameTable:
-  - first:
-      1: 100000
-    second: //RootNode
-  - first:
-      1: 100002
-    second: Camera
-  - first:
-      1: 100004
-    second: Light
-  - first:
-      1: 100006
-    second: Racetrack
-  - first:
-      1: 100008
-    second: Camera.001
-  - first:
-      1: 100010
-    second: Light.001
-  - first:
-      1: 100012
-    second: Racetrack.001
-  - first:
-      1: 100014
-    second: Racetrack.000
-  - first:
-      1: 100016
-    second: Racetrack.002
-  - first:
-      1: 100018
-    second: Racetrack.003
-  - first:
-      1: 100020
-    second: Racetrack.004
-  - first:
-      1: 100022
-    second: Racetrack.005
-  - first:
-      4: 400000
-    second: //RootNode
-  - first:
-      4: 400002
-    second: Camera
-  - first:
-      4: 400004
-    second: Light
-  - first:
-      4: 400006
-    second: Racetrack
-  - first:
-      4: 400008
-    second: Camera.001
-  - first:
-      4: 400010
-    second: Light.001
-  - first:
-      4: 400012
-    second: Racetrack.001
-  - first:
-      4: 400014
-    second: Racetrack.000
-  - first:
-      4: 400016
-    second: Racetrack.002
-  - first:
-      4: 400018
-    second: Racetrack.003
-  - first:
-      4: 400020
-    second: Racetrack.004
-  - first:
-      4: 400022
-    second: Racetrack.005
-  - first:
-      20: 2000000
-    second: Camera
-  - first:
-      20: 2000002
-    second: Camera.001
-  - first:
-      21: 2100000
-    second: roadAsphaltSpace1
-  - first:
-      21: 2100002
-    second: road_material
-  - first:
-      23: 2300000
-    second: //RootNode
-  - first:
-      23: 2300002
-    second: Racetrack
-  - first:
-      23: 2300004
-    second: Racetrack.001
-  - first:
-      23: 2300006
-    second: Racetrack.000
-  - first:
-      23: 2300008
-    second: Racetrack.002
-  - first:
-      23: 2300010
-    second: Racetrack.003
-  - first:
-      23: 2300012
-    second: Racetrack.004
-  - first:
-      23: 2300014
-    second: Racetrack.005
-  - first:
-      33: 3300000
-    second: //RootNode
-  - first:
-      33: 3300002
-    second: Racetrack
-  - first:
-      33: 3300004
-    second: Racetrack.001
-  - first:
-      33: 3300006
-    second: Racetrack.000
-  - first:
-      33: 3300008
-    second: Racetrack.002
-  - first:
-      33: 3300010
-    second: Racetrack.003
-  - first:
-      33: 3300012
-    second: Racetrack.004
-  - first:
-      33: 3300014
-    second: Racetrack.005
-  - first:
-      43: 4300000
-    second: Racetrack
-  - first:
-      43: 4300002
-    second: Racetrack.001
-  - first:
-      43: 4300004
-    second: Racetrack.000
-  - first:
-      43: 4300006
-    second: Racetrack.002
-  - first:
-      43: 4300008
-    second: Racetrack.003
-  - first:
-      43: 4300010
-    second: Racetrack.004
-  - first:
-      43: 4300012
-    second: Racetrack.005
-  - first:
-      108: 10800000
-    second: Light
-  - first:
-      108: 10800002
-    second: Light.001
-  externalObjects:
-  - first:
-      type: UnityEngine:Material
-      assembly: UnityEngine.CoreModule
-      name: road_material
-    second: {fileID: 2100000, guid: b778ea50911410d488474b849f2c9a66, type: 2}
-  materials:
-    materialImportMode: 1
-    materialName: 0
-    materialSearch: 1
-    materialLocation: 1
-  animations:
-    legacyGenerateAnimations: 4
-    bakeSimulation: 0
-    resampleCurves: 1
-    optimizeGameObjects: 0
-    motionNodeName: 
-    rigImportErrors: 
-    rigImportWarnings: 
-    animationImportErrors: 
-    animationImportWarnings: 
-    animationRetargetingWarnings: 
-    animationDoRetargetingWarnings: 0
-    importAnimatedCustomProperties: 0
-    importConstraints: 0
-    animationCompression: 1
-    animationRotationError: 0.5
-    animationPositionError: 0.5
-    animationScaleError: 0.5
-    animationWrapMode: 0
-    extraExposedTransformPaths: []
-    extraUserProperties: []
-    clipAnimations: []
-    isReadable: 1
-  meshes:
-    lODScreenPercentages: []
-    globalScale: 1
-    meshCompression: 0
-    addColliders: 0
-    useSRGBMaterialColor: 1
-    sortHierarchyByName: 1
-    importVisibility: 1
-    importBlendShapes: 1
-    importCameras: 1
-    importLights: 1
-    fileIdsGeneration: 1
-    swapUVChannels: 0
-    generateSecondaryUV: 1
-    useFileUnits: 1
-    keepQuads: 0
-    weldVertices: 1
-    bakeAxisConversion: 0
-    preserveHierarchy: 0
-    skinWeightsMode: 0
-    maxBonesPerVertex: 4
-    minBoneWeight: 0.001
-    meshOptimizationFlags: -1
-    indexFormat: 0
-    secondaryUVAngleDistortion: 8
-    secondaryUVAreaDistortion: 15.000001
-    secondaryUVHardAngle: 88
-    secondaryUVMarginMethod: 1
-    secondaryUVMinLightmapResolution: 40
-    secondaryUVMinObjectScale: 1
-    secondaryUVPackMargin: 4
-    useFileScale: 1
-  tangentSpace:
-    normalSmoothAngle: 60
-    normalImportMode: 1
-    tangentImportMode: 3
-    normalCalculationMode: 4
-    legacyComputeAllNormalsFromSmoothingGroupsWhenMeshHasBlendShapes: 0
-    blendShapeNormalImportMode: 1
-    normalSmoothingSource: 2
-  referencedClips: []
-  importAnimation: 1
-  humanDescription:
-    serializedVersion: 3
-    human: []
-    skeleton: []
-    armTwist: 0.5
-    foreArmTwist: 0.5
-    upperLegTwist: 0.5
-    legTwist: 0.5
-    armStretch: 0.05
-    legStretch: 0.05
-    feetSpacing: 0
-    globalScale: 1
-    rootMotionBoneName: 
-    hasTranslationDoF: 0
-    hasExtraRoot: 0
-    skeletonHasParents: 1
-  lastHumanDescriptionAvatarSource: {instanceID: 0}
-  autoGenerateAvatarMappingIfUnspecified: 1
-  animationType: 0
-  humanoidOversampling: 1
-  avatarSetup: 0
-  addHumanoidExtraRootOnlyWhenUsingAvatar: 0
-  remapMaterialsIfMaterialImportModeIsNone: 1
-  additionalBone: 0
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Racetrack.fbx
-  uploadId: 762324
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Terrain/RacetrackTerrain.asset b/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Terrain/RacetrackTerrain.asset
deleted file mode 100644
index 5ceb599..0000000
Binary files a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Terrain/RacetrackTerrain.asset and /dev/null differ
diff --git a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Terrain/RacetrackTerrain.asset.meta b/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Terrain/RacetrackTerrain.asset.meta
deleted file mode 100644
index 1129422..0000000
--- a/Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Terrain/RacetrackTerrain.asset.meta	
+++ /dev/null
@@ -1,15 +0,0 @@
-fileFormatVersion: 2
-guid: 1bf9660780d2313438e5951a41517765
-NativeFormatImporter:
-  externalObjects: {}
-  mainObjectFileID: 15600000
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
-AssetOrigin:
-  serializedVersion: 1
-  productId: 166252
-  packageName: NWH Vehicle Physics 2
-  packageVersion: 13.6
-  assetPath: Assets/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Terrain/RacetrackTerrain.asset
-  uploadId: 762324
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
diff --git a/Assets/Scripts/Controllers.meta b/Packages/com.immrsiv.vive-vrbase/Editor.meta
similarity index 77%
rename from Assets/Scripts/Controllers.meta
rename to Packages/com.immrsiv.vive-vrbase/Editor.meta
index fa958ca..1dede60 100644
--- a/Assets/Scripts/Controllers.meta
+++ b/Packages/com.immrsiv.vive-vrbase/Editor.meta
@@ -1,5 +1,5 @@
 fileFormatVersion: 2
-guid: 5544350b81b82764d8b29bebbef97577
+guid: 658d7851787cf414991bb73ced5f22f5
 folderAsset: yes
 DefaultImporter:
   externalObjects: {}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Immrsiv.VRBase.Editor.asmdef b/Packages/com.immrsiv.vive-vrbase/Editor/Immrsiv.VRBase.Editor.asmdef
new file mode 100644
index 0000000..808df29
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Immrsiv.VRBase.Editor.asmdef
@@ -0,0 +1,16 @@
+{
+  "name": "Immrsiv.VRBase.Editor",
+  "rootNamespace": "Immrsiv.VRBase.Editor",
+  "references": [
+    "Unity.XR.Management",
+    "Unity.XR.Management.Editor",
+    "Unity.XR.OpenXR",
+    "Unity.XR.OpenXR.Editor",
+    "Unity.XR.CoreUtils",
+    "Unity.XR.CoreUtils.Editor",
+    "Unity.RenderPipelines.Core.Runtime",
+    "Unity.RenderPipelines.Universal.Runtime"
+  ],
+  "includePlatforms": ["Editor"],
+  "autoReferenced": true
+}
diff --git a/Assets/Art/Materials/MAT_Hand.mat.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Immrsiv.VRBase.Editor.asmdef.meta
similarity index 52%
rename from Assets/Art/Materials/MAT_Hand.mat.meta
rename to Packages/com.immrsiv.vive-vrbase/Editor/Immrsiv.VRBase.Editor.asmdef.meta
index ac38e68..7bc347a 100644
--- a/Assets/Art/Materials/MAT_Hand.mat.meta
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Immrsiv.VRBase.Editor.asmdef.meta
@@ -1,8 +1,7 @@
 fileFormatVersion: 2
-guid: a384794364ec9ea4ea9082bfd2154636
-NativeFormatImporter:
+guid: dfdf9ff5aaf19f048a7ea7c532c07c9e
+AssemblyDefinitionImporter:
   externalObjects: {}
-  mainObjectFileID: 2100000
   userData: 
   assetBundleName: 
   assetBundleVariant: 
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/MigrationTool.cs b/Packages/com.immrsiv.vive-vrbase/Editor/MigrationTool.cs
new file mode 100644
index 0000000..86b3a0a
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/MigrationTool.cs
@@ -0,0 +1,95 @@
+using System;
+using System.Collections.Generic;
+using System.IO;
+using System.Linq;
+using UnityEditor;
+using UnityEngine;
+
+namespace Immrsiv.VRBase.Editor
+{
+    /// <summary>One-shot tool that moves the template prefabs and every
+    /// Assets-side dependency into this package, preserving GUIDs.</summary>
+    public static class MigrationTool
+    {
+        const string PackageRoot = "Packages/com.immrsiv.vive-vrbase";
+        static readonly string[] RootPrefabs =
+        {
+            "Assets/Prefabs/Environment.prefab",
+            "Assets/Prefabs/Grabbable.prefab",
+            "Assets/Prefabs/ViveRig.prefab",
+        };
+
+        [MenuItem("Immrsiv/Dev/Migrate Template Assets Into Package")]
+        public static void Run()
+        {
+            var deps = AssetDatabase.GetDependencies(RootPrefabs, true)
+                .Where(p => p.StartsWith("Assets/", StringComparison.Ordinal))
+                .Where(p => !p.StartsWith("Assets/Samples/", StringComparison.Ordinal))
+                .Distinct()
+                .OrderBy(p => p)
+                .ToList();
+
+            Debug.Log($"[Migration] {deps.Count} assets to move:\n" + string.Join("\n", deps));
+
+            // Pre-create all destination folders BEFORE StartAssetEditing so that
+            // CreateFolder calls are not deferred (deferred CreateFolder calls fail
+            // because AssetDatabase.IsValidFolder returns false for just-created parents).
+            foreach (var src in deps)
+            {
+                var dest = DestinationFor(src);
+                EnsureFolder(Path.GetDirectoryName(dest).Replace('\\', '/'));
+            }
+            AssetDatabase.Refresh();
+
+            var errors = new List<string>();
+            AssetDatabase.StartAssetEditing();
+            try
+            {
+                foreach (var src in deps)
+                {
+                    var dest = DestinationFor(src);
+                    var error = AssetDatabase.MoveAsset(src, dest);
+                    if (!string.IsNullOrEmpty(error))
+                        errors.Add($"{src} -> {dest}: {error}");
+                }
+            }
+            finally
+            {
+                AssetDatabase.StopAssetEditing();
+                AssetDatabase.SaveAssets();
+                AssetDatabase.Refresh();
+            }
+
+            if (errors.Count > 0)
+            {
+                Debug.LogError("[Migration] FAILED moves:\n" + string.Join("\n", errors));
+                if (Application.isBatchMode) EditorApplication.Exit(1);
+            }
+            else
+            {
+                Debug.Log("[Migration] All assets moved successfully.");
+                if (Application.isBatchMode) EditorApplication.Exit(0);
+            }
+        }
+
+        static string DestinationFor(string assetPath)
+        {
+            var fileName = Path.GetFileName(assetPath);
+            if (RootPrefabs.Contains(assetPath))
+                return $"{PackageRoot}/Runtime/Prefabs/{fileName}";
+            if (assetPath.EndsWith(".cs", StringComparison.Ordinal))
+                return $"{PackageRoot}/Runtime/Scripts/{fileName}";
+            var rel = assetPath.Substring("Assets/".Length);
+            return $"{PackageRoot}/Runtime/Art/{rel}";
+        }
+
+        static void EnsureFolder(string folder)
+        {
+            // AssetDatabase.CreateFolder works inside embedded packages; walk down the path.
+            if (AssetDatabase.IsValidFolder(folder)) return;
+            var parent = Path.GetDirectoryName(folder).Replace('\\', '/');
+            EnsureFolder(parent);
+            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
+        }
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/MigrationTool.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/MigrationTool.cs.meta
new file mode 100644
index 0000000..c2c1760
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/MigrationTool.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: 1aa32fe3ffacc744298d3ae7e21e3106
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup.meta
new file mode 100644
index 0000000..af25b37
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup.meta
@@ -0,0 +1,8 @@
+fileFormatVersion: 2
+guid: db129b21541082044baf07712c46514f
+folderAsset: yes
+DefaultImporter:
+  externalObjects: {}
+  userData: 
+  assetBundleName: 
+  assetBundleVariant: 
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks.meta
new file mode 100644
index 0000000..689bf9f
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks.meta
@@ -0,0 +1,8 @@
+fileFormatVersion: 2
+guid: 83e48d1bdf8389247b71a24903b7b175
+folderAsset: yes
+DefaultImporter:
+  externalObjects: {}
+  userData: 
+  assetBundleName: 
+  assetBundleVariant: 
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/AndroidPlayerCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/AndroidPlayerCheck.cs
new file mode 100644
index 0000000..13faeb8
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/AndroidPlayerCheck.cs
@@ -0,0 +1,96 @@
+using System.Collections.Generic;
+using System.Linq;
+using UnityEditor;
+using UnityEditor.Build;
+using UnityEngine;
+using UnityEngine.Rendering;
+
+namespace Immrsiv.VRBase.Editor
+{
+    public class AndroidPlayerCheck : SetupCheck
+    {
+        public override string Label =>
+            "Android player: minSdk 29, ARM64, IL2CPP, GLES3 (no Vulkan), ASTC, Landscape Left";
+
+        static SerializedProperty OverrideAppIdProp(out SerializedObject so)
+        {
+            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First();
+            so = new SerializedObject(asset);
+            return so.FindProperty("overrideDefaultApplicationIdentifier");
+        }
+
+        public override bool Evaluate(out string details)
+        {
+            var issues = new List<string>();
+            if ((int)PlayerSettings.Android.minSdkVersion < 29)
+                issues.Add($"minSdk {(int)PlayerSettings.Android.minSdkVersion} (want 29)");
+            if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
+                issues.Add($"architectures {PlayerSettings.Android.targetArchitectures} (want ARM64)");
+            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP)
+                issues.Add("scripting backend not IL2CPP");
+            var apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
+            if (PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.Android) ||
+                apis.Length != 1 || apis[0] != GraphicsDeviceType.OpenGLES3)
+                issues.Add("graphics APIs not exactly [OpenGLES3] (remove Vulkan)");
+            if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeLeft)
+                issues.Add($"orientation {PlayerSettings.defaultInterfaceOrientation} (want LandscapeLeft)");
+            if (OverrideAppIdProp(out _).boolValue)
+                issues.Add("'Override default package name' is checked (want unchecked)");
+
+            // Check ASTC texture compression via SerializedObject fallback
+            // (PlayerSettings.Android.textureCompressionFormats may not exist in all Unity 6 builds)
+            bool astcOk = false;
+            try
+            {
+                var formats = PlayerSettings.Android.textureCompressionFormats;
+                astcOk = formats.Length == 1 && formats[0] == TextureCompressionFormat.ASTC;
+                if (!astcOk)
+                    issues.Add("texture compression not exactly [ASTC]");
+            }
+            catch
+            {
+                // Fallback: read m_BuildTargetDefaultTextureCompressionFormat via SerializedObject
+                // value 3 = ASTC
+                var asset2 = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First();
+                var so2 = new SerializedObject(asset2);
+                var comprProp = so2.FindProperty("m_BuildTargetDefaultTextureCompressionFormat");
+                if (comprProp != null && comprProp.intValue == 3)
+                    astcOk = true;
+                else
+                    issues.Add("texture compression not exactly [ASTC] (SerializedObject fallback)");
+            }
+
+            details = issues.Count == 0 ? "All Android player settings match."
+                                        : "Wrong: " + string.Join("; ", issues);
+            return issues.Count == 0;
+        }
+
+        public override void Fix()
+        {
+            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)29;
+            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
+            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
+            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
+            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
+                new[] { GraphicsDeviceType.OpenGLES3 });
+            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
+            var prop = OverrideAppIdProp(out var so);
+            prop.boolValue = false;
+            so.ApplyModifiedProperties();
+            try
+            {
+                PlayerSettings.Android.textureCompressionFormats =
+                    new[] { TextureCompressionFormat.ASTC };
+            }
+            catch
+            {
+                // Fallback: write via SerializedObject (value 3 = ASTC)
+                var asset2 = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First();
+                var so2 = new SerializedObject(asset2);
+                var comprProp = so2.FindProperty("m_BuildTargetDefaultTextureCompressionFormat");
+                if (comprProp != null) { comprProp.intValue = 3; so2.ApplyModifiedProperties(); }
+            }
+            AssetDatabase.SaveAssets();
+        }
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/AndroidPlayerCheck.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/AndroidPlayerCheck.cs.meta
new file mode 100644
index 0000000..a2aa54e
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/AndroidPlayerCheck.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: 9c4d8cf89c631364a9903afd82abb1bc
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/BuildTargetCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/BuildTargetCheck.cs
new file mode 100644
index 0000000..8c1908e
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/BuildTargetCheck.cs
@@ -0,0 +1,28 @@
+using UnityEditor;
+
+namespace Immrsiv.VRBase.Editor
+{
+    public class BuildTargetCheck : SetupCheck
+    {
+        public override string Label => "Active build target: Android (Vive Focus)";
+        public override bool IsAdvisory => true;
+
+        public override bool Evaluate(out string details)
+        {
+            var current = EditorUserBuildSettings.activeBuildTarget;
+            details = $"Current: {current}. Suggested: Android (deploys to the headset). " +
+                      "Switching reimports assets and may take a while.";
+            return current == BuildTarget.Android;
+        }
+
+        public override void Fix()
+        {
+            if (!EditorUtility.DisplayDialog("Switch build target",
+                    "Switch the active build target to Android now? This can take several minutes.",
+                    "Switch", "Not now"))
+                return;
+            EditorUserBuildSettings.SwitchActiveBuildTargetAsync(
+                BuildTargetGroup.Android, BuildTarget.Android);
+        }
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/BuildTargetCheck.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/BuildTargetCheck.cs.meta
new file mode 100644
index 0000000..57f4dd1
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/BuildTargetCheck.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: bae3d8a3c56c43c40ab9fa0ee1663382
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ColorSpaceCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ColorSpaceCheck.cs
new file mode 100644
index 0000000..be62110
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ColorSpaceCheck.cs
@@ -0,0 +1,18 @@
+using UnityEditor;
+using UnityEngine;
+
+namespace Immrsiv.VRBase.Editor
+{
+    public class ColorSpaceCheck : SetupCheck
+    {
+        public override string Label => "Color space: Linear";
+
+        public override bool Evaluate(out string details)
+        {
+            details = $"Current: {PlayerSettings.colorSpace}, expected: Linear";
+            return PlayerSettings.colorSpace == ColorSpace.Linear;
+        }
+
+        public override void Fix() => PlayerSettings.colorSpace = ColorSpace.Linear;
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ColorSpaceCheck.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ColorSpaceCheck.cs.meta
new file mode 100644
index 0000000..b4120f6
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ColorSpaceCheck.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: d6dace457ae3f53478a10bebe313ada1
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/CompanyNameCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/CompanyNameCheck.cs
new file mode 100644
index 0000000..007dece
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/CompanyNameCheck.cs
@@ -0,0 +1,18 @@
+using UnityEditor;
+
+namespace Immrsiv.VRBase.Editor
+{
+    public class CompanyNameCheck : SetupCheck
+    {
+        public override string Label => "Company name: Immrsiv";
+
+        public override bool Evaluate(out string details)
+        {
+            details = $"Current: '{PlayerSettings.companyName}', expected: 'Immrsiv'. " +
+                      "(Product name is per-project and not enforced.)";
+            return PlayerSettings.companyName == "Immrsiv";
+        }
+
+        public override void Fix() => PlayerSettings.companyName = "Immrsiv";
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/CompanyNameCheck.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/CompanyNameCheck.cs.meta
new file mode 100644
index 0000000..064ca5b
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/CompanyNameCheck.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: 8e3acd161010ec542955be0062ef80b9
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/InputHandlerCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/InputHandlerCheck.cs
new file mode 100644
index 0000000..b3c78ce
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/InputHandlerCheck.cs
@@ -0,0 +1,33 @@
+using System.Linq;
+using UnityEditor;
+
+namespace Immrsiv.VRBase.Editor
+{
+    public class InputHandlerCheck : SetupCheck
+    {
+        public override string Label => "Active input handling: Input System Package (new)";
+
+        // 0 = Input Manager (old), 1 = Input System (new), 2 = Both
+        static SerializedProperty GetProp(out SerializedObject so)
+        {
+            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First();
+            so = new SerializedObject(asset);
+            return so.FindProperty("activeInputHandler");
+        }
+
+        public override bool Evaluate(out string details)
+        {
+            var prop = GetProp(out _);
+            details = $"Current: {prop.intValue} (0=old, 1=new, 2=both), expected: 1. Changing this requires an editor restart.";
+            return prop.intValue == 1;
+        }
+
+        public override void Fix()
+        {
+            var prop = GetProp(out var so);
+            prop.intValue = 1;
+            so.ApplyModifiedProperties();
+            AssetDatabase.SaveAssets();
+        }
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/InputHandlerCheck.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/InputHandlerCheck.cs.meta
new file mode 100644
index 0000000..c0d837e
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/InputHandlerCheck.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: 32cb0c2edaf1dc6419b9d962d0aa6399
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/OpenXRFeaturesCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/OpenXRFeaturesCheck.cs
new file mode 100644
index 0000000..6b3fb80
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/OpenXRFeaturesCheck.cs
@@ -0,0 +1,87 @@
+using System.Collections.Generic;
+using System.Linq;
+using UnityEditor;
+using UnityEditor.XR.OpenXR.Features;
+using UnityEngine.XR.OpenXR;
+using UnityEngine.XR.OpenXR.Features;
+
+namespace Immrsiv.VRBase.Editor
+{
+    public class OpenXRFeaturesCheck : SetupCheck
+    {
+        // Feature class names captured from this template project's OpenXR settings.
+        static readonly Dictionary<BuildTargetGroup, string[]> Expected = new()
+        {
+            [BuildTargetGroup.Android] = new[]
+            {
+                "ViveHandTracking", "HandInteractionProfile",
+                "VIVEFocus3Feature", "VIVEFocus3Profile",
+            },
+            [BuildTargetGroup.Standalone] = new[]
+            {
+                "ViveHandTracking", "HandInteractionProfile",
+                "VIVEFocus3Profile", "VIVECosmosProfile",
+            },
+        };
+
+        public override string Label =>
+            "OpenXR: Single Pass Instanced + Vive hand tracking / Focus 3 / Cosmos features";
+
+        static IEnumerable<(BuildTargetGroup group, OpenXRFeature feature)> MissingFeatures()
+        {
+            foreach (var (group, names) in Expected.Select(kv => (kv.Key, kv.Value)))
+            {
+                FeatureHelpers.RefreshFeatures(group);
+                var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
+                if (settings == null) continue;
+                var features = settings.GetFeatures();
+                foreach (var name in names)
+                {
+                    var feature = features.FirstOrDefault(f => f != null && f.GetType().Name == name);
+                    if (feature != null && !feature.enabled)
+                        yield return (group, feature);
+                }
+            }
+        }
+
+        static IEnumerable<BuildTargetGroup> WrongRenderMode()
+        {
+            foreach (var group in Expected.Keys)
+            {
+                var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
+                // Single Pass Instanced on PC, shown as Multi-view on Android — same enum value.
+                if (settings != null &&
+                    settings.renderMode != OpenXRSettings.RenderMode.SinglePassInstanced)
+                    yield return group;
+            }
+        }
+
+        public override bool Evaluate(out string details)
+        {
+            var problems = MissingFeatures()
+                .Select(m => $"{m.group}:{m.feature.GetType().Name} disabled")
+                .Concat(WrongRenderMode().Select(g => $"{g}: render mode not Single Pass Instanced"))
+                .ToList();
+            details = problems.Count == 0
+                ? "Render mode Single Pass Instanced; all expected OpenXR features enabled."
+                : string.Join(", ", problems);
+            return problems.Count == 0;
+        }
+
+        public override void Fix()
+        {
+            foreach (var (group, feature) in MissingFeatures().ToList())
+            {
+                feature.enabled = true;
+                EditorUtility.SetDirty(feature);
+            }
+            foreach (var group in WrongRenderMode().ToList())
+            {
+                var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
+                settings.renderMode = OpenXRSettings.RenderMode.SinglePassInstanced;
+                EditorUtility.SetDirty(settings);
+            }
+            AssetDatabase.SaveAssets();
+        }
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/OpenXRFeaturesCheck.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/OpenXRFeaturesCheck.cs.meta
new file mode 100644
index 0000000..d290351
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/OpenXRFeaturesCheck.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: 39ef629a730826f48b2001dad6a6cca2
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/SamplesImportedCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/SamplesImportedCheck.cs
new file mode 100644
index 0000000..90e77ca
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/SamplesImportedCheck.cs
@@ -0,0 +1,70 @@
+using System.Collections.Generic;
+using System.Linq;
+using UnityEditor.PackageManager.UI;
+
+namespace Immrsiv.VRBase.Editor
+{
+    public class SamplesImportedCheck : SetupCheck
+    {
+        // package id -> required sample displayNames (verified against each package.json)
+        static readonly (string package, string[] samples)[] Required =
+        {
+            ("com.unity.xr.interaction.toolkit", new[] { "Starter Assets", "Hands Interaction Demo" }),
+            ("com.unity.xr.hands",               new[] { "HandVisualizer" }),
+            ("com.htc.upm.vive.openxr",          new[] { "VIVE OpenXR Samples", "VIVE OpenXR Toolkits" }),
+        };
+
+        public override string Label => "Required package samples imported";
+
+        static IEnumerable<Sample> Missing()
+        {
+            foreach (var (package, names) in Required)
+            {
+                var samples = GetSamples(package);
+                foreach (var name in names)
+                {
+                    var sample = samples.FirstOrDefault(s => s.displayName == name);
+                    // Unknown sample (package missing) is reported by ViveDependencyCheck /
+                    // package resolve, not here; skip nulls.
+                    if (sample.displayName == name && !sample.isImported)
+                        yield return sample;
+                }
+            }
+        }
+
+        static List<Sample> GetSamples(string package)
+        {
+            // Try null version first (matches any installed version); fall back to
+            // the installed version string if the API rejects null.
+            var found = Sample.FindByPackage(package, null).ToList();
+            if (found.Count > 0) return found;
+
+            try
+            {
+                var info = UnityEditor.PackageManager.PackageInfo.FindForPackageName(package);
+                if (info != null)
+                    found = Sample.FindByPackage(package, info.version).ToList();
+            }
+            catch { /* package not resolvable — caller skips missing samples */ }
+            return found;
+        }
+
+        public override bool Evaluate(out string details)
+        {
+            var missing = Missing().Select(s => s.displayName).ToList();
+            details = missing.Count == 0
+                ? "All 5 samples imported."
+                : "Missing: " + string.Join(", ", missing);
+            return missing.Count == 0;
+        }
+
+        public override void Fix()
+        {
+            foreach (var sample in Missing().ToList())
+            {
+                UnityEngine.Debug.Log($"[VR Base Setup] importing sample '{sample.displayName}'");
+                sample.Import();
+            }
+        }
+    }
+}
diff --git a/Assets/VIVEOpenXRInstaller.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/SamplesImportedCheck.cs.meta
similarity index 60%
rename from Assets/VIVEOpenXRInstaller.cs.meta
rename to Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/SamplesImportedCheck.cs.meta
index 0486f78..56ed5f2 100644
--- a/Assets/VIVEOpenXRInstaller.cs.meta
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/SamplesImportedCheck.cs.meta
@@ -1,11 +1,11 @@
 fileFormatVersion: 2
-guid: 3033892277b4e04479e91aea388e55f1
+guid: e7d0169fcfeb490fbafa735e086c0489
 MonoImporter:
   externalObjects: {}
   serializedVersion: 2
   defaultReferences: []
   executionOrder: 0
   icon: {instanceID: 0}
-  userData: 
-  assetBundleName: 
-  assetBundleVariant: 
+  userData:
+  assetBundleName:
+  assetBundleVariant:
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/URPSettingsCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/URPSettingsCheck.cs
new file mode 100644
index 0000000..34709f5
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/URPSettingsCheck.cs
@@ -0,0 +1,88 @@
+using System.Collections.Generic;
+using System.Linq;
+using UnityEditor;
+using UnityEditor.PackageManager.UI;
+using UnityEngine;
+using UnityEngine.Rendering;
+
+namespace Immrsiv.VRBase.Editor
+{
+    /// <summary>Ensures the VR-tuned URP assets are the project's pipelines:
+    /// default = PC_RPAsset; each quality level gets Mobile_RPAsset if its name
+    /// suggests a low tier (mobile/performant), else PC_RPAsset.</summary>
+    public class URPSettingsCheck : SetupCheck
+    {
+        const string PCGuid = "4b83569d67af61e458304325a23e5dfd";
+        const string MobileGuid = "5e6cbd92db86f4b18aec3ed561671858";
+
+        public override string Label => "URP: VR pipeline assets assigned (PC + Mobile)";
+
+        static RenderPipelineAsset Load(string guid) =>
+            AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(
+                AssetDatabase.GUIDToAssetPath(guid));
+
+        static bool IsMobileLevel(string levelName)
+        {
+            var n = levelName.ToLowerInvariant();
+            return n.Contains("mobile") || n.Contains("performant") || n.Contains("low");
+        }
+
+        public override bool Evaluate(out string details)
+        {
+            var pc = Load(PCGuid);
+            var mobile = Load(MobileGuid);
+            if (pc == null || mobile == null)
+            {
+                details = "VR Project Settings sample not imported (pipeline assets not found in project).";
+                return false;
+            }
+            var issues = new List<string>();
+            if (GraphicsSettings.defaultRenderPipeline != pc)
+                issues.Add("default render pipeline is not PC_RPAsset");
+            var names = QualitySettings.names;
+            int saved = QualitySettings.GetQualityLevel();
+            for (int i = 0; i < names.Length; i++)
+            {
+                QualitySettings.SetQualityLevel(i, false);
+                var expected = IsMobileLevel(names[i]) ? mobile : pc;
+                if (QualitySettings.renderPipeline != expected)
+                    issues.Add($"quality '{names[i]}' pipeline mismatch");
+            }
+            QualitySettings.SetQualityLevel(saved, false);
+            details = issues.Count == 0 ? "URP assets assigned on all quality levels."
+                                        : string.Join("; ", issues);
+            return issues.Count == 0;
+        }
+
+        public override void Fix()
+        {
+            if (Load(PCGuid) == null)
+            {
+                var sample = Sample.FindByPackage("com.immrsiv.vive-vrbase", null)
+                    .FirstOrDefault(s => s.displayName == "VR Project Settings");
+                if (sample.displayName == "VR Project Settings" && !sample.isImported)
+                {
+                    sample.Import();
+                    AssetDatabase.Refresh();
+                }
+            }
+            var pc = Load(PCGuid);
+            var mobile = Load(MobileGuid);
+            if (pc == null || mobile == null)
+            {
+                Debug.LogError("[VR Base Setup] Could not import VR Project Settings sample.");
+                return;
+            }
+            GraphicsSettings.defaultRenderPipeline = pc;
+            var names = QualitySettings.names;
+            int saved = QualitySettings.GetQualityLevel();
+            for (int i = 0; i < names.Length; i++)
+            {
+                QualitySettings.SetQualityLevel(i, false);
+                QualitySettings.renderPipeline = IsMobileLevel(names[i]) ? mobile : pc;
+            }
+            QualitySettings.SetQualityLevel(saved, false);
+            AssetDatabase.SaveAssets();
+        }
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/URPSettingsCheck.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/URPSettingsCheck.cs.meta
new file mode 100644
index 0000000..67f2a1f
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/URPSettingsCheck.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: 8f81f0d003250a14d9e5bbeb35d3d166
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ViveDependencyCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ViveDependencyCheck.cs
new file mode 100644
index 0000000..10a86b6
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ViveDependencyCheck.cs
@@ -0,0 +1,64 @@
+using System.IO;
+using System.Text.RegularExpressions;
+using UnityEditor;
+using UnityEditor.PackageManager;
+
+namespace Immrsiv.VRBase.Editor
+{
+    /// <summary>Ensures the internal Vive OpenXR 2.5.1 copy is installed.
+    /// The install URL is derived from how com.immrsiv.vive-vrbase itself was
+    /// added to the manifest, so no repo URL is hardcoded.</summary>
+    public class ViveDependencyCheck : SetupCheck
+    {
+        const string VivePackage = "com.htc.upm.vive.openxr";
+        const string SelfPackage = "com.immrsiv.vive-vrbase";
+        const string ManifestPath = "Packages/manifest.json";
+
+        public override string Label => "VIVE OpenXR Plugin 2.5.1 (internal copy)";
+
+        public override bool Evaluate(out string details)
+        {
+            bool installed = Directory.Exists($"Packages/{VivePackage}") ||
+                             AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(
+                                 $"Packages/{VivePackage}/package.json") != null;
+            details = installed
+                ? "Installed."
+                : "Not installed. Fix adds it from the same repository this package came from.";
+            return installed;
+        }
+
+        public override void Fix()
+        {
+            var manifest = File.ReadAllText(ManifestPath);
+            var selfEntry = Regex.Match(manifest,
+                $"\"{Regex.Escape(SelfPackage)}\"\\s*:\\s*\"([^\"]+)\"");
+            if (!selfEntry.Success)
+                throw new System.InvalidOperationException(
+                    $"{SelfPackage} not found in manifest.json — is it embedded? Then copy " +
+                    $"the sibling {VivePackage} folder into Packages/ manually.");
+
+            var source = selfEntry.Groups[1].Value;
+            string viveSource;
+            if (source.StartsWith("file:"))
+            {
+                // file:<path>/com.immrsiv.vive-vrbase -> sibling folder
+                viveSource = Regex.Replace(source, $"{Regex.Escape(SelfPackage)}/?$", VivePackage);
+            }
+            else if (source.Contains("?path="))
+            {
+                // git URL: swap the path query, keep any #revision suffix
+                viveSource = Regex.Replace(source,
+                    @"(\?path=)[^#]+", $"$1/Packages/{VivePackage}");
+            }
+            else
+                throw new System.InvalidOperationException(
+                    $"Cannot derive Vive package location from '{source}'. Add " +
+                    $"{VivePackage} to manifest.json manually (same repo, ?path=/Packages/{VivePackage}).");
+
+            var insertion = $"\"{VivePackage}\": \"{viveSource}\",\n    \"{SelfPackage}\"";
+            manifest = manifest.Replace($"\"{SelfPackage}\"", insertion);
+            File.WriteAllText(ManifestPath, manifest);
+            Client.Resolve();
+        }
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ViveDependencyCheck.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ViveDependencyCheck.cs.meta
new file mode 100644
index 0000000..0f2ed8d
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ViveDependencyCheck.cs.meta
@@ -0,0 +1,11 @@
+fileFormatVersion: 2
+guid: 1c5f5c8127be4ec390ec050624545bb4
+MonoImporter:
+  externalObjects: {}
+  serializedVersion: 2
+  defaultReferences: []
+  executionOrder: 0
+  icon: {instanceID: 0}
+  userData:
+  assetBundleName:
+  assetBundleVariant:
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRLoaderCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRLoaderCheck.cs
new file mode 100644
index 0000000..680c937
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRLoaderCheck.cs
@@ -0,0 +1,79 @@
+using System.Collections.Generic;
+using System.Linq;
+using UnityEditor;
+using UnityEditor.XR.Management;
+using UnityEditor.XR.Management.Metadata;
+using UnityEngine;
+using UnityEngine.XR.Management;
+
+namespace Immrsiv.VRBase.Editor
+{
+    public class XRLoaderCheck : SetupCheck
+    {
+        const string OpenXRLoaderType = "UnityEngine.XR.OpenXR.OpenXRLoader";
+        static readonly BuildTargetGroup[] Groups =
+            { BuildTargetGroup.Standalone, BuildTargetGroup.Android };
+
+        public override string Label => "XR Plug-in Management: OpenXR enabled (Standalone + Android)";
+
+        public override bool Evaluate(out string details)
+        {
+            var missing = new List<string>();
+            foreach (var group in Groups)
+            {
+                var settings = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(group);
+                bool ok = settings != null && settings.Manager != null &&
+                          settings.Manager.activeLoaders.Any(l =>
+                              l != null && l.GetType().FullName == OpenXRLoaderType);
+                if (!ok) missing.Add(group.ToString());
+            }
+            details = missing.Count == 0
+                ? "OpenXR loader active for Standalone and Android."
+                : "OpenXR loader missing for: " + string.Join(", ", missing);
+            return missing.Count == 0;
+        }
+
+        public override void Fix()
+        {
+            var perBuildTarget = GetOrCreatePerBuildTargetSettings();
+            foreach (var group in Groups)
+            {
+                var settings = perBuildTarget.SettingsForBuildTarget(group);
+                if (settings == null)
+                {
+                    settings = ScriptableObject.CreateInstance<XRGeneralSettings>();
+                    settings.name = $"{group} Settings";
+                    AssetDatabase.AddObjectToAsset(settings,
+                        AssetDatabase.GetAssetPath(perBuildTarget));
+                    perBuildTarget.SetSettingsForBuildTarget(group, settings);
+                }
+                if (settings.Manager == null)
+                {
+                    var manager = ScriptableObject.CreateInstance<XRManagerSettings>();
+                    manager.name = $"{group} Providers";
+                    AssetDatabase.AddObjectToAsset(manager,
+                        AssetDatabase.GetAssetPath(perBuildTarget));
+                    settings.AssignedSettings = manager;
+                }
+                XRPackageMetadataStore.AssignLoader(settings.Manager, OpenXRLoaderType, group);
+                EditorUtility.SetDirty(settings);
+            }
+            AssetDatabase.SaveAssets();
+        }
+
+        static XRGeneralSettingsPerBuildTarget GetOrCreatePerBuildTargetSettings()
+        {
+            EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey,
+                out XRGeneralSettingsPerBuildTarget perBuildTarget);
+            if (perBuildTarget != null) return perBuildTarget;
+
+            perBuildTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
+            if (!AssetDatabase.IsValidFolder("Assets/XR"))
+                AssetDatabase.CreateFolder("Assets", "XR");
+            AssetDatabase.CreateAsset(perBuildTarget, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
+            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey,
+                perBuildTarget, true);
+            return perBuildTarget;
+        }
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRLoaderCheck.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRLoaderCheck.cs.meta
new file mode 100644
index 0000000..6e593a7
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRLoaderCheck.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: 9072d2da4e45ee64981b1f13838b2680
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRValidationCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRValidationCheck.cs
new file mode 100644
index 0000000..1133901
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRValidationCheck.cs
@@ -0,0 +1,90 @@
+using System;
+using System.Collections.Generic;
+using System.Linq;
+using System.Reflection;
+using Unity.XR.CoreUtils.Editor;
+using UnityEditor;
+using UnityEngine;
+
+namespace Immrsiv.VRBase.Editor
+{
+    /// <summary>Mirrors the user's "XR Project Validation - Fix All" step. Advisory:
+    /// some rules depend on transient editor state, so it warns rather than fails.
+    /// Fix runs every automatic fix, then opens the Project Validation page if
+    /// anything non-automatic remains.
+    ///
+    /// API note: BuildValidator.GetCurrentValidationIssues is internal in the installed
+    /// com.unity.xr.core-utils version (a8b900321199). We access it via reflection as an
+    /// adaptation documented in task-9-report.md.</summary>
+    public class XRValidationCheck : SetupCheck
+    {
+        static readonly BuildTargetGroup[] Groups =
+            { BuildTargetGroup.Standalone, BuildTargetGroup.Android };
+
+        public override string Label => "XR Project Validation: no outstanding issues";
+        public override bool IsAdvisory => true;
+
+        // Cached reflection lookup for BuildValidator.GetCurrentValidationIssues(HashSet<BuildValidationRule>, BuildTargetGroup)
+        static MethodInfo s_GetIssuesMethod;
+
+        static MethodInfo GetIssuesMethod()
+        {
+            if (s_GetIssuesMethod != null) return s_GetIssuesMethod;
+            s_GetIssuesMethod = typeof(BuildValidator).GetMethod(
+                "GetCurrentValidationIssues",
+                BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
+                null,
+                new[] { typeof(HashSet<BuildValidationRule>), typeof(BuildTargetGroup) },
+                null);
+            return s_GetIssuesMethod;
+        }
+
+        static void GetCurrentValidationIssues(HashSet<BuildValidationRule> failures, BuildTargetGroup group)
+        {
+            var method = GetIssuesMethod();
+            if (method == null)
+            {
+                Debug.LogWarning("[VR Base Setup] BuildValidator.GetCurrentValidationIssues not found via reflection; XR validation skipped.");
+                return;
+            }
+            method.Invoke(null, new object[] { failures, group });
+        }
+
+        static List<(BuildTargetGroup group, BuildValidationRule rule)> Failures()
+        {
+            var result = new List<(BuildTargetGroup, BuildValidationRule)>();
+            var failures = new HashSet<BuildValidationRule>();
+            foreach (var group in Groups)
+            {
+                failures.Clear();
+                GetCurrentValidationIssues(failures, group);
+                result.AddRange(failures.Select(f => (group, f)));
+            }
+            return result;
+        }
+
+        public override bool Evaluate(out string details)
+        {
+            var failures = Failures();
+            details = failures.Count == 0
+                ? "No outstanding XR validation issues."
+                : $"{failures.Count} issue(s): " +
+                  string.Join("; ", failures.Take(3).Select(f => f.rule.Message)) +
+                  (failures.Count > 3 ? "; …" : "");
+            return failures.Count == 0;
+        }
+
+        public override void Fix()
+        {
+            int remaining = 0;
+            foreach (var (_, rule) in Failures())
+            {
+                if (rule.FixIt != null && rule.FixItAutomatic) rule.FixIt();
+                else remaining++;
+            }
+            AssetDatabase.SaveAssets();
+            if (remaining > 0 && !UnityEngine.Application.isBatchMode)
+                SettingsService.OpenProjectSettings("Project/XR Plug-in Management/Project Validation");
+        }
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRValidationCheck.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRValidationCheck.cs.meta
new file mode 100644
index 0000000..3a02d88
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRValidationCheck.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: 16a6da16d14ed9e4dab06e69ac98ba24
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCLI.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCLI.cs
new file mode 100644
index 0000000..d129e72
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCLI.cs
@@ -0,0 +1,43 @@
+using UnityEditor;
+using UnityEngine;
+
+namespace Immrsiv.VRBase.Editor
+{
+    /// <summary>Batch entries: RunChecks exits 1 if any non-advisory check fails;
+    /// FixAll fixes every failing non-advisory check then exits 0.</summary>
+    public static class SetupCLI
+    {
+        public static void RunChecks()
+        {
+            int failures = 0;
+            foreach (var check in SetupCheckRegistry.CreateAll())
+            {
+                bool ok;
+                string details;
+                try { ok = check.Evaluate(out details); }
+                catch (System.Exception e) { ok = false; details = e.Message; }
+                var tag = ok ? "PASS" : check.IsAdvisory ? "WARN" : "FAIL";
+                Debug.Log($"[SetupCheck] {tag} | {check.Label} | {details}");
+                if (!ok && !check.IsAdvisory) failures++;
+            }
+            Debug.Log($"[SetupCheck] done, {failures} failure(s).");
+            EditorApplication.Exit(failures == 0 ? 0 : 1);
+        }
+
+        public static void FixAll()
+        {
+            foreach (var check in SetupCheckRegistry.CreateAll())
+            {
+                bool ok;
+                try { ok = check.Evaluate(out _); } catch { ok = false; }
+                if (ok) continue;
+                if (check is BuildTargetCheck) continue; // interactive only
+                Debug.Log($"[SetupCheck] fixing: {check.Label}");
+                try { check.Fix(); }
+                catch (System.Exception e) { Debug.LogError($"[SetupCheck] fix failed: {check.Label}: {e}"); }
+            }
+            AssetDatabase.SaveAssets();
+            EditorApplication.Exit(0);
+        }
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCLI.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCLI.cs.meta
new file mode 100644
index 0000000..b3d8d35
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCLI.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: f2764f0a71cfb314fb255ff40ad1fad7
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCheck.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCheck.cs
new file mode 100644
index 0000000..52a4dee
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCheck.cs
@@ -0,0 +1,34 @@
+using System.Collections.Generic;
+
+namespace Immrsiv.VRBase.Editor
+{
+    /// <summary>A single project-configuration requirement with a one-click fix.</summary>
+    public abstract class SetupCheck
+    {
+        public abstract string Label { get; }
+        /// <summary>Advisory checks (e.g. active build target) report but never fail CI/Fix All.</summary>
+        public virtual bool IsAdvisory => false;
+        /// <summary>Returns true when the project already satisfies the requirement.
+        /// details always describes current vs expected state.</summary>
+        public abstract bool Evaluate(out string details);
+        public abstract void Fix();
+    }
+
+    public static class SetupCheckRegistry
+    {
+        public static List<SetupCheck> CreateAll() => new List<SetupCheck>
+        {
+            new ViveDependencyCheck(),
+            new SamplesImportedCheck(),
+            new ColorSpaceCheck(),
+            new InputHandlerCheck(),
+            new CompanyNameCheck(),
+            new AndroidPlayerCheck(),
+            new XRLoaderCheck(),
+            new OpenXRFeaturesCheck(),
+            new XRValidationCheck(),
+            new URPSettingsCheck(),
+            new BuildTargetCheck(),
+        };
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCheck.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCheck.cs.meta
new file mode 100644
index 0000000..99303b1
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCheck.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: 96f3fe51878045645944f20034cd0448
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/VRBaseSetupWindow.cs b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/VRBaseSetupWindow.cs
new file mode 100644
index 0000000..79d5268
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/VRBaseSetupWindow.cs
@@ -0,0 +1,95 @@
+using System.Collections.Generic;
+using UnityEditor;
+using UnityEngine;
+
+namespace Immrsiv.VRBase.Editor
+{
+    public class VRBaseSetupWindow : EditorWindow
+    {
+        List<SetupCheck> _checks;
+        Vector2 _scroll;
+
+        [MenuItem("Immrsiv/VR Base Setup")]
+        public static void Open() => GetWindow<VRBaseSetupWindow>("VR Base Setup");
+
+        void OnEnable() => _checks = SetupCheckRegistry.CreateAll();
+        void OnFocus() => Repaint();
+
+        void OnGUI()
+        {
+            EditorGUILayout.HelpBox(
+                "Immrsiv Vive VR Base — project requirements. Nothing changes without a click.",
+                MessageType.Info);
+
+            _scroll = EditorGUILayout.BeginScrollView(_scroll);
+            int failing = 0;
+            foreach (var check in _checks)
+            {
+                bool ok;
+                string details;
+                try { ok = check.Evaluate(out details); }
+                catch (System.Exception e) { ok = false; details = e.Message; }
+                if (!ok && !check.IsAdvisory) failing++;
+
+                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
+                var icon = ok ? "TestPassed" : check.IsAdvisory ? "console.warnicon" : "TestFailed";
+                GUILayout.Label(EditorGUIUtility.IconContent(icon), GUILayout.Width(20));
+                EditorGUILayout.BeginVertical();
+                GUILayout.Label(check.Label, EditorStyles.boldLabel);
+                GUILayout.Label(details, EditorStyles.wordWrappedMiniLabel);
+                EditorGUILayout.EndVertical();
+                using (new EditorGUI.DisabledScope(ok))
+                {
+                    if (GUILayout.Button("Fix", GUILayout.Width(60)))
+                        RunFix(check);
+                }
+                EditorGUILayout.EndHorizontal();
+            }
+            EditorGUILayout.EndScrollView();
+
+            using (new EditorGUI.DisabledScope(failing == 0))
+            {
+                if (GUILayout.Button("Fix All", GUILayout.Height(28)))
+                {
+                    foreach (var check in _checks)
+                        if (!check.IsAdvisory && !SafeEvaluate(check))
+                            RunFix(check);
+                }
+            }
+            if (failing == 0)
+                EditorGUILayout.HelpBox("All required checks pass. You are ready to build VR.", MessageType.Info);
+        }
+
+        static bool SafeEvaluate(SetupCheck c)
+        {
+            try { return c.Evaluate(out _); } catch { return false; }
+        }
+
+        static void RunFix(SetupCheck check)
+        {
+            try { check.Fix(); }
+            catch (System.Exception e)
+            {
+                Debug.LogError($"[VR Base Setup] Fix failed for '{check.Label}': {e}");
+            }
+        }
+    }
+
+    /// <summary>Opens the setup window once per project after the package lands.</summary>
+    [InitializeOnLoad]
+    static class SetupWindowAutoOpen
+    {
+        const string Key = "Immrsiv.VRBase.SetupShown";
+        static SetupWindowAutoOpen()
+        {
+            if (Application.isBatchMode) return;
+            EditorApplication.delayCall += () =>
+            {
+                var projectKey = Key + "." + Application.dataPath.GetHashCode();
+                if (EditorPrefs.GetBool(projectKey, false)) return;
+                EditorPrefs.SetBool(projectKey, true);
+                VRBaseSetupWindow.Open();
+            };
+        }
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/Setup/VRBaseSetupWindow.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/VRBaseSetupWindow.cs.meta
new file mode 100644
index 0000000..004dcaa
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/Setup/VRBaseSetupWindow.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: a2f62dfbb56567d4eb222a284ddec54a
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs b/Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs
new file mode 100644
index 0000000..f5e13db
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs
@@ -0,0 +1,60 @@
+using System.Linq;
+using UnityEditor;
+using UnityEngine;
+
+namespace Immrsiv.VRBase.Editor
+{
+    /// <summary>Batch-mode validation: fails (exit 1) if any template prefab
+    /// has a missing script or a dangling object reference.</summary>
+    public static class ValidationCLI
+    {
+        static readonly string[] Prefabs =
+        {
+            "Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Environment.prefab",
+            "Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Grabbable.prefab",
+            "Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/ViveRig.prefab",
+        };
+
+        [MenuItem("Immrsiv/Dev/Scan Template Prefabs For Missing References")]
+        public static void ScanPrefabs()
+        {
+            int problems = 0;
+            foreach (var path in Prefabs)
+            {
+                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
+                if (root == null) { Debug.LogError($"[Scan] prefab not found: {path}"); problems++; continue; }
+
+                foreach (var t in root.GetComponentsInChildren<Transform>(true))
+                {
+                    var go = t.gameObject;
+                    foreach (var c in go.GetComponents<Component>())
+                    {
+                        if (c == null)
+                        {
+                            Debug.LogError($"[Scan] missing script on '{GetPath(t)}' in {path}");
+                            problems++;
+                            continue;
+                        }
+                        var so = new SerializedObject(c);
+                        var prop = so.GetIterator();
+                        while (prop.NextVisible(true))
+                        {
+                            if (prop.propertyType != SerializedPropertyType.ObjectReference) continue;
+                            if (prop.objectReferenceValue == null &&
+                                prop.objectReferenceInstanceIDValue != 0)
+                            {
+                                Debug.LogError($"[Scan] missing ref '{prop.propertyPath}' on {c.GetType().Name} at '{GetPath(t)}' in {path}");
+                                problems++;
+                            }
+                        }
+                    }
+                }
+            }
+            Debug.Log($"[Scan] complete. {problems} problem(s).");
+            if (Application.isBatchMode) EditorApplication.Exit(problems == 0 ? 0 : 1);
+        }
+
+        static string GetPath(Transform t) =>
+            t.parent == null ? t.name : GetPath(t.parent) + "/" + t.name;
+    }
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs.meta b/Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs.meta
new file mode 100644
index 0000000..32eca5b
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs.meta
@@ -0,0 +1,2 @@
+fileFormatVersion: 2
+guid: ef51a9d9207dfbc46b4723e22d04028e
\ No newline at end of file
diff --git a/Packages/com.immrsiv.vive-vrbase/README.md b/Packages/com.immrsiv.vive-vrbase/README.md
new file mode 100644
index 0000000..363671a
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/README.md
@@ -0,0 +1,31 @@
+# Immrsiv Vive VR Base
+
+Internal base package for Vive OpenXR development (Unity 6000.3 + URP).
+
+## Start a new project from the template (recommended)
+1. Fork/clone the VRBaseTemplate repository.
+2. Open it with Unity 6000.3.19f1. Done — everything below is already configured.
+
+## Add to an existing Unity 6 URP project
+1. Package Manager → **+** → *Install package from git URL…*
+   `https://github.com/LDRSG/VRBaseTemplate.git?path=Packages/com.immrsiv.vive-vrbase`
+2. The **VR Base Setup** window opens (or use menu **Immrsiv → VR Base Setup**).
+3. Click **Fix All** and follow the prompts (installing the Vive package and
+   changing the input handler each trigger a reload/restart — reopen the window
+   and continue until everything is green).
+
+## What you get
+- UPM dependencies: XR Plugin Management 4.5.4, XR Interaction Toolkit 3.3.2,
+  XR Hands 1.7.3, OpenXR 1.16.1, Input System, URP.
+- VIVE OpenXR Plugin 2.5.1 installed from this repository's internal copy
+  (never from Vive's GitHub).
+- Samples auto-imported: XRI Starter Assets + Hands Interaction Demo,
+  XR Hands HandVisualizer, VIVE OpenXR Samples + Toolkits.
+- Prefabs (drag into any scene): `Runtime/Prefabs/`
+  - **ViveRig** — XR Origin with controllers, hand tracking, grabbing,
+    teleport + continuous locomotion, controller/hand auto-switching.
+  - **Grabbable** — physics hand-interaction demo objects.
+  - **Environment** — ready test environment (racetrack terrain).
+- Project configuration via the setup window: Linear color space, Input System,
+  Android (minSdk 29 / ARM64 / IL2CPP / GLES3), OpenXR loader + Vive features,
+  VR-tuned URP assets ("VR Project Settings" sample).
diff --git a/Packages/com.immrsiv.vive-vrbase/README.md.meta b/Packages/com.immrsiv.vive-vrbase/README.md.meta
new file mode 100644
index 0000000..e09d785
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/README.md.meta
@@ -0,0 +1,7 @@
+fileFormatVersion: 2
+guid: b351eb86d1ddac344bf0443a701dbeb5
+TextScriptImporter:
+  externalObjects: {}
+  userData: 
+  assetBundleName: 
+  assetBundleVariant: 
diff --git a/Packages/com.immrsiv.vive-vrbase/Runtime.meta b/Packages/com.immrsiv.vive-vrbase/Runtime.meta
new file mode 100644
index 0000000..71e4834
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Runtime.meta
@@ -0,0 +1,8 @@
+fileFormatVersion: 2
+guid: d449f69110889d240871e8492e2a09d1
+folderAsset: yes
+DefaultImporter:
+  externalObjects: {}
+  userData: 
+  assetBundleName: 
+  assetBundleVariant: 
diff --git a/Packages/com.immrsiv.vive-vrbase/Runtime/Art.meta b/Packages/com.immrsiv.vive-vrbase/Runtime/Art.meta
new file mode 100644
index 0000000..fb03505
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Runtime/Art.meta
@@ -0,0 +1,8 @@
+fileFormatVersion: 2
+guid: 0bc13de9c64a09147a599b890bb28209
+folderAsset: yes
+DefaultImporter:
+  externalObjects: {}
+  userData: 
+  assetBundleName: 
+  assetBundleVariant: 
diff --git a/Packages/com.immrsiv.vive-vrbase/Runtime/Immrsiv.VRBase.asmdef b/Packages/com.immrsiv.vive-vrbase/Runtime/Immrsiv.VRBase.asmdef
new file mode 100644
index 0000000..eb9c8fa
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Runtime/Immrsiv.VRBase.asmdef
@@ -0,0 +1,9 @@
+{
+  "name": "Immrsiv.VRBase",
+  "rootNamespace": "Immrsiv.VRBase",
+  "references": [
+    "Unity.XR.Interaction.Toolkit",
+    "Unity.InputSystem"
+  ],
+  "autoReferenced": true
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/Runtime/Immrsiv.VRBase.asmdef.meta b/Packages/com.immrsiv.vive-vrbase/Runtime/Immrsiv.VRBase.asmdef.meta
new file mode 100644
index 0000000..6af55ce
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/Runtime/Immrsiv.VRBase.asmdef.meta
@@ -0,0 +1,7 @@
+fileFormatVersion: 2
+guid: e3417b597e429934388d246bfed06b53
+AssemblyDefinitionImporter:
+  externalObjects: {}
+  userData: 
+  assetBundleName: 
+  assetBundleVariant: 
diff --git a/Assets/Prefabs.meta b/Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs.meta
similarity index 77%
rename from Assets/Prefabs.meta
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs.meta
index 46dffd8..f1def91 100644
--- a/Assets/Prefabs.meta
+++ b/Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs.meta
@@ -1,5 +1,5 @@
 fileFormatVersion: 2
-guid: bbbd59ebb2c13b84b9a925c70ae3f736
+guid: ecbbf6d2401ad334b89f6a09cea269c3
 folderAsset: yes
 DefaultImporter:
   externalObjects: {}
diff --git a/Assets/Prefabs/Environment.prefab b/Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Environment.prefab
similarity index 99%
rename from Assets/Prefabs/Environment.prefab
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Environment.prefab
index c9bb678..543a188 100644
--- a/Assets/Prefabs/Environment.prefab
+++ b/Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Environment.prefab
@@ -1071,7 +1071,7 @@ TerrainCollider:
   m_PrefabInstance: {fileID: 0}
   m_PrefabAsset: {fileID: 0}
   m_GameObject: {fileID: 7269565489568359842}
-  m_Material: {fileID: 13400000, guid: 1477e370e47d68b49bedd702813ac5c0, type: 2}
+  m_Material: {fileID: 0}
   m_IncludeLayers:
     serializedVersion: 2
     m_Bits: 0
diff --git a/Assets/Prefabs/Environment.prefab.meta b/Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Environment.prefab.meta
similarity index 100%
rename from Assets/Prefabs/Environment.prefab.meta
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Environment.prefab.meta
diff --git a/Assets/Prefabs/Grabbable.prefab b/Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Grabbable.prefab
similarity index 100%
rename from Assets/Prefabs/Grabbable.prefab
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Grabbable.prefab
diff --git a/Assets/Prefabs/Grabbable.prefab.meta b/Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Grabbable.prefab.meta
similarity index 100%
rename from Assets/Prefabs/Grabbable.prefab.meta
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Grabbable.prefab.meta
diff --git a/Assets/Prefabs/ViveRig.prefab b/Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/ViveRig.prefab
similarity index 100%
rename from Assets/Prefabs/ViveRig.prefab
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/ViveRig.prefab
diff --git a/Assets/Prefabs/ViveRig.prefab.meta b/Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/ViveRig.prefab.meta
similarity index 100%
rename from Assets/Prefabs/ViveRig.prefab.meta
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/ViveRig.prefab.meta
diff --git a/Assets/Scripts.meta b/Packages/com.immrsiv.vive-vrbase/Runtime/Scripts.meta
similarity index 77%
rename from Assets/Scripts.meta
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Scripts.meta
index 0e60e21..45578d8 100644
--- a/Assets/Scripts.meta
+++ b/Packages/com.immrsiv.vive-vrbase/Runtime/Scripts.meta
@@ -1,5 +1,5 @@
 fileFormatVersion: 2
-guid: fd05ad8d65ebc264ea78c9df61ec7e99
+guid: a05bad1be56d8a447b74b233ab8b7a5d
 folderAsset: yes
 DefaultImporter:
   externalObjects: {}
diff --git a/Assets/Scripts/Controllers/SwitchControllerHandController.cs b/Packages/com.immrsiv.vive-vrbase/Runtime/Scripts/SwitchControllerHandController.cs
similarity index 100%
rename from Assets/Scripts/Controllers/SwitchControllerHandController.cs
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Scripts/SwitchControllerHandController.cs
diff --git a/Assets/Scripts/Controllers/SwitchControllerHandController.cs.meta b/Packages/com.immrsiv.vive-vrbase/Runtime/Scripts/SwitchControllerHandController.cs.meta
similarity index 100%
rename from Assets/Scripts/Controllers/SwitchControllerHandController.cs.meta
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Scripts/SwitchControllerHandController.cs.meta
diff --git a/Assets/Scripts/Controllers/TeleportActivatorController.cs b/Packages/com.immrsiv.vive-vrbase/Runtime/Scripts/TeleportActivatorController.cs
similarity index 100%
rename from Assets/Scripts/Controllers/TeleportActivatorController.cs
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Scripts/TeleportActivatorController.cs
diff --git a/Assets/Scripts/Controllers/TeleportActivatorController.cs.meta b/Packages/com.immrsiv.vive-vrbase/Runtime/Scripts/TeleportActivatorController.cs.meta
similarity index 100%
rename from Assets/Scripts/Controllers/TeleportActivatorController.cs.meta
rename to Packages/com.immrsiv.vive-vrbase/Runtime/Scripts/TeleportActivatorController.cs.meta
diff --git a/Packages/com.immrsiv.vive-vrbase/package.json b/Packages/com.immrsiv.vive-vrbase/package.json
new file mode 100644
index 0000000..7c477c9
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/package.json
@@ -0,0 +1,22 @@
+{
+  "name": "com.immrsiv.vive-vrbase",
+  "version": "1.0.0",
+  "displayName": "Immrsiv Vive VR Base",
+  "description": "Internal VR base template: XR package prerequisites, ready-made VR prefabs (Environment, Grabbable, ViveRig) and a project setup window for Vive OpenXR development.",
+  "unity": "6000.3",
+  "dependencies": {
+    "com.unity.xr.management": "4.5.4",
+    "com.unity.xr.interaction.toolkit": "3.3.2",
+    "com.unity.xr.hands": "1.7.3",
+    "com.unity.xr.openxr": "1.16.1",
+    "com.unity.inputsystem": "1.19.0",
+    "com.unity.render-pipelines.universal": "17.3.0"
+  },
+  "samples": [
+    {
+      "displayName": "VR Project Settings",
+      "description": "URP pipeline assets, renderers and volume profile preconfigured for VR (PC + Mobile).",
+      "path": "Samples~/VR Project Settings"
+    }
+  ]
+}
diff --git a/Packages/com.immrsiv.vive-vrbase/package.json.meta b/Packages/com.immrsiv.vive-vrbase/package.json.meta
new file mode 100644
index 0000000..6cbe2f1
--- /dev/null
+++ b/Packages/com.immrsiv.vive-vrbase/package.json.meta
@@ -0,0 +1,7 @@
+fileFormatVersion: 2
+guid: 1c407208af9b5834ca23e74219154c55
+PackageManifestImporter:
+  externalObjects: {}
+  userData: 
+  assetBundleName: 
+  assetBundleVariant: 
diff --git a/Packages/manifest.json b/Packages/manifest.json
index 7210a27..0bc7269 100644
--- a/Packages/manifest.json
+++ b/Packages/manifest.json
@@ -1,6 +1,5 @@
 {
   "dependencies": {
-    "com.htc.upm.vive.openxr": "https://github.com/ViveSoftware/VIVE-OpenXR.git?path=com.htc.upm.vive.openxr",
     "com.unity.ai.navigation": "2.0.13",
     "com.unity.collab-proxy": "2.12.4",
     "com.unity.ide.rider": "3.0.40",
diff --git a/Packages/packages-lock.json b/Packages/packages-lock.json
index 6a9a54e..39b0bc6 100644
--- a/Packages/packages-lock.json
+++ b/Packages/packages-lock.json
@@ -1,16 +1,28 @@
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
+    },
+    "com.immrsiv.vive-vrbase": {
+      "version": "file:com.immrsiv.vive-vrbase",
+      "depth": 0,
+      "source": "embedded",
+      "dependencies": {
+        "com.unity.xr.management": "4.5.4",
+        "com.unity.xr.interaction.toolkit": "3.3.2",
+        "com.unity.xr.hands": "1.7.3",
+        "com.unity.xr.openxr": "1.16.1",
+        "com.unity.inputsystem": "1.19.0",
+        "com.unity.render-pipelines.universal": "17.3.0"
+      }
     },
     "com.unity.ai.navigation": {
       "version": "2.0.13",
diff --git a/ProjectSettings/GraphicsSettings.asset b/ProjectSettings/GraphicsSettings.asset
index d4a70b7..ac79f77 100644
--- a/ProjectSettings/GraphicsSettings.asset
+++ b/ProjectSettings/GraphicsSettings.asset
@@ -37,7 +37,7 @@ GraphicsSettings:
   m_PreloadedShaders: []
   m_PreloadShadersBatchTimeLimit: -1
   m_SpritesDefaultMaterial: {fileID: 10754, guid: 0000000000000000f000000000000000, type: 0}
-  m_CustomRenderPipeline: {fileID: 0}
+  m_CustomRenderPipeline: {fileID: 11400000, guid: 4b83569d67af61e458304325a23e5dfd, type: 2}
   m_TransparencySortMode: 0
   m_TransparencySortAxis: {x: 0, y: 0, z: 1}
   m_DefaultRenderingPath: 1
@@ -59,6 +59,8 @@ GraphicsSettings:
   m_AlbedoSwatchInfos: []
   m_RenderPipelineGlobalSettingsMap:
     UnityEngine.Rendering.Universal.UniversalRenderPipeline: {fileID: 11400000, guid: 18dc0cd2c080841dea60987a38ce93fa, type: 2}
+  m_ShaderBuildSettings:
+    keywordDeclarationOverrides: []
   m_LightsUseLinearIntensity: 1
   m_LightsUseColorTemperature: 1
   m_LogWhenShaderIsCompiled: 0
diff --git a/ProjectSettings/QualitySettings.asset b/ProjectSettings/QualitySettings.asset
index 06e9a34..7ac0b57 100644
--- a/ProjectSettings/QualitySettings.asset
+++ b/ProjectSettings/QualitySettings.asset
@@ -6,7 +6,7 @@ QualitySettings:
   serializedVersion: 5
   m_CurrentQuality: 1
   m_QualitySettings:
-  - serializedVersion: 4
+  - serializedVersion: 5
     name: Mobile
     pixelLightCount: 2
     shadows: 2
@@ -34,6 +34,7 @@ QualitySettings:
     adaptiveVsyncExtraA: 0
     adaptiveVsyncExtraB: 0
     lodBias: 1
+    meshLodThreshold: 1
     maximumLODLevel: 0
     enableLODCrossFade: 1
     streamingMipmapsActive: 0
@@ -59,7 +60,7 @@ QualitySettings:
     terrainMaxTrees: 50
     excludedTargetPlatforms:
     - Standalone
-  - serializedVersion: 4
+  - serializedVersion: 5
     name: PC
     pixelLightCount: 2
     shadows: 2
@@ -87,6 +88,7 @@ QualitySettings:
     adaptiveVsyncExtraA: 0
     adaptiveVsyncExtraB: 0
     lodBias: 2
+    meshLodThreshold: 1
     maximumLODLevel: 0
     enableLODCrossFade: 1
     streamingMipmapsActive: 0
diff --git a/README.md b/README.md
new file mode 100644
index 0000000..21d3491
--- /dev/null
+++ b/README.md
@@ -0,0 +1,17 @@
+# Immrsiv VR Base Template
+
+A complete VR development template for Unity 6000.3 with URP and Vive OpenXR.
+
+## Using the VR Base package
+
+### Start a new project from the template (recommended)
+1. Fork/clone the VRBaseTemplate repository.
+2. Open it with Unity 6000.3.19f1. Done — everything below is already configured.
+
+### Add to an existing Unity 6 URP project
+1. Package Manager → **+** → *Install package from git URL…*
+   `https://github.com/LDRSG/VRBaseTemplate.git?path=Packages/com.immrsiv.vive-vrbase`
+2. The **VR Base Setup** window opens (or use menu **Immrsiv → VR Base Setup**).
+3. Click **Fix All** and follow the prompts (installing the Vive package and changing the input handler each trigger a reload/restart — reopen the window and continue until everything is green).
+
+For full details, see [Packages/com.immrsiv.vive-vrbase/README.md](Packages/com.immrsiv.vive-vrbase/README.md).

## Samples~ + Art: names only
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/Materials.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/Materials/MAT_Hand.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/Materials/MAT_Hand.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Materials.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Materials/TerrainMaterial.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Materials/TerrainMaterial.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/CliffLayer.asset
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/CliffLayer.asset.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/ConcreteLayer.asset
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/ConcreteLayer.asset.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/DirtLayer.asset
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/DirtLayer.asset.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/GrassLayer.asset
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/GrassLayer.asset.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/IceLayer.terrainlayer
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/IceLayer.terrainlayer.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/SandLayer.asset
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/TerrainLayers/SandLayer.asset.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/CliffAlbedo.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/CliffAlbedo.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/CliffNormal.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/CliffNormal.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/ConcreteAlbedo.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/ConcreteAlbedo.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/ConcreteNormal.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/ConcreteNormal.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/DirtAlbedo.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/DirtAlbedo.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/DirtNormal.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/DirtNormal.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/GrassAlbedo.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/GrassAlbedo.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/GrassNormal.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/GrassNormal.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/IceAlbedo.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/IceAlbedo.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/IceNormal.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/IceNormal.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/RoadAlbedo.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/RoadAlbedo.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/RoadDirtAlbedo.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/RoadDirtAlbedo.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/RoadDirtNormal.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/RoadDirtNormal.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/RoadNormal.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/RoadNormal.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/SandAlbedo.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/SandAlbedo.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/SandNormal.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Textures/Ground/SandNormal.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/Foliage.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond01AlbedoAlpha.psd
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond01AlbedoAlpha.psd.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond02AlbedoAlpha.psd
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond02AlbedoAlpha.psd.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/Foliage/Mayflower.png
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/Foliage/Mayflower.png.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark.tga
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark.tga.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark_Normal.tga
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark_Normal.tga.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/Billboard.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/Billboard.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_0.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_0.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_1.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_1.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Fronds_2.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Fronds_2.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Leaves_3.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Leaves_3.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_0.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_0.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_1.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_1.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Fronds_2.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Fronds_2.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Leaves_3.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Leaves_3.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_0.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_0.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_1.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_1.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Leaves_3.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Leaves_3.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop.spm
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop.spm.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas.tga
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas.tga.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards.tga
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards.tga.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards_Normal.tga
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards_Normal.tga.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Normal.tga
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Normal.tga.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/Effects.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Flare50mm.psd
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Flare50mm.psd.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Sun.flare
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Sun.flare.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/Prefabs.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/Prefabs/Water.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/Prefabs/Water/Water.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/Prefabs/Water/Water.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.fbx
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.fbx.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Materials.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Materials/road_material.mat
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Materials/road_material.mat.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Racetrack.fbx
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Racetrack.fbx.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Terrain.meta
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Terrain/RacetrackTerrain.asset
A	Packages/com.immrsiv.vive-vrbase/Runtime/Art/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Terrain/RacetrackTerrain.asset.meta
A	Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings/Settings/DefaultVolumeProfile.asset
A	Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings/Settings/DefaultVolumeProfile.asset.meta
A	Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings/Settings/Mobile_RPAsset.asset
A	Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings/Settings/Mobile_RPAsset.asset.meta
A	Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings/Settings/Mobile_Renderer.asset
A	Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings/Settings/Mobile_Renderer.asset.meta
A	Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings/Settings/PC_RPAsset.asset
A	Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings/Settings/PC_RPAsset.asset.meta
A	Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings/Settings/PC_Renderer.asset
A	Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings/Settings/PC_Renderer.asset.meta
