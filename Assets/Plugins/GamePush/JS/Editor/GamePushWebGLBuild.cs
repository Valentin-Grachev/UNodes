#if DISABLE_GAMEPUSH
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace UNodes.Editor
{
    internal sealed class GamePushWebGLBuild : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        private const string PluginFolder = "Assets/Plugins/GamePush/JS/";
        private static readonly List<PluginImporter> ExcludedPlugins = new();

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.WebGL)
                return;

            EditorApplication.update += RestoreAfterBuild;
            EditorApplication.quitting += RestorePlugins;
            AssemblyReloadEvents.beforeAssemblyReload += RestorePlugins;

            foreach (var importer in PluginImporter.GetAllImporters())
            {
                if (!importer.assetPath.StartsWith(PluginFolder, StringComparison.Ordinal) ||
                    !importer.GetCompatibleWithPlatform(BuildTarget.WebGL))
                    continue;

                // Unity 6.3's WebGL pipeline collects these plug-ins by platform compatibility.
                ExcludedPlugins.Add(importer);
                importer.SetCompatibleWithPlatform(BuildTarget.WebGL, false);
            }
        }

        public void OnPostprocessBuild(BuildReport report) => RestorePlugins();

        private static void RestoreAfterBuild()
        {
            if (!BuildPipeline.isBuildingPlayer)
                RestorePlugins();
        }

        private static void RestorePlugins()
        {
            EditorApplication.update -= RestoreAfterBuild;
            EditorApplication.quitting -= RestorePlugins;
            AssemblyReloadEvents.beforeAssemblyReload -= RestorePlugins;

            foreach (var importer in ExcludedPlugins)
            {
                if (importer != null)
                    importer.SetCompatibleWithPlatform(BuildTarget.WebGL, true);
            }

            ExcludedPlugins.Clear();
        }
    }
}
#endif
