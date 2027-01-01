using Assets.Scenes.Billiards.Scripts;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;


namespace Assets.Scenes.Billiards.Editor
{
    // Builds one room prefab for each picture in the Pool Halls folder.
    // Run from Tools > Billiards > Build Pool Hall Prefabs.
    public static class PoolHallPrefabs
    {
        private const string Folder = "Assets/Scenes/Billiards/Prefabs/Rooms";

        private const float Floor  = -8f;    // 10 units = 1 m.
        private const float HalfX  = 45f;
        private const float HalfZ  = 40f;
        private const float Height = 32f;

        // Walls, named as seen from the default camera.
        private const int Back = 0, Front = 1, Left = 2, Right = 3;

        private static Transform                    room;
        private static Transform                    overhead;
        private static Transform                    parent;
        private static string                       materials;
        private static System.Random                random;
        private static Dictionary<string, Material> cache;



        [MenuItem("Tools/Billiards/Build Pool Hall Prefabs")]
        public static void BuildAll()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("Stop Play mode before building the pool hall prefabs.");

                return;
            }

            Action[] halls =
            {
                SaloonBar, ModernDark, GreenPanelled, ClubStudy, RedSportsDen, VintageLounge,
                PersianPalace, HotelLounge, CozyPub, GrandLibrary, CollectorsRoom, NeonArcade
            };

            EnsureFolder(Folder + "/Materials");

