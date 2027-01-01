using Assets.Scenes.Billiards.Scripts;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;


namespace Assets.Scenes.Billiards.Editor
{
    // Fills PoolTableLook from the FeltColors and TableTops folders.
    public static class TableLibrary
    {
        private const string FeltFolder = "Assets/Scenes/Billiards/Materials/FeltColors";
        private const string RoomFolder = "Assets/Scenes/Billiards/Prefabs/Rooms";
        private const string TopFolder  = "Assets/Scenes/Billiards/Textures and Sprites/TableTops";

        // Pixels in each source image: width, height, frame edge (L, T, R, B), cushion line (L, T, R, B).
        private static readonly Dictionary<string, int[]> Measurements = new()
        {
            // [width, height, left_frame, top_frame, right_frame, bottom_frame,
            //  left_cushion, top_cushion, right_cushion, bottom_cushion]
            { "TableTop_1",  new[] { 614, 328,  49, 17, 566, 313,  86+50,  69, 526-50, 275 } },
            { "TableTop_2",  new[] { 614, 328,  36,  4, 578, 322,  76,  44, 540, 284 } },
            { "TableTop_3",  new[] { 614, 328,  22,  0, 595, 327,  51,  39, 567, 285 } },
            { "TableTop_4",  new[] { 614, 328,  42, 31, 573, 297,  71,  60, 544, 269 } },
            { "TableTop_5",  new[] { 792, 447,  14, 18, 784, 433,  60,  61, 741, 389 } },
            { "TableTop_6",  new[] { 777, 440,  15, 13, 776, 431,  54,  52, 735, 392 } },
            { "TableTop_7",  new[] { 777, 440, 109, 65, 676, 377, 133, 107, 654, 350 } },
            { "TableTop_8",  new[] { 638, 360,   3,  5, 636, 358,  65,  48, 594, 314 } },
            { "TableTop_9",  new[] { 793, 423,  10, 14, 790, 409,  73,  68, 729, 352 } },
            { "TableTop_10", new[] { 720, 417,   3, 11, 714, 405,  29,  59, 694, 364 } },
            { "TableTop_11", new[] { 737, 447,  19, 25, 725, 426,  62,  77, 688, 383 } },
            { "TableTop_12", new[] { 590, 314,  16, 17, 564, 299,  46,  63, 546, 270 } }
        };



        [MenuItem("Tools/Billiards/Refresh Table Options")]
        public static void Refresh()
        {
            PoolGame game = Object.FindObjectOfType<PoolGame>();

            if (EditorApplication.isPlaying || game == null)
            {
                Debug.LogWarning("Table options not refreshed: stop Play mode and open the Billiards scene.");

                return;
            }

           
            if (!game.TryGetComponent<PoolTableLook>(out var look))
            {
                look = game.gameObject.AddComponent<PoolTableLook>();
            }

            look.feltColors = Load<Material>  ("t:Material",  FeltFolder).ToArray();
            look.rooms      = Load<GameObject>("t:Prefab",    RoomFolder).ToArray();
            look.skins      = Load<Texture2D> ("t:Texture2D", TopFolder)
                             .Where(image => Measurements.ContainsKey(image.name))
                             .Select(Skin)
                             .ToArray();

            EditorUtility     .SetDirty(look);
            EditorSceneManager.MarkSceneDirty(game.gameObject.scene);
            EditorSceneManager.SaveScene     (game.gameObject.scene);

            Debug.Log($"Table options: {look.feltColors.Length} felt colors, {look.skins.Length} table styles, {look.rooms.Length} rooms.");

        }   // Refresh()


        // Sorted so that TableTop_2 comes before TableTop_10.
        private static IEnumerable<T> Load<T>(string filter, string folder) where T : Object =>
            AssetDatabase.FindAssets(filter, new[] { folder })
                         .Select(AssetDatabase.GUIDToAssetPath)
                         .OrderBy(path => path.Length)
                         .ThenBy(path => path)
                         .Select(AssetDatabase.LoadAssetAtPath<T>);


        private static TableSkin Skin(Texture2D image)
        {
            int[] m      = Measurements[image.name];
            float width  = m[0];
            float height = m[1];

            return new TableSkin
            {
                image = image,
                u     = new Vector4(m[2] / width, m[6] / width, m[8] / width, m[4] / width),
                v     = new Vector4(1f - m[5] / height, 1f - m[9] / height, 1f - m[7] / height, 1f - m[3] / height)
            };

        }   // Skin()


    }   // class TableLibrary

}   // namespace Assets.Scenes.Billiards.Editor
