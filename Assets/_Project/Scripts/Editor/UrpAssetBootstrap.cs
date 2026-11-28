using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Silkspan.EditorTools
{
    /// <summary>
    /// Creates a 2D URP asset the first time the project is opened, then assigns it
    /// to Graphics and every quality level. Hand-authored pipeline YAML goes stale
    /// between URP versions; the editor API does not.
    /// </summary>
    [InitializeOnLoad]
    public static class UrpAssetBootstrap
    {
        const string Folder = "Assets/_Project/Settings";
        const string RendererPath = Folder + "/Renderer2D.asset";
        const string PipelinePath = Folder + "/PC_UniversalRP.asset";

        static UrpAssetBootstrap()
        {
            EditorApplication.delayCall += Ensure;
        }

        [MenuItem("Silkspan/Ensure URP Pipeline")]
        public static void Ensure()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            try
            {
                EnsureFolder(Folder);
                Renderer2DData renderer = AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath);
                if (renderer == null)
                {
                    renderer = ScriptableObject.CreateInstance<Renderer2DData>();
                    AssetDatabase.CreateAsset(renderer, RendererPath);
                    EditorUtility.SetDirty(renderer);
                }

                UniversalRenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
                if (pipeline == null)
                {
                    pipeline = UniversalRenderPipelineAsset.Create(renderer);
                    AssetDatabase.CreateAsset(pipeline, PipelinePath);
                }

                if (GraphicsSettings.defaultRenderPipeline != pipeline)
                {
                    GraphicsSettings.defaultRenderPipeline = pipeline;
                }

                int current = QualitySettings.GetQualityLevel();
                for (int i = 0; i < QualitySettings.count; i++)
                {
                    QualitySettings.SetQualityLevel(i, false);
                    QualitySettings.renderPipeline = pipeline;
                }

                QualitySettings.SetQualityLevel(current, true);
                EnsureGlobalSettings();
                AssetDatabase.SaveAssets();
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Strand Bureau could not create the URP asset automatically. Use Silkspan/Ensure URP Pipeline after packages finish importing.\n" + exception.Message);
            }
        }

        static void EnsureGlobalSettings()
        {
            MethodInfo ensure = typeof(UniversalRenderPipelineGlobalSettings).GetMethod(
                "Ensure",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (ensure == null)
            {
                return;
            }

            ParameterInfo[] parameters = ensure.GetParameters();
            if (parameters.Length == 0)
            {
                ensure.Invoke(null, null);
            }
            else if (parameters.Length == 1 && parameters[0].ParameterType == typeof(bool))
            {
                ensure.Invoke(null, new object[] { true });
            }
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}
