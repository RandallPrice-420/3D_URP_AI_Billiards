using Assets.Scenes.Billiards.Scripts;
using System.Linq;
using UnityEditor;
using UnityEngine;


namespace Assets.Scenes.Billiards.Editor
{
    // Keeps the theme's track list in step with the Audio/Music folder.
    public sealed class MusicLibrary : AssetPostprocessor
    {
        private const string Folder    = "Assets/Scenes/Billiards/Audio/Music";
        private const string ThemePath = "Assets/Scenes/Billiards/UiTheme.asset";



        // Music streams from disk rather than being decompressed into memory.
        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(Folder + "/"))
            {
                return;
            }

            AudioImporter               importer = (AudioImporter)assetImporter;
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;

            settings.loadType              = AudioClipLoadType.Streaming;
            importer.defaultSampleSettings = settings;

        }   // OnPreprocessAudio()


        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            if (imported.Concat(deleted).Concat(moved).Concat(movedFrom).Any(p => p.StartsWith(Folder + "/")))
            {
                EditorApplication.delayCall += Refresh;
            }

        }   // OnPostprocessAllAssets()


        [MenuItem("Tools/Billiards/Refresh Music List")]
        public static void Refresh()
        {
            UiTheme theme = AssetDatabase.LoadAssetAtPath<UiTheme>(ThemePath);

            if (theme == null || !AssetDatabase.IsValidFolder(Folder))
            {
                return;
            }

            theme.tracks = AssetDatabase.FindAssets("t:AudioClip", new[] { Folder })
                                        .Select(AssetDatabase.GUIDToAssetPath)
                                        .OrderBy(path => path)
                                        .Select(AssetDatabase.LoadAssetAtPath<AudioClip>)
                                        .ToArray();

            EditorUtility.SetDirty(theme);
            AssetDatabase.SaveAssets();

        }   // Refresh()


    }   // class MusicLibrary

}   // namespace Assets.Scenes.Billiards.Editor
