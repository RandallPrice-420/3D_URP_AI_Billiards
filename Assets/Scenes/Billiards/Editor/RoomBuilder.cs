using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;


namespace Assets.Scenes.Billiards.Editor
{
    // Builds a private-lounge room and table base around the playing surface.
    // Run from Tools > Billiards > Build Room. Delete the "Room" object to rebuild.
    public static class RoomBuilder
    {
        private const string ScenePath = "Assets/Scenes/Billiards/Billiards.unity";
        private const string Folder    = "Assets/Scenes/Billiards/Room";
        private const float  FloorY    = -8f;     // Table height (10 units = 1 m).
        private const float  HalfX     = 45f;
        private const float  HalfZ     = 40f;
        private const float  Height    = 30f;

        private static System.Random random;
        private static Transform     room;
        private static Material      brass;
        private static Material      dark;
        private static Material      floor;
        private static Material[]    glass;
        private static Material      glow;
        private static Material      leather;
        private static Material      neon;
        private static Material      rug;
        private static Material      wall;
        private static Material      wood;



        [MenuItem("Tools/Billiards/Build Room")]
        public static void Build()
        {
            Scene scene = EditorSceneManager.GetActiveScene();

            if (EditorApplication.isPlaying || scene.path != ScenePath || GameObject.Find("Room") != null)
            {
                Debug.LogWarning($"Room not built: stop Play mode, open {ScenePath} and remove any existing Room.");

                return;
            }

            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder("Assets/Scenes/Billiards", "Room");
            }

            random = new System.Random(7);
            room   = new GameObject("Room").transform;

            CreateMaterials();
            BuildShell();
            BuildPictures();
            BuildBar();
            BuildCueRack();
            BuildTableBase();
            BuildLighting();

            AssetDatabase     .SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            Debug.Log("Billiards room built.");

        }   // Build()


        private static Material NewMaterial(string name, Color colour, float smoothness, Shader shader = null)
        {
            string   path     = $"{Folder}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

            if (material == null)
            {
                material = new Material(shader != null ? shader : GraphicsSettings.currentRenderPipeline.defaultMaterial.shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.SetColor("_BaseColor", colour);

            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            return material;

        }   // NewMaterial()


        private static Texture2D NewTexture(string name, int size, System.Func<int, int, Color> pixel)
        {
            string    path    = $"{Folder}/{name}.asset";
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);

            if (texture != null)
            {
                return texture;
            }

            texture = new Texture2D(size, size);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color colour = pixel(x, y);
                    colour.a     = 1f;
                    texture.SetPixel(x, y, colour);
                }
            }

            texture.Apply();
            AssetDatabase.CreateAsset(texture, path);

