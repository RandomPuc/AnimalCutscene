using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AnimalCutscene.EditorTools
{
    /// <summary>
    /// Upgrades old asset/meta files (e.g. from Asset Store packs) to the current Unity format.
    /// Select one or more folders in the Project window, then use Tools > AnimalCutscene > Reserialize Selected.
    /// </summary>
    public static class ReserializeTools
    {
        [MenuItem("Tools/AnimalCutscene/Reserialize Selected")]
        private static void ReserializeSelected()
        {
            string[] folders = Selection.assetGUIDs
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(AssetDatabase.IsValidFolder)
                .ToArray();

            if (folders.Length == 0)
            {
                Debug.LogWarning("Reserialize: select at least one folder in the Project window first.");
                return;
            }

            string[] paths = AssetDatabase.FindAssets(string.Empty, folders)
                .Select(AssetDatabase.GUIDToAssetPath)
                .Distinct()
                .ToArray();

            AssetDatabase.ForceReserializeAssets(paths, ForceReserializeAssetsOptions.ReserializeAssetsAndMetadata);
            Debug.Log($"Reserialize: upgraded {paths.Length} assets in {string.Join(", ", folders)}.");
        }
    }
}
