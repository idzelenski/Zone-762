using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

namespace Zone762.EditorTools
{
    /// <summary>Creates and assigns URP renderer/pipeline assets after Package Manager resolves URP.</summary>
    [InitializeOnLoad]
    internal static class Zone762ProjectSetup
    {
        private const string SettingsFolder = "Assets/Settings";
        private const string RendererPath = SettingsFolder + "/Zone762_Renderer.asset";
        private const string PipelinePath = SettingsFolder + "/Zone762_URP.asset";

        static Zone762ProjectSetup() { EditorApplication.delayCall += ConfigureProject; }

        [MenuItem("Zone 762/Configure project and URP")]
        private static void ConfigureProject()
        {
            ConfigurePlayerSettings();
            ConfigureUrp();
        }

        private static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = "Zone 762";
            PlayerSettings.productName = "Zone 762";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.idzelenski.zone762");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.idzelenski.zone762");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.idzelenski.zone762");
        }

        private static void ConfigureUrp()
        {
            Type pipelineType = Type.GetType("UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset, Unity.RenderPipelines.Universal.Runtime");
            Type rendererType = Type.GetType("UnityEngine.Rendering.Universal.UniversalRendererData, Unity.RenderPipelines.Universal.Runtime");
            if (pipelineType == null || rendererType == null)
            {
                Debug.Log("Zone 762: URP package is still resolving. Run Zone 762 > Configure project and URP after Package Manager finishes.");
                return;
            }
            if (GraphicsSettings.defaultRenderPipeline != null && pipelineType.IsInstanceOfType(GraphicsSettings.defaultRenderPipeline)) return;

            try
            {
                EnsureFolder("Assets", "Settings");
                ScriptableObject renderer = AssetDatabase.LoadAssetAtPath<ScriptableObject>(RendererPath);
                if (renderer == null)
                {
                    renderer = ScriptableObject.CreateInstance(rendererType);
                    renderer.name = "Zone762_Renderer";
                    AssetDatabase.CreateAsset(renderer, RendererPath);
                }

                RenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(PipelinePath);
                if (pipeline == null)
                {
                    MethodInfo factory = pipelineType.GetMethods(BindingFlags.Public | BindingFlags.Static)
                        .FirstOrDefault(method => method.Name == "Create" && method.GetParameters().Length == 1 &&
                            method.GetParameters()[0].ParameterType.IsAssignableFrom(rendererType));
                    if (factory != null) pipeline = factory.Invoke(null, new object[] { renderer }) as RenderPipelineAsset;
                    if (pipeline == null)
                    {
                        pipeline = ScriptableObject.CreateInstance(pipelineType) as RenderPipelineAsset;
                        if (pipeline == null) throw new InvalidOperationException("Could not create the URP pipeline asset.");
                        SerializedObject serialized = new SerializedObject(pipeline);
                        SerializedProperty renderers = serialized.FindProperty("m_RendererDataList");
                        if (renderers == null) throw new InvalidOperationException("URP renderer list was not found.");
                        renderers.arraySize = 1;
                        renderers.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
                        serialized.ApplyModifiedPropertiesWithoutUndo();
                    }
                    pipeline.name = "Zone762_URP";
                    AssetDatabase.CreateAsset(pipeline, PipelinePath);
                }

                GraphicsSettings.defaultRenderPipeline = pipeline;
                int currentQuality = QualitySettings.GetQualityLevel();
                try
                {
                    for (int i = 0; i < QualitySettings.names.Length; i++)
                    {
                        QualitySettings.SetQualityLevel(i, false);
                        QualitySettings.renderPipeline = pipeline;
                    }
                }
                finally { QualitySettings.SetQualityLevel(currentQuality, false); }
                EditorUtility.SetDirty(pipeline);
                AssetDatabase.SaveAssets();
                Debug.Log("Zone 762: URP configured successfully.");
            }
            catch (Exception exception)
            {
                Debug.LogError("Zone 762: URP setup failed. The project can still open; create a URP Asset with Universal Renderer from Assets > Create > Rendering if needed. Details: " + exception.Message);
            }
        }

        private static void EnsureFolder(string parent, string folderName)
        {
            string path = parent + "/" + folderName;
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