            return texture;

        }   // NewTexture()


        private static void CreateMaterials()
        {
            float[] shade = new float[16];

            for (int i = 0; i < shade.Length; i++)
            {
                shade[i] = 0.75f + 0.35f * (float)random.NextDouble();
            }

            Texture2D planks = NewTexture("Planks", 256, (x, y) =>
            {
                int  row = y / 32;
                bool gap = (y % 32 == 0) || ((x + row * 90) % 128 == 0);

                return new Color(0.27f, 0.15f, 0.08f) * (gap ? 0.45f : shade[(row * 5 + (x + row * 90) / 128) % 16]);
            });

            Texture2D carpet = NewTexture("Carpet", 128, (x, y) =>
            {
                int edge = Mathf.Min(x, 127 - x, y, 127 - y);

                return (edge > 6 && edge < 10) ? new Color(0.65f, 0.5f, 0.22f) : new Color(0.28f, 0.04f, 0.06f);
            });

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");

            brass   = NewMaterial("Brass",   new Color(0.75f, 0.56f, 0.220f), 0.70f);
            dark    = NewMaterial("Dark",    new Color(0.05f, 0.04f, 0.040f), 0.30f);
            floor   = NewMaterial("Floor",       Color.white, 0.35f);
            glow    = NewMaterial("Glow",    new Color(1.00f, 0.78f, 0.450f), 0.00f, unlit);
            leather = NewMaterial("Leather", new Color(0.35f, 0.05f, 0.050f), 0.40f);
            neon    = NewMaterial("Neon",    new Color(0.10f, 0.75f, 1.000f), 0.00f, unlit);
            rug     = NewMaterial("Rug",         Color.white, 0.00f);
            wall    = NewMaterial("Wall",    new Color(0.13f, 0.17f, 0.240f), 0.05f);
            wood    = NewMaterial("Wood",    new Color(0.20f, 0.09f, 0.045f), 0.45f);

            glass = new[]
            {
                NewMaterial("Bottle Green", new Color(0.05f, 0.35f, 0.15f), 0.9f),
                NewMaterial("Bottle Amber", new Color(0.60f, 0.30f, 0.05f), 0.9f),
                NewMaterial("Bottle Blue",  new Color(0.05f, 0.20f, 0.50f), 0.9f)
            };

            floor.SetTexture     ("_BaseMap", planks);
            floor.SetTextureScale("_BaseMap", new Vector2(6f, 5f));
            rug.  SetTexture     ("_BaseMap", carpet);

        }   // CreateMaterials()


        private static Transform Add(PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name       = name;
            go.isStatic   = true;

            Object.DestroyImmediate(go.GetComponent<Collider>());

            go.transform.SetParent(room);
            go.transform.position   = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;

            return go.transform;

        }   // Add()


        private static Transform Box(string name, Vector3 position, Vector3 scale, Material material) =>
                                 Add(PrimitiveType.Cube, name, position, scale, material);


        private static Transform Cylinder(string name, Vector3 position, Vector3 scale, Material material) =>
                                 Add(PrimitiveType.Cylinder, name, position, scale, material);


        private static void BuildShell()
        {
            // Floor and walls are one-sided quads, so a camera outside them still sees in.
            Add(PrimitiveType.Quad, "Floor", new Vector3(0f, FloorY, 0f), new Vector3(2f * HalfX, 2f * HalfZ, 1f), floor)
                             .rotation = Quaternion.Euler(90f, 0f, 0f);

            Add(PrimitiveType.Quad, "Rug", new Vector3(0f, FloorY + 0.02f, 0f), new Vector3(38f, 26f, 1f), rug)
                             .rotation = Quaternion.Euler(90f, 0f, 0f);

            Vector3[] centres = { new(0f, 0f, HalfZ), new(0f, 0f, -HalfZ), new(-HalfX, 0f, 0f), new(HalfX, 0f, 0f) };
            float[]   yaws    = { 0f, 180f, -90f, 90f };

            for (int i = 0; i < 4; i++)
            {
                float      length   = (i < 2) ? 2f * HalfX : 2f * HalfZ;
                Quaternion rotation = Quaternion.Euler(0f, yaws[i], 0f);
                Vector3    inward   = rotation * Vector3.back;
                Vector3    along    = rotation * Vector3.right;

                Vector3 At(float u, float depth, float y) =>
                           centres[i] + along * u + inward * depth + Vector3.up * (FloorY + y);

                Add(PrimitiveType.Quad, "Wall", At(0f, 0f, Height * 0.5f), new Vector3(length, Height, 1f), wall)
                                 .rotation = rotation;

                Box("Wainscot",  At(0f, 0.15f, 4f),   new Vector3(length, 8.0f, 0.3f), wood ).rotation = rotation;
                Box("Dado Rail", At(0f, 0.35f, 8.2f), new Vector3(length, 0.4f, 0.5f), brass).rotation = rotation;

                for (float u = -length * 0.5f + 7.5f; u < length * 0.5f; u += 15f)
                {
                    Box("Panel",      At(u, 0.35f, 4f),    new Vector3(10.0f, 5.5f, 0.1f), dark ).rotation = rotation;
                    Box("Sconce",     At(u, 0.5f,  16f),   new Vector3( 0.9f, 2.4f, 0.6f), glow ).rotation = rotation;
                    Box("Sconce Cap", At(u, 0.6f,  17.4f), new Vector3( 1.6f, 0.3f, 0.9f), brass).rotation = rotation;
                }
            }

        }   // BuildShell()


        private static void BuildPictures()
        {
            foreach (float side in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -15f, 15f })
                {
                    Box("Frame",   new Vector3(side * (HalfX - 0.3f),  6f, z), new Vector3(0.4f, 8.0f, 10.0f), brass);
                    Box("Picture", new Vector3(side * (HalfX - 0.55f), 6f, z), new Vector3(0.2f, 7.0f,  9.0f), dark);

                    for (int k = 0; k < 3; k++)
                    {
                        Add(PrimitiveType.Sphere, "Picture Ball",
                            new Vector3(side * (HalfX - 0.7f), (k == 1) ? 7f : 5f, z - 2f + 2f * k),
                            new Vector3(0.3f, 1.8f, 1.8f), glass[k]);
                    }
                }
            }

        }   // BuildPictures()


        private static void BuildBar()
        {
            const float z = HalfZ - 9f;

            Box("Bar",      new Vector3(0f, FloorY + 5f,    z),        new Vector3(36.0f, 10.00f, 3.0f), wood);
            Box("Bar Top",  new Vector3(0f, FloorY + 10.3f, z),        new Vector3(37.5f,  0.60f, 4.2f), dark);
            Box("Bar Neon", new Vector3(0f, FloorY + 9.4f,  z - 1.6f), new Vector3(36.0f,  0.25f, 0.2f), neon);

            for (int shelf = 0; shelf < 3; shelf++)
            {
                float y = FloorY + 11f + shelf * 4f;
                Box("Shelf", new Vector3(0f, y, HalfZ - 1.2f), new Vector3(30f, 0.3f, 2f), wood);

                for (float x = -13.5f; x <= 13.5f; x += 1.8f)
                {
                    float    h        = 0.8f + 0.5f * (float)random.NextDouble();
                    Material material = glass[random.Next(glass.Length)];

                    Cylinder("Bottle", new Vector3(x, y + 0.15f + h,                HalfZ - 1.4f), new Vector3(0.8f, h,     0.8f), material);
                    Cylinder("Neck",   new Vector3(x, y + 0.15f + 2.0f * h + 0.35f, HalfZ - 1.4f), new Vector3(0.3f, 0.35f, 0.3f), material);
                }
            }

            for (float x = -13.5f; x <= 13.5f; x += 9f)
            {
                Cylinder("Stool Seat", new Vector3(x, FloorY + 7.0f, HalfZ - 14.0f), new Vector3(3.0f, 0.4f, 3.0f), leather);
                Cylinder("Stool Stem", new Vector3(x, FloorY + 3.4f, HalfZ - 14.0f), new Vector3(0.5f, 3.3f, 0.5f), brass);
                Cylinder("Stool Foot", new Vector3(x, FloorY + 0.2f, HalfZ - 14.0f), new Vector3(2.4f, 0.2f, 2.4f), brass);
            }

        }   // BuildBar()


        private static void BuildCueRack()
        {
            foreach (float y in new[] { 9f, 19f })
            {
                Box("Cue Rack", new Vector3(0f, FloorY + y, -HalfZ + 0.8f), new Vector3(12f, 1f, 1f), wood);
            }

            for (float x = -5f; x <= 5f; x += 1.66f)
            {
                Cylinder("Cue", new Vector3(x, FloorY + 15f, -HalfZ + 1.5f), new Vector3(0.28f, 7f, 0.28f), brass);
            }

        }   // BuildCueRack()


        // Everything stays below the felt and rails that the game creates on Play.
        private static void BuildTableBase()
        {
            foreach (float z in new[] { -7.2f, 7.2f })
            {
                Box("Apron", new Vector3(0f, -1.2f, z), new Vector3(28.2f, 1.6f, 1.1f), wood);
            }

            foreach (float x in new[] { -13.55f, 13.55f })
            {
                Box("Apron", new Vector3(x, -1.2f, 0f), new Vector3(1.1f, 1.6f, 13.3f), wood);
            }

            Box("Table Bed", new Vector3(0f, -1.1f, 0f), new Vector3(26f, 1f, 13.3f), dark);

            foreach (float x in new[] { -11.8f, 0f, 11.8f })
            {
                foreach (float z in new[] { -5.6f, 5.6f })
                {
                    Cylinder("Leg",      new Vector3(x, -4.8f,         z), new Vector3(1.5f, 3.2f, 1.5f), wood);
                    Cylinder("Leg Foot", new Vector3(x, FloorY + 0.3f, z), new Vector3(2.0f, 0.3f, 2.0f), brass);
                }
            }

        }   // BuildTableBase()


        private static void NewLamp(string name, Vector3 position, Color colour, float intensity, float range)
        {
            Light light = new GameObject(name).AddComponent<Light>();

            light.transform.SetParent(room);
            light.transform.position = position;
            light.color              = colour;
            light.intensity          = intensity;
            light.range              = range;
            light.type               = LightType.Point;

        }   // NewLamp()


        private static void BuildLighting()
        {
            Color warm  = new(1.0f, 0.87f, 0.66f);
            Color amber = new(1.0f, 0.7f,  0.4f);

            NewLamp("Table Light Left",  new Vector3(-7.0f, 10.0f,          0.0f), warm,  1.1f, 24.0f);
            NewLamp("Table Light Right", new Vector3( 7.0f, 10.0f,          0.0f), warm,  1.1f, 24.0f);
            NewLamp("Bar Light",         new Vector3( 0.0f, 12.0f,  HalfZ - 9.0f), amber, 1.6f, 30.0f);
            NewLamp("Cue Rack Light",    new Vector3( 0.0f, 12.0f, -HalfZ + 7.0f), amber, 1.2f, 25.0f);

            foreach (Light light in Object.FindObjectsOfType<Light>())
            {
                if (light.type == LightType.Directional)
                {
                    light.color     = new Color(0.85f, 0.88f, 1.0f);
                    light.intensity = 0.55f;
                }
            }

            RenderSettings.ambientMode  = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.36f, 0.33f, 0.32f);

        }   // BuildLighting()


    }   // class RoomBuilder

}   // namespace Assets.Scenes.Billiards.Editor
