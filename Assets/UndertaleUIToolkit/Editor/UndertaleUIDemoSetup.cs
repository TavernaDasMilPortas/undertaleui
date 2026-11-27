#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UndertaleEducationUI;

namespace UndertaleEducationUI.Editor
{
    public static class UndertaleUIDemoSetup
    {
        private const string Root = "Assets/UndertaleUIToolkit";
        [MenuItem("Tools/Undertale UI Study/1 - Create Demo Scene (1920x1080)")]
        public static void CreateDemoScene()
        {
            CreateDemoSceneInternal(showDialog: !Application.isBatchMode);
        }

        public static void CreateDemoSceneSilent()
        {
            CreateDemoSceneInternal(showDialog: false);
        }

        private static void CreateDemoSceneInternal(bool showDialog)
        {
            if (!AssetDatabase.IsValidFolder(Root + "/Scenes")) AssetDatabase.CreateFolder(Root, "Scenes");
            if (!AssetDatabase.IsValidFolder(Root + "/Settings")) AssetDatabase.CreateFolder(Root, "Settings");
            var panelPath = Root + "/Settings/UndertalePanelSettings.asset";
            PanelSettings panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(panelPath);
            if (panel == null)
            {
                panel = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panel, panelPath);
            }
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panel.match = 0.5f;
            EditorUtility.SetDirty(panel);
            var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Root + "/UI/UndertaleScreens.uxml");
            if (uxml == null)
            {
                if (showDialog) EditorUtility.DisplayDialog("UXML not found", "Import the ZIP under the Assets/ directory, then try again.", "OK");
                else Debug.LogError("UndertaleUI: UXML not found at " + Root + "/UI/UndertaleScreens.uxml");
                return;
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGO = new GameObject("Main Camera");
            var cam = camGO.AddComponent<Camera>();
            camGO.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;
            camGO.transform.position = new Vector3(0, 0, -10);
            var uiGo = new GameObject("Undertale UI Toolkit - 3 Functional Screens");
            var document = uiGo.AddComponent<UIDocument>();
            document.panelSettings = panel;
            document.visualTreeAsset = uxml;
            uiGo.AddComponent<UndertaleUIController>();
            EditorSceneManager.MarkSceneDirty(scene);
            var scenePath = Root + "/Scenes/UndertaleUIDemo.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            RegisterSceneInBuildSettings(scenePath);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = uiGo;
            if (showDialog) EditorUtility.DisplayDialog("Done", "Demo scene created at " + scenePath + "\nSet Game view to 1920x1080 and press Play.", "OK");
            else Debug.Log("Undertale UI Study: Demo scene created at " + scenePath);
        }

        private static void RegisterSceneInBuildSettings(string scenePath)
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(scenePath, true)
            };
            foreach (var existing in EditorBuildSettings.scenes)
            {
                if (existing.path != scenePath)
                {
                    scenes.Add(existing);
                }
            }
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        [MenuItem("Tools/Undertale UI Study/2 - Set Pixel Art Texture Import")]
        public static void SetPixelArtTextureImport()
        {
            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { Root + "/Resources/UndertaleUI" });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                importer.textureType = TextureImporterType.Default;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.filterMode = FilterMode.Point;
                settings.mipmapEnabled = false;
                importer.SetTextureSettings(settings);
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            AssetDatabase.Refresh();
            Debug.Log("Undertale UI Study: All " + guids.Length + " textures have Point filtering, no mipmaps and no compression.");
        }
    }
}
#endif