            for (int i = 0; i < halls.Length; i++)
            {
                string name = $"PoolHall_{i + 1}";

                materials = $"{Folder}/Materials/{name}";
                EnsureFolder(materials);

                cache    = new Dictionary<string, Material>();
                random   = new System.Random(i + 11);
                room     = new GameObject(name).transform;
                overhead = new GameObject("Overhead").transform;
                overhead.SetParent(room);
                overhead.gameObject.AddComponent<RoomOverhead>();
                parent = room;

                halls[i]();

                PrefabUtility.SaveAsPrefabAsset(room.gameObject, $"{Folder}/{name}.prefab");
                Object.DestroyImmediate(room.gameObject);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"Built {halls.Length} pool hall prefabs in {Folder}.");

        }   // BuildAll()


        // ---- The twelve halls -------------------------------------------------------------


        private static void SaloonBar()
        {
            Color wood = Rgb(90, 48, 28);
            Shell(Rgb(78, 44, 28), Rgb(55, 30, 20), Rgb(150, 90, 40), Planks(Rgb(120, 66, 32)), Rgb(40, 24, 18), Rgb(95, 60, 65));
            Bar(Back, 16f, 30f, wood, Rgb(255, 70, 110));
            Shelves(Back, -28f, 14f, wood, Rgb(70, 190, 255), 0);
            Frames(Back, -10f, 15f, 1, 11f, 15f, Rgb(150, 60, 190));
            Frames(Left, 0f, 13f, 5, 7f, 6f, Rgb(210, 90, 60));
            Frames(Right, 0f, 13f, 4, 7f, 9f, Rgb(70, 130, 200));
            Stools(Back, 16f, 4, Rgb(40, 20, 14), wood);
            Beams(wood, 15f);
            Dome(Rgb(190, 30, 30), 3, Rgb(255, 160, 130));
            Lights(Rgb(255, 205, 165), Rgb(255, 60, 110), Rgb(80, 150, 255));
            TableBase(wood, Rgb(40, 22, 14));

        }   // SaloonBar()


        private static void ModernDark()
        {
            Color wood = Rgb(70, 45, 30);
            Shell(Rgb(108, 106, 103), Rgb(108, 106, 103), Rgb(60, 58, 56), Carpet(Rgb(70, 66, 60), Rgb(80, 75, 68)), Rgb(190, 186, 180), Rgb(100, 96, 92));
            Box("Feature Wall", Back, 0f, 0.6f, 13f, new Vector3(40f, 26f, 1f), Mat(wood));
            Shelves(Back, -12f, 9f, Rgb(30, 22, 18), Rgb(255, 215, 160), 2);
            Shelves(Back,  12f, 9f, Rgb(30, 22, 18), Rgb(255, 215, 160), 2);
            CueRack(Back, 0f, Rgb(35, 30, 28));
            Plant(new Vector2(-30f, 34f), true);
            Frames(Back, 30f, 14f, 1, 9f, 14f, Rgb(225, 220, 210));
            Disc(Back, -31f, 16f, 7f, Mat(Rgb(170, 140, 100), 0.6f));
            Disc(Back, -31f, 16f, 5f, Mat(Rgb(200, 205, 210), 0.95f));
            Discs(3);
            Lights(Rgb(255, 232, 200), Rgb(255, 215, 160), Rgb(210, 220, 255));
            TableBase(wood, Rgb(45, 30, 20));

        }   // ModernDark()


        private static void GreenPanelled()
        {
            Color green = Rgb(38, 68, 52);
            Shell(green, green, Rgb(60, 95, 75), Tiles(Rgb(215, 210, 198), Rgb(120, 115, 105)), Rgb(230, 228, 220), Rgb(120, 122, 112));
            Mouldings(Rgb(55, 90, 70));
            Shelves(Back, -24f, 12f, Rgb(232, 228, 215), Rgb(255, 240, 210), 2);
            CueRack(Back, -10f, Rgb(232, 228, 215));
            Frames(Back, 16f, 17f, 2, 8f, 8f, Rgb(40, 40, 40));
            Frames(Back, 16f, 7f, 2, 8f, 8f, Rgb(70, 70, 70));
            Windows(Left, 0f, 2, Rgb(220, 232, 240), green);
            Beams(green, 16f);
            Dome(Rgb(20, 20, 20), 3, Rgb(255, 235, 200));
            Lights(Rgb(255, 240, 215), Rgb(255, 225, 180), Rgb(215, 230, 255));
            TableBase(Rgb(96, 58, 36), Rgb(70, 40, 24));

        }   // GreenPanelled()


        private static void ClubStudy()
        {
            Color wood = Rgb(100, 52, 30);
            Shell(Rgb(92, 22, 30), wood, Rgb(140, 85, 45), Lattice(Rgb(195, 185, 160), Rgb(110, 105, 90)), Rgb(130, 105, 60), Rgb(112, 90, 75));
            Panels(Back, -22f, 3, wood);
            Door(Back, -34f, wood);
            Shelves(Back, 26f, 20f, wood, Rgb(120, 25, 35), 1);
            Panels(Left, 0f, 5, wood);
            Sofa(new Vector3(-8f, Floor, 33f), 0f, Rgb(75, 35, 22));
            Sofa(new Vector3(33f, Floor, 8f), 90f, Rgb(120, 18, 40));
            Bankers();
            Lights(Rgb(255, 220, 170), Rgb(255, 195, 130), Rgb(255, 210, 160));
            TableBase(Rgb(72, 34, 20), Rgb(25, 18, 14));

        }   // ClubStudy()


        private static void RedSportsDen()
        {
            Color red = Rgb(170, 30, 38);
            Shell(red, Rgb(48, 30, 24), Rgb(225, 175, 80), Tiles(Rgb(232, 222, 205), Rgb(210, 198, 180)), Rgb(70, 40, 30), Rgb(125, 100, 90));
            Columns(new[] { -22f, 6f }, red);
            Jerseys(Back, -34f);
            Jerseys(Left, 0f);
            Frames(Back, -8f, 15f, 1, 10f, 14f, Rgb(60, 110, 190));
            Frames(Back, 17f, 15f, 1, 13f, 17f, Rgb(215, 150, 60));
            Frames(Right, 0f, 13f, 4, 8f, 6f, Rgb(225, 225, 230));
            Stools(Back, -22f, 2, Rgb(90, 20, 30), Rgb(30, 18, 14));
            Coves(Rgb(255, 190, 90));
            Pendants(3);
            Lights(Rgb(255, 225, 190), Rgb(255, 180, 90), Rgb(255, 120, 110));
            TableBase(Rgb(52, 24, 26), Rgb(30, 16, 16));

        }   // RedSportsDen()


        private static void VintageLounge()
        {
            Color teal = Rgb(34, 66, 68);
            Color wood = Rgb(66, 44, 32);
            Shell(teal, Rgb(30, 45, 45), Rgb(150, 125, 85), Planks(Rgb(96, 86, 72)), Rgb(25, 45, 48), Rgb(80, 100, 100));
            Mirrors(Back, 0f, 6, Rgb(130, 110, 75));
            Mirrors(Right, 0f, 4, Rgb(130, 110, 75));
            Sofa(new Vector3(22f, Floor, 30f), 0f, Rgb(125, 80, 55));
            Chair(new Vector3(-22f, Floor, 28f), -20f, Rgb(125, 80, 55));
            Chair(new Vector3(36f, Floor, -6f), 90f, Rgb(125, 80, 55));
            FloorLamp(new Vector3(-32f, Floor, 30f));
            FloorLamp(new Vector3(34f, Floor, 30f));
            Dome(Rgb(200, 195, 175), 2, Rgb(255, 225, 170));
            Lights(Rgb(255, 226, 180), Rgb(255, 190, 110), Rgb(120, 200, 210));
            TableBase(wood, Rgb(35, 24, 18));

        }   // VintageLounge()


        private static void PersianPalace()
        {
            Color sand = Rgb(165, 140, 92);
            Color blue = Rgb(30, 52, 90);
            Shell(sand, blue, Rgb(200, 160, 70), Lattice(Rgb(150, 138, 110), Rgb(75, 80, 95)), sand, Rgb(130, 115, 90));

            foreach (int wall in new[] { Back, Left, Right })
            {
                for (float u = -26f; u <= 26f; u += 26f)
                {
                    Arch(wall, u, 17f, blue, Rgb(205, 165, 75));
                    Arch(wall, u, 12f, Rgb(190, 170, 120), Rgb(40, 110, 120));
                }
            }

            StarBand(blue, Rgb(220, 185, 90), 22f);
            StarBand(Rgb(40, 110, 120), Rgb(230, 215, 170), 10f);
            Arch(Back, 0f, 6f, Rgb(245, 190, 90), Rgb(60, 35, 20));
            Chair(new Vector3(-30f, Floor, 30f), -30f, Rgb(215, 100, 25));
            Chair(new Vector3(30f, Floor, 30f), 30f, Rgb(215, 100, 25));
            Lanterns();
            Lights(Rgb(255, 228, 180), Rgb(255, 180, 80), Rgb(255, 205, 130));
            TableBase(Rgb(84, 40, 24), Rgb(45, 22, 14));

        }   // PersianPalace()


        private static void HotelLounge()
        {
            Color charcoal = Rgb(52, 52, 56);
            Color wood     = Rgb(88, 58, 40);
            Shell(charcoal, charcoal, Rgb(95, 95, 100), Planks(Rgb(112, 108, 102)), Rgb(70, 70, 74), Rgb(115, 118, 122));
            Windows(Right, 0f, 5, Rgb(170, 200, 175), Rgb(25, 25, 28));
            Windows(Back, 22f, 3, Rgb(170, 200, 175), Rgb(25, 25, 28));
            Bar(Back, -22f, 22f, wood, Rgb(255, 200, 130));
            Sofa(new Vector3(22f, Floor, 28f), 0f, Rgb(122, 70, 42));
            Chair(new Vector3(-30f, Floor, -8f), -90f, Rgb(122, 70, 42));
            Plant(new Vector2(6f, 35f), false);
            Plant(new Vector2(39f, 34f), false);
            CeilingDisc(Rgb(255, 232, 195));
            Lights(Rgb(255, 235, 205), Rgb(255, 210, 150), Rgb(205, 220, 240));
            TableBase(wood, Rgb(50, 32, 22));

        }   // HotelLounge()


        private static void CozyPub()
        {
            Color wood = Rgb(108, 66, 38);
            Color wall = Rgb(190, 172, 140);
            Shell(wall, wood, Rgb(150, 100, 55), Lattice(Rgb(55, 48, 42), Rgb(130, 112, 85)), Rgb(215, 205, 185), Rgb(130, 115, 98));
            Panels(Back, 0f, 6, wood);
            Dartboard(Back, -14f, 17f);
            CueRack(Back, -30f, wood);
            Column(new Vector2(2f, 38f), wood);
            Frames(Back, 20f, 17f, 3, 6f, 8f, Rgb(150, 120, 80));
            Sofa(new Vector3(26f, Floor, 30f), 0f, Rgb(72, 66, 58));
            Frames(Right, 0f, 15f, 4, 7f, 8f, Rgb(120, 90, 55));
            Sconces(Back, new[] { -22f, -6f, 10f, 36f });
            Dome(Rgb(225, 210, 170), 3, Rgb(255, 222, 165));
            Lights(Rgb(255, 222, 170), Rgb(255, 190, 115), Rgb(255, 200, 135));
            TableBase(wood, Rgb(65, 38, 22));

        }   // CozyPub()


        private static void GrandLibrary()
        {
            Color wood = Rgb(128, 64, 34);
            Shell(wood, Rgb(100, 48, 26), Rgb(190, 140, 70), Carpet(Rgb(112, 36, 30), Rgb(70, 30, 42)), Rgb(150, 92, 55), Rgb(125, 100, 85));
            Shelves(Back, 6f, 36f, wood, Rgb(55, 28, 18), 1);
            CueRack(Back, -26f, Rgb(35, 70, 45));
            CueRack(Back, 34f, Rgb(35, 70, 45));
            Panels(Left, 0f, 5, wood);
            Shelves(Right, 0f, 40f, wood, Rgb(55, 28, 18), 2);
            Coffers(wood, Rgb(255, 240, 210));
            Chandeliers(3);
            Lights(Rgb(255, 228, 188), Rgb(255, 205, 140), Rgb(255, 215, 165));
            TableBase(Rgb(58, 30, 20), Rgb(200, 150, 60));

        }   // GrandLibrary()


        private static void CollectorsRoom()
        {
            Color cream = Rgb(215, 195, 150);
            Color wood  = Rgb(92, 50, 26);
            Shell(cream, wood, Rgb(165, 105, 45), Carpet(Rgb(150, 70, 25), Rgb(60, 28, 14)), Rgb(190, 120, 50), Rgb(135, 115, 90));
            CueRack(Back, -30f, wood);
            CueRack(Back, 8f, wood);
            CueRack(Back, 34f, wood);
            Frames(Back, -16f, 16f, 1, 12f, 8f, Rgb(90, 140, 110));
            Frames(Back, 22f, 16f, 2, 5f, 7f, Rgb(70, 45, 30));
            Door(Back, -4f, wood);
            Dartboard(Left, -18f, 16f);
            Shelves(Left, 12f, 16f, wood, Rgb(60, 32, 18), 2);
            Frames(Right, 0f, 15f, 5, 7f, 7f, Rgb(160, 60, 40));
            Chair(new Vector3(-22f, Floor, 32f), 0f, Rgb(130, 80, 35));
            Chair(new Vector3(20f, Floor, 32f), 0f, Rgb(130, 80, 35));
            Bankers();
            Coffers(wood, Rgb(255, 215, 140));
            Lights(Rgb(255, 232, 190), Rgb(255, 200, 120), Rgb(255, 215, 160));
            TableBase(Rgb(82, 42, 20), Rgb(45, 22, 10));

        }   // CollectorsRoom()


        private static void NeonArcade()
        {
            Color navy = Rgb(18, 30, 52);
            Color neon = Rgb(30, 215, 255);
            Shell(navy, Rgb(30, 40, 62), neon, Tiles(Rgb(55, 85, 120), Rgb(90, 190, 230)), Rgb(12, 18, 34), Rgb(80, 105, 140), 0.85f);

            foreach (int wall in new[] { Back, Left, Right })
            {
                Shelves(wall, 0f, 56f, Rgb(40, 52, 76), Rgb(255, 205, 110), 0);

                for (float u = -24f; u <= 24f; u += 16f)
                {
                    Box("Screen Frame", wall, u, 1f, 22f, new Vector3(14f, 6f, 0.4f), Glow(neon));
                    Box("Screen", wall, u, 1.3f, 22f, new Vector3(13.4f, 5.4f, 0.2f), Glow(Color.HSVToRGB((float)random.NextDouble(), 0.75f, 0.8f)));
                }
            }

            NeonCeiling(neon);

            foreach (float x in new[] { -18f, 18f })
            {
                Part("Floor Strip", PrimitiveType.Cube, new Vector3(x, Floor + 0.1f, 0f), new Vector3(0.5f, 0.1f, 70f), Glow(neon));
            }

            Lights(Rgb(200, 235, 255), neon, Rgb(255, 120, 220));
            TableBase(Rgb(190, 196, 205), neon);

        }   // NeonArcade()


        // ---- Room shell -------------------------------------------------------------------


        private static void Shell(Color wall, Color lower, Color trim, Texture2D floorTexture, Color ceiling, Color ambient,
                                  float gloss = 0.3f)
        {
            Material floor = Mat(Color.white, gloss, false, floorTexture);
            floor.SetTextureScale("_BaseMap", new Vector2(6f, 5f));

            Part("Floor", PrimitiveType.Quad, new Vector3(0f, Floor, 0f), new Vector3(2f * HalfX, 2f * HalfZ, 1f), floor)
                .rotation = Quaternion.Euler(90f, 0f, 0f);

            // One-sided, so it is only seen from below.
            Part("Ceiling", PrimitiveType.Quad, new Vector3(0f, Floor + Height, 0f), new Vector3(2f * HalfX, 2f * HalfZ, 1f), Mat(ceiling))
                .rotation = Quaternion.Euler(-90f, 0f, 0f);

            for (int side = 0; side < 4; side++)
            {
                float length = WallLength(side);

                Box("Wall", side, 0f, 0f, Height * 0.5f, new Vector3(length, Height, 1f), Mat(wall), PrimitiveType.Quad);
                Box("Wainscot", side, 0f, 0.15f, 3.5f, new Vector3(length, 7f, 0.3f), Mat(lower, 0.35f));
                Box("Rail", side, 0f, 0.35f, 7.2f, new Vector3(length, 0.4f, 0.5f), Mat(trim, 0.5f));
                Box("Cornice", side, 0f, 0.6f, Height - 0.6f, new Vector3(length, 1.2f, 1.2f), Mat(trim, 0.4f));
            }

            room.gameObject.AddComponent<RoomAmbient>().ambient = ambient;

        }   // Shell()


        private static void TableBase(Color wood, Color foot)
        {
            Material body = Mat(wood, 0.5f);

            foreach (float side in new[] { -1f, 1f })
            {
                Part("Apron", PrimitiveType.Cube, new Vector3(0f, -1.2f, side * 7.2f), new Vector3(28.2f, 1.6f, 1.1f), body);
                Part("Apron", PrimitiveType.Cube, new Vector3(side * 13.55f, -1.2f, 0f), new Vector3(1.1f, 1.6f, 13.3f), body);
            }

            Part("Bed", PrimitiveType.Cube, new Vector3(0f, -1.1f, 0f), new Vector3(26f, 1f, 13.3f), body);

            foreach (float x in new[] { -11.8f, 11.8f })
            {
                foreach (float z in new[] { -5.4f, 5.4f })
                {
                    Part("Leg", PrimitiveType.Cylinder, new Vector3(x, -4.7f, z), new Vector3(1.6f, 3.1f, 1.6f), body);
                    Part("Leg Turning", PrimitiveType.Sphere, new Vector3(x, -3.4f, z), new Vector3(2.4f, 1.8f, 2.4f), body);
                    Part("Leg Foot", PrimitiveType.Cylinder, new Vector3(x, Floor + 0.3f, z), new Vector3(2.2f, 0.3f, 2.2f), Mat(foot, 0.6f));
                }
            }

        }   // TableBase()


        private static void Lights(Color table, Color back, Color front)
        {
            NewLight("Table Light Left",  new Vector3(-7f, 10f, 0f),         table, 1.05f, 24f);
            NewLight("Table Light Right", new Vector3( 7f, 10f, 0f),         table, 1.05f, 24f);
            NewLight("Back Light",        new Vector3( 0f, 11f, HalfZ - 9f), back,  1.7f,  36f);
            NewLight("Front Light",       new Vector3( 0f, 12f, 8f - HalfZ), front, 1.2f,  30f);

        }   // Lights()


        private static void NewLight(string name, Vector3 position, Color colour, float intensity, float range)
        {
            Light light = new GameObject(name).AddComponent<Light>();

            light.transform.SetParent(room);
            light.transform.position = position;
            light.type               = LightType.Point;
            light.color              = colour;
            light.intensity          = intensity;
            light.range              = range;

        }   // NewLight()


        // ---- Wall features ----------------------------------------------------------------


        // contents: 0 = bottles, 1 = books, 2 = ornaments.
        private static void Shelves(int wall, float u, float width, Color frame, Color backing, int contents)
        {
            Box("Shelf Back", wall, u, 0.7f, 14f, new Vector3(width, 17f, 0.3f), (contents == 1) ? Mat(backing) : Glow(backing * 0.65f));

            for (int row = 0; row <= 4; row++)
            {
                Box("Shelf", wall, u, 1.5f, 5.5f + row * 4.25f, new Vector3(width + 0.6f, 0.35f, 2f), Mat(frame, 0.4f));
            }

            Box("Upright", wall, u - width * 0.5f, 1.5f, 14f, new Vector3(0.5f, 17.4f, 2.1f), Mat(frame, 0.4f));
            Box("Upright", wall, u + width * 0.5f, 1.5f, 14f, new Vector3(0.5f, 17.4f, 2.1f), Mat(frame, 0.4f));

            for (int row = 0; row < 4; row++)
            {
                float y    = 5.7f + row * 4.25f;
                float step = (contents == 1) ? 0.85f : (contents == 0) ? 1.7f : 3f;

                for (float x = u - width * 0.5f + 1f; x < u + width * 0.5f - 0.7f; x += step)
                {
                    float    size     = (float)random.NextDouble();
                    Material material = Mat(Color.HSVToRGB((float)random.NextDouble(), 0.65f, 0.35f + 0.3f * size), 0.7f);

                    if (contents == 1)
                    {
                        Box("Book", wall, x, 1.5f, y + 1.1f + size * 0.4f, new Vector3(0.6f, 2.2f + size * 0.8f, 1.3f), material);
                    }
                    else if (contents == 0)
                    {
                        Box("Bottle", wall, x, 1.7f, y + 0.9f + size * 0.3f, new Vector3(0.75f, 0.9f + size * 0.3f, 0.75f), material, PrimitiveType.Cylinder);
                        Box("Neck", wall, x, 1.7f, y + 2.1f + size * 0.6f, new Vector3(0.28f, 0.35f, 0.28f), material, PrimitiveType.Cylinder);
                    }
                    else
                    {
                        Box("Ornament", wall, x, 1.6f, y + 0.8f, Vector3.one * (0.9f + size * 0.8f), material,
                            (size > 0.5f) ? PrimitiveType.Sphere : PrimitiveType.Cube);
                    }
                }
            }

        }   // Shelves()


        private static void Bar(int wall, float u, float width, Color wood, Color neon)
        {
            Shelves(wall, u, width - 4f, wood, neon * 0.6f, 0);
            Box("Bar Counter", wall, u, 8f, 5f, new Vector3(width, 10f, 3f), Mat(wood, 0.4f));
            Box("Bar Top", wall, u, 8f, 10.3f, new Vector3(width + 1.5f, 0.6f, 4.2f), Mat(wood * 0.6f, 0.8f));
            Box("Bar Neon", wall, u, 9.6f, 9.4f, new Vector3(width, 0.25f, 0.2f), Glow(neon));

        }   // Bar()


        private static void Stools(int wall, float u, int count, Color seat, Color legs)
        {
            for (int i = 0; i < count; i++)
            {
                float x = u + (i - (count - 1) * 0.5f) * 7f;

                Box("Stool Seat", wall, x, 13f, 7f, new Vector3(3.2f, 0.45f, 3.2f), Mat(seat, 0.5f), PrimitiveType.Cylinder);
                Box("Stool Stem", wall, x, 13f, 3.4f, new Vector3(0.6f, 3.3f, 0.6f), Mat(legs, 0.6f), PrimitiveType.Cylinder);
                Box("Stool Foot", wall, x, 13f, 0.2f, new Vector3(2.6f, 0.2f, 2.6f), Mat(legs, 0.6f), PrimitiveType.Cylinder);
            }

        }   // Stools()


        private static void CueRack(int wall, float u, Color panel)
        {
            Box("Rack Panel", wall, u, 0.6f, 13f, new Vector3(10f, 17f, 0.3f), Mat(panel, 0.35f));
            Box("Rack Top", wall, u, 1.2f, 18.5f, new Vector3(10.5f, 0.8f, 1f), Mat(panel * 0.7f, 0.5f));
            Box("Rack Base", wall, u, 1.2f, 6.5f, new Vector3(10.5f, 0.8f, 1f), Mat(panel * 0.7f, 0.5f));

            for (float x = -4f; x <= 4f; x += 1.33f)
            {
                Box("Cue", wall, u + x, 1.6f, 13.5f, new Vector3(0.28f, 7f, 0.28f), Mat(Rgb(205, 160, 95), 0.6f), PrimitiveType.Cylinder);
                Box("Cue Butt", wall, u + x, 1.6f, 8.2f, new Vector3(0.4f, 1.8f, 0.4f), Mat(Rgb(35, 20, 15), 0.6f), PrimitiveType.Cylinder);
            }

        }   // CueRack()


        // Abstract framed pictures.
        private static void Frames(int wall, float u, float y, int count, float width, float height, Color tint)
        {
            for (int i = 0; i < count; i++)
            {
                float x = u + (i - (count - 1) * 0.5f) * (width + 2f);

                Box("Frame", wall, x, 0.8f, y, new Vector3(width, height, 0.5f), Mat(Rgb(150, 115, 60), 0.6f));
                Box("Picture", wall, x, 1.1f, y, new Vector3(width - 1f, height - 1f, 0.2f), Mat(tint * 0.75f));
                Disc(wall, x - width * 0.12f, y + height * 0.1f, Mathf.Min(width, height) * 0.4f, Mat(Color.Lerp(tint, Color.white, 0.5f)), 1.3f);
                Box("Picture Band", wall, x, 1.3f, y - height * 0.22f, new Vector3(width - 2f, height * 0.12f, 0.1f), Mat(tint * 0.35f));
            }

        }   // Frames()


        private static void Jerseys(int wall, float u)
        {
            for (int row = 0; row < 3; row++)
            {
                for (int column = -1; column <= 1; column++)
                {
                    float x = u + column * 6.5f;
                    float y = 7.5f + row * 6f;

                    Box("Case", wall, x, 0.8f, y, new Vector3(5.6f, 5.4f, 0.4f), Mat(Rgb(215, 170, 80), 0.6f));
                    Box("Case Back", wall, x, 1.1f, y, new Vector3(5f, 4.8f, 0.2f), Mat(Rgb(20, 18, 18)));
                    Box("Shirt", wall, x, 1.3f, y - 0.4f, new Vector3(2.4f, 3.2f, 0.1f), Mat((row + column) % 2 == 0 ? Rgb(230, 230, 230) : Rgb(235, 180, 40)));
                    Box("Sleeves", wall, x, 1.3f, y + 0.6f, new Vector3(4f, 1.1f, 0.1f), Mat(Rgb(235, 180, 40)));
                }
            }

        }   // Jerseys()


        private static void Panels(int wall, float u, int count, Color wood)
        {
            for (int i = 0; i < count; i++)
            {
                float x = u + (i - (count - 1) * 0.5f) * 9f;

                Box("Panel", wall, x, 0.5f, 14f, new Vector3(8.2f, 13f, 0.4f), Mat(wood, 0.4f));
                Box("Panel Inset", wall, x, 0.8f, 14f, new Vector3(6f, 10.5f, 0.2f), Mat(wood * 0.75f, 0.4f));
            }

        }   // Panels()


        // Raised picture-frame mouldings around the walls.
        private static void Mouldings(Color colour)
        {
            for (int wall = 0; wall < 4; wall++)
            {
                for (float u = -WallLength(wall) * 0.5f + 7f; u < WallLength(wall) * 0.5f; u += 14f)
                {
                    foreach (float side in new[] { -5f, 5f })
                    {
                        Box("Moulding", wall, u + side, 0.5f, 18f, new Vector3(0.35f, 18f, 0.4f), Mat(colour, 0.35f));
                    }

                    foreach (float y in new[] { 9f, 27f })
                    {
                        Box("Moulding", wall, u, 0.5f, y, new Vector3(10.35f, 0.35f, 0.4f), Mat(colour, 0.35f));
                    }
                }
            }

        }   // Mouldings()


        private static void Door(int wall, float u, Color wood)
        {
            Box("Door Frame", wall, u, 0.6f, 11f, new Vector3(10f, 22f, 0.4f), Mat(wood * 0.6f, 0.4f));
            Box("Door", wall, u, 0.9f, 10.5f, new Vector3(8.4f, 21f, 0.4f), Mat(wood, 0.45f));
            Box("Door Panel", wall, u, 1.2f, 15f, new Vector3(5.5f, 8f, 0.1f), Mat(wood * 0.8f, 0.45f));
            Box("Door Panel", wall, u, 1.2f, 5.5f, new Vector3(5.5f, 7f, 0.1f), Mat(wood * 0.8f, 0.45f));
            Box("Knob", wall, u + 3f, 1.5f, 10f, Vector3.one * 0.8f, Mat(Rgb(220, 180, 80), 0.8f), PrimitiveType.Sphere);

        }   // Door()


        private static void Windows(int wall, float u, int count, Color sky, Color frame)
        {
            for (int i = 0; i < count; i++)
            {
                float x = u + (i - (count - 1) * 0.5f) * 11f;

                Box("Window Frame", wall, x, 0.6f, 15f, new Vector3(10f, 22f, 0.3f), Mat(frame, 0.4f));
                Box("Glass", wall, x, 0.9f, 15f, new Vector3(9f, 21f, 0.2f), Glow(sky * 0.8f));
                Box("Garden", wall, x, 1.05f, 8.5f, new Vector3(9f, 8f, 0.1f), Glow(Rgb(52, 88, 50)));
                Box("Mullion", wall, x, 1.2f, 15f, new Vector3(0.35f, 21f, 0.2f), Mat(frame));
                Box("Transom", wall, x, 1.2f, 20f, new Vector3(9f, 0.35f, 0.2f), Mat(frame));
            }

        }   // Windows()


        private static void Mirrors(int wall, float u, int count, Color frame)
        {
            for (int i = 0; i < count; i++)
            {
                float x = u + (i - (count - 1) * 0.5f) * 11f;

                Box("Mirror Frame", wall, x, 0.6f, 17f, new Vector3(10f, 18f, 0.4f), Mat(frame, 0.6f));
                Box("Mirror", wall, x, 0.9f, 17f, new Vector3(9f, 17f, 0.2f), Mat(Rgb(120, 150, 155), 0.95f));
            }

        }   // Mirrors()


        private static void Arch(int wall, float u, float width, Color fill, Color edge)
        {
            float spring = width * 0.75f + 5f;
            float depth  = 0.6f + (20f - width) * 0.05f;    // Smaller arches sit in front of larger ones.

            Box("Arch Edge", wall, u, depth, spring * 0.5f, new Vector3(width + 1.2f, spring, 0.2f), Mat(edge, 0.5f));
            Disc(wall, u, spring, width + 1.2f, Mat(edge, 0.5f), depth - 0.1f);
            Box("Arch", wall, u, depth + 0.15f, spring * 0.5f, new Vector3(width, spring, 0.2f), Mat(fill, 0.4f));
            Disc(wall, u, spring, width, Mat(fill, 0.4f), depth + 0.05f);

        }   // Arch()


        private static void StarBand(Color back, Color star, float y)
        {
            for (int wall = 0; wall < 4; wall++)
            {
                Box("Band", wall, 0f, 1.4f, y + 3f, new Vector3(WallLength(wall), 2.6f, 0.2f), Mat(back, 0.5f));

                for (float u = -WallLength(wall) * 0.5f + 2f; u < WallLength(wall) * 0.5f; u += 4f)
                {
                    Material material = Mat(star, 0.6f);
                    Box("Star", wall, u, 1.6f, y + 3f, new Vector3(1.4f, 1.4f, 0.2f), material);

                    Transform turned = Box("Star", wall, u, 1.65f, y + 3f, new Vector3(1.4f, 1.4f, 0.2f), material);
                    turned.rotation *= Quaternion.Euler(0f, 0f, 45f);
                }
            }

        }   // StarBand()


        private static void Dartboard(int wall, float u, float y)
        {
            Disc(wall, u, y, 10f, Mat(Rgb(25, 22, 20)), 0.8f);

            for (int ring = 0; ring < 6; ring++)
            {
                Color colour = (ring % 2 == 0) ? Rgb(225, 210, 170) : (ring % 4 == 1) ? Rgb(170, 30, 30) : Rgb(30, 110, 60);
                Disc(wall, u, y, 8.4f - ring * 1.45f, Mat(colour), 1f + ring * 0.12f);
            }

        }   // Dartboard()


        private static void Sconces(int wall, float[] positions)
        {
            foreach (float u in positions)
            {
                Box("Sconce", wall, u, 1.2f, 16f, new Vector3(1.6f, 1.2f, 1.6f), Glow(Rgb(255, 210, 140)), PrimitiveType.Cylinder);
                Box("Sconce Arm", wall, u, 0.8f, 14.4f, new Vector3(0.3f, 2f, 0.3f), Mat(Rgb(200, 155, 70), 0.7f));
            }

        }   // Sconces()


        private static void Columns(float[] positions, Color colour)
        {
            foreach (float u in positions)
            {
                Box("Column", Back, u, 2.5f, Height * 0.5f, new Vector3(4f, Height, 4f), Mat(colour));
                Box("Column Base", Back, u, 2.5f, 3.5f, new Vector3(4.6f, 7f, 4.6f), Mat(Rgb(48, 30, 24), 0.4f));
            }

        }   // Columns()


        // ---- Furniture --------------------------------------------------------------------


        private static void Column(Vector2 at, Color wood)
        {
            Part("Post", PrimitiveType.Cube, new Vector3(at.x, Floor + Height * 0.5f, at.y), new Vector3(3f, Height, 3f), Mat(wood, 0.4f));

        }   // Column()


        // Furniture faces -Z at yaw 0.
        private static void Sofa(Vector3 position, float yaw, Color leather) => Seat("Sofa", position, yaw, leather, 16f);

        private static void Chair(Vector3 position, float yaw, Color leather) => Seat("Chair", position, yaw, leather, 6.5f);


        private static void Seat(string name, Vector3 position, float yaw, Color leather, float width)
        {
            var seat = new GameObject(name).transform;
            seat.SetParent(room);
            parent = seat;

            Material material = Mat(leather, 0.55f);

            Part("Base", PrimitiveType.Cube, new Vector3(0f, 2.6f, 0f), new Vector3(width, 2.6f, 6f), material);
            Part("Back", PrimitiveType.Cube, new Vector3(0f, 6f, 2.6f), new Vector3(width, 6f, 1.8f), material);
            Part("Back Roll", PrimitiveType.Cylinder, new Vector3(0f, 9f, 2.6f), new Vector3(2f, width * 0.5f, 2f), material)
                .rotation = Quaternion.Euler(0f, 0f, 90f);

            foreach (float side in new[] { -1f, 1f })
            {
                Part("Arm", PrimitiveType.Cylinder, new Vector3(side * width * 0.5f, 4.6f, 0f), new Vector3(1.8f, 3f, 1.8f), material)
                    .rotation = Quaternion.Euler(90f, 0f, 0f);

                Part("Foot", PrimitiveType.Cube, new Vector3(side * (width * 0.5f - 0.6f), 0.65f, -2.2f), new Vector3(0.7f, 1.3f, 0.7f), Mat(Rgb(35, 20, 14)));
                Part("Foot", PrimitiveType.Cube, new Vector3(side * (width * 0.5f - 0.6f), 0.65f,  2.2f), new Vector3(0.7f, 1.3f, 0.7f), Mat(Rgb(35, 20, 14)));
            }

            seat.position = position;
            seat.rotation = Quaternion.Euler(0f, yaw, 0f);
            parent        = room;

        }   // Seat()


        private static void Plant(Vector2 at, bool cactus)
        {
            Material green = Mat(Rgb(52, 105, 58), 0.3f);

            Part("Pot", PrimitiveType.Cylinder, new Vector3(at.x, Floor + 2f, at.y), new Vector3(4f, 2f, 4f), Mat(Rgb(40, 38, 36), 0.5f));

            if (cactus)
            {
                for (int i = -1; i <= 1; i++)
                {
                    float h = 7f - Mathf.Abs(i) * 2.5f;
                    Part("Cactus", PrimitiveType.Capsule, new Vector3(at.x + i * 1.5f, Floor + 3f + h, at.y), new Vector3(1.3f, h, 1.3f), green);
                }

                return;
            }

            for (int i = 0; i < 16; i++)
            {
                var offset = new Vector3((float)random.NextDouble() * 5f - 2.5f, 5f + (float)random.NextDouble() * 6f, (float)random.NextDouble() * 4f - 2f);
                Part("Leaves", PrimitiveType.Sphere, new Vector3(at.x, Floor, at.y) + offset, new Vector3(2.6f, 1.8f, 2.6f), green);
            }

        }   // Plant()


        private static void FloorLamp(Vector3 position)
        {
            Material brass = Mat(Rgb(175, 135, 70), 0.7f);

            Part("Lamp Foot", PrimitiveType.Cylinder, position + Vector3.up * 0.3f, new Vector3(3f, 0.3f, 3f), brass);
            Part("Lamp Stem", PrimitiveType.Cylinder, position + Vector3.up * 8f, new Vector3(0.6f, 8f, 0.6f), brass);
            Part("Lamp Shade", PrimitiveType.Cylinder, position + Vector3.up * 17f, new Vector3(5f, 2f, 5f), Glow(Rgb(225, 190, 135)));

        }   // FloorLamp()


        // ---- Overhead: hanging lamps and ceiling details ----------------------------------


        private static Transform Hang(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            Transform part = Part(name, type, position, scale, material);
            part.SetParent(overhead);

            // No shadows, or beams and lamps stripe the floor.
            part.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            return part;

        }   // Hang()


        private static void Rod(float x, float z, float bottom) =>
            Hang("Rod", PrimitiveType.Cylinder, new Vector3(x, (bottom + 24f) * 0.5f, z),
                 new Vector3(0.15f, (24f - bottom) * 0.5f, 0.15f), Mat(Rgb(60, 50, 40), 0.6f));


        private static void Dome(Color shade, int count, Color glow)
        {
            for (int i = 0; i < count; i++)
            {
                float x = (i - (count - 1) * 0.5f) * 8f;

                Rod(x, 0f, 11f);
                Hang("Shade", PrimitiveType.Sphere, new Vector3(x, 10.5f, 0f), new Vector3(4f, 2.2f, 4f), Mat(shade, 0.6f));
                Hang("Bulb", PrimitiveType.Cylinder, new Vector3(x, 9.8f, 0f), new Vector3(3.6f, 0.15f, 3.6f), Glow(glow));
            }

        }   // Dome()


        private static void Discs(int count)
        {
            for (int i = 0; i < count; i++)
            {
                float x = (i - (count - 1) * 0.5f) * 9f;

                Rod(x, 0f, 10.5f);
                Hang("Disc", PrimitiveType.Sphere, new Vector3(x, 10.5f, 0f), new Vector3(8.4f, 0.8f, 8.4f), Mat(Rgb(175, 145, 100), 0.75f));
                Hang("Glow", PrimitiveType.Sphere, new Vector3(x, 10f, 0f), new Vector3(2.4f, 1f, 2.4f), Glow(Rgb(255, 232, 190)));
            }

        }   // Discs()


        private static void Pendants(int count)
        {
            for (int i = 0; i < count; i++)
            {
                float x = (i - (count - 1) * 0.5f) * 8f;

                Rod(x, 0f, 12f);
                Hang("Pendant", PrimitiveType.Cylinder, new Vector3(x, 10.5f, 0f), new Vector3(1.4f, 1.6f, 1.4f), Glow(Rgb(255, 228, 195)));
                Hang("Cap", PrimitiveType.Cylinder, new Vector3(x, 12.2f, 0f), new Vector3(1.7f, 0.25f, 1.7f), Mat(Rgb(190, 190, 195), 0.8f));
            }

        }   // Pendants()


        // The green-shaded billiard lamp on a brass bar.
        private static void Bankers()
        {
            Material brass = Mat(Rgb(205, 160, 70), 0.8f);

            Rod(-3f, 0f, 12f);
            Rod(3f, 0f, 12f);
            Hang("Lamp Bar", PrimitiveType.Cube, new Vector3(0f, 12f, 0f), new Vector3(20f, 0.3f, 0.3f), brass);

            for (float x = -9f; x <= 9f; x += 6f)
            {
                Hang("Shade", PrimitiveType.Sphere, new Vector3(x, 11f, 0f), new Vector3(4.2f, 2f, 3.2f), Mat(Rgb(20, 125, 70), 0.85f));
                Hang("Bulb", PrimitiveType.Cube, new Vector3(x, 10.3f, 0f), new Vector3(3.4f, 0.2f, 2.4f), Glow(Rgb(255, 232, 170)));
            }

        }   // Bankers()


        private static void Chandeliers(int count)
        {
            Material crystal = Glow(Rgb(255, 240, 205));
            Material brass   = Mat(Rgb(215, 170, 80), 0.8f);

            for (int i = 0; i < count; i++)
            {
                float x = (i - (count - 1) * 0.5f) * 10f;

                Rod(x, 0f, 13f);
                Hang("Crown", PrimitiveType.Cylinder, new Vector3(x, 12.5f, 0f), new Vector3(4.4f, 0.2f, 4.4f), brass);

                for (int k = 0; k < 20; k++)
                {
                    float angle  = k * Mathf.PI * 2f / ((k < 14) ? 14f : 6f);
                    float radius = (k < 14) ? 2.2f : 1f;

                    Hang("Crystal", PrimitiveType.Sphere, new Vector3(x + Mathf.Cos(angle) * radius, (k < 14) ? 11.7f : 10.7f, Mathf.Sin(angle) * radius),
                         new Vector3(0.55f, 0.95f, 0.55f), crystal);
                }
            }

        }   // Chandeliers()


        private static void Lanterns()
        {
            foreach (float x in new[] { -16f, 0f, 16f })
            {
                float z = (x == 0f) ? 14f : 4f;

                Rod(x, z, 13f);
                Hang("Lantern", PrimitiveType.Sphere, new Vector3(x, 11.5f, z), new Vector3(3f, 3.6f, 3f), Glow(Rgb(255, 196, 100)));
                Hang("Lantern Band", PrimitiveType.Cylinder, new Vector3(x, 11.5f, z), new Vector3(3.2f, 0.15f, 3.2f), Mat(Rgb(180, 130, 50), 0.8f));
                Hang("Lantern Cap", PrimitiveType.Cylinder, new Vector3(x, 13.3f, z), new Vector3(1.6f, 0.3f, 1.6f), Mat(Rgb(180, 130, 50), 0.8f));
            }

        }   // Lanterns()


        private static void CeilingDisc(Color glow)
        {
            Rod(0f, 0f, 14f);
            Hang("Ring", PrimitiveType.Cylinder, new Vector3(0f, 13.5f, 0f), new Vector3(14f, 0.8f, 14f), Mat(Rgb(175, 140, 80), 0.75f));
            Hang("Diffuser", PrimitiveType.Cylinder, new Vector3(0f, 12.6f, 0f), new Vector3(12.8f, 0.15f, 12.8f), Glow(glow));

        }   // CeilingDisc()


        private static void Beams(Color colour, float spacing)
        {
            Material material = Mat(colour, 0.3f);

            for (float x = -HalfX + spacing * 0.5f; x < HalfX; x += spacing)
            {
                Hang("Beam", PrimitiveType.Cube, new Vector3(x, 23.2f, 0f), new Vector3(1.6f, 1.6f, 2f * HalfZ), material);
            }

            for (float z = -HalfZ + spacing; z < HalfZ; z += spacing * 1.5f)
            {
                Hang("Beam", PrimitiveType.Cube, new Vector3(0f, 23.3f, z), new Vector3(2f * HalfX, 1.4f, 1.6f), material);
            }

        }   // Beams()


        private static void Coffers(Color wood, Color glow)
        {
            Beams(wood, 18f);

            foreach (float x in new[] { -18f, 18f })
            {
                Hang("Skylight", PrimitiveType.Cube, new Vector3(x, 23.8f, 8f), new Vector3(9f, 0.2f, 9f), Glow(glow));
            }

        }   // Coffers()


        private static void Coves(Color glow)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Hang("Cove", PrimitiveType.Cube, new Vector3(0f, 22.6f, side * (HalfZ - 5f)), new Vector3(2f * HalfX - 9f, 0.4f, 0.8f), Glow(glow));
                Hang("Cove", PrimitiveType.Cube, new Vector3(side * (HalfX - 5f), 22.6f, 0f), new Vector3(0.8f, 0.4f, 2f * HalfZ - 9f), Glow(glow));
            }

        }   // Coves()


        private static void NeonCeiling(Color neon)
        {
            Material material = Glow(neon);

            foreach (float inset in new[] { 6f, 15f })
            {
                float x = HalfX - inset;
                float z = HalfZ - inset;

                foreach (float side in new[] { -1f, 1f })
                {
                    Hang("Neon", PrimitiveType.Cube, new Vector3(0f, 23f, side * z), new Vector3(2f * x, 0.4f, 0.6f), material);
                    Hang("Neon", PrimitiveType.Cube, new Vector3(side * x, 23f, 0f), new Vector3(0.6f, 0.4f, 2f * z), material);
                }
            }

        }   // NeonCeiling()


        // ---- Building blocks --------------------------------------------------------------


        private static float WallLength(int wall) => (wall < 2) ? 2f * HalfX : 2f * HalfZ;


        // A part placed against a wall: u along it, depth out from it, y above the floor.
        private static Transform Box(string name, int wall, float u, float depth, float y, Vector3 size, Material material,
                                     PrimitiveType type = PrimitiveType.Cube)
        {
            float      yaw      = (wall == Back) ? 0f : (wall == Front) ? 180f : (wall == Left) ? -90f : 90f;
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            Vector3    centre   = (wall == Back)  ? new Vector3(0f, 0f,  HalfZ)
                                : (wall == Front) ? new Vector3(0f, 0f, -HalfZ)
                                : new Vector3((wall == Left) ? -HalfX : HalfX, 0f, 0f);

            Vector3 position = centre + rotation * new Vector3(u, 0f, -depth) + Vector3.up * (Floor + y);
            Transform part   = Part(name, type, position, size, material);
            part.rotation    = rotation;

            return part;

        }   // Box()


        // A flat circle facing into the room.
        private static void Disc(int wall, float u, float y, float diameter, Material material, float depth = 1f)
        {
            Transform disc = Box("Disc", wall, u, depth, y, new Vector3(diameter, 0.05f, diameter), material, PrimitiveType.Cylinder);
            disc.rotation *= Quaternion.Euler(90f, 0f, 0f);

        }   // Disc()


        private static Transform Part(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name       = name;

            Object.DestroyImmediate(go.GetComponent<Collider>());

            go.transform.SetParent(parent);
            go.transform.localPosition = position;
            go.transform.localScale    = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;

            return go.transform;

        }   // Part()


        private static Color Rgb(byte r, byte g, byte b) => new Color32(r, g, b, 255);


        private static Material Glow(Color colour) => Mat(colour, 0f, true);


        // Materials are shared within a room and saved as assets so the prefab can reference them.
        private static Material Mat(Color colour, float smoothness = 0.15f, bool unlit = false, Texture2D texture = null)
        {
            colour.a = 1f;

            string key = $"{(unlit ? "Glow" : "Lit")}_{ColorUtility.ToHtmlStringRGB(colour)}_{Mathf.RoundToInt(smoothness * 100f)}"
                       + ((texture != null) ? "_" + texture.name : "");

            if (cache.TryGetValue(key, out Material material))
            {
                return material;
            }

            string path = $"{materials}/{key}.mat";
            material    = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                Shader shader = Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
                material      = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.SetColor("_BaseColor", colour);

            if (!unlit)
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            if (texture != null)
            {
                material.SetTexture("_BaseMap", texture);
            }

            cache.Add(key, material);

            return material;

        }   // Mat()


        // ---- Floor textures ---------------------------------------------------------------


        private static Texture2D Planks(Color wood) => Pattern("Planks", (x, y) =>
        {
            int row = y / 32;
            bool gap = (y % 32 == 0) || ((x + row * 90) % 128 == 0);

            return wood * (gap ? 0.45f : 0.82f + 0.07f * ((row * 5 + (x + row * 90) / 128) % 6));
        });


        private static Texture2D Tiles(Color tile, Color grout) => Pattern("Tiles", (x, y) =>
            (x % 64 < 2 || y % 64 < 2) ? grout : ((x / 64 + y / 64) % 2 == 0) ? tile : tile * 0.92f);


        private static Texture2D Lattice(Color field, Color line) => Pattern("Lattice", (x, y) =>
            ((x + y) % 32 < 3 || (x - y + 256) % 32 < 3) ? line : field);


        private static Texture2D Carpet(Color field, Color motif) => Pattern("Carpet", (x, y) =>
        {
            int dx = Mathf.Abs(x % 64 - 32);
            int dy = Mathf.Abs(y % 64 - 32);

            return (dx + dy < 14 || dx + dy > 46) ? motif : (dx + dy < 18) ? Color.Lerp(field, Color.white, 0.25f) : field;
        });


        private static Texture2D Pattern(string name, Func<int, int, Color> pixel)
        {
            string    path    = $"{materials}/{name}.asset";
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);

            if (texture != null)
            {
                return texture;
            }

            texture = new Texture2D(256, 256);

            for (int y = 0; y < 256; y++)
            {
                for (int x = 0; x < 256; x++)
                {
                    Color colour = pixel(x, y);
                    colour.a     = 1f;
                    texture.SetPixel(x, y, colour);
                }
            }

            texture.Apply();
            AssetDatabase.CreateAsset(texture, path);

            return texture;

        }   // Pattern()


        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string up = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');

            EnsureFolder(up);
            AssetDatabase.CreateFolder(up, System.IO.Path.GetFileName(path));

        }   // EnsureFolder()


    }   // class PoolHallPrefabs

}   // namespace Assets.Scenes.Billiards.Editor
