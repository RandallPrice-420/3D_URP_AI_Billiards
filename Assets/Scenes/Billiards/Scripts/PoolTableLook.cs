using Assets.Scenes.Billiards.Editor;
using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Scenes.Billiards.Scripts
{
    // One top-view table image, with the positions of its frame edge and cushion line as UVs.
    [Serializable]
    public sealed class TableSkin
    {
        public Texture2D image;
        public Vector4 u;    // Left edge, left cushion, right cushion, right edge.
        public Vector4 v;    // Bottom edge, bottom cushion, top cushion, top edge.
    }

    // Applies the chosen felt colour, and wraps the chosen table image around the rails.
    [RequireComponent(typeof(PoolGame))]
    public sealed class PoolTableLook : MonoBehaviour
    {
        public GameObject[]  rooms      = new GameObject[0];
        public Material[]    feltColors = new Material[0];
        public TableSkin[]   skins      = new TableSkin[0];



        private Color        defaultAmbient;
        private GameObject   defaultRoom;
        private GameObject   shownRoom;
        private int          roomChoice;

        private const float  SkinHeight = 0.405f;    // Just above the rails, below the pocket tops.
        private const float  RailWidth  = 1.4f;

        private Material     defaultFelt;
        private Renderer     felt;
        private Mesh         mesh;
        private Material     skinMaterial;
        private MeshRenderer skinRenderer;



        // 0 keeps the original look, otherwise the values are 1-based list positions.
        public void Apply()
        {
            ApplyRoom();

            int colour = Mathf.Clamp(Mathf.RoundToInt(GameSettings.Get(Setting.FeltColor)),  0, feltColors.Length);
            int style  = Mathf.Clamp(Mathf.RoundToInt(GameSettings.Get(Setting.TableStyle)), 0, skins.Length);

            felt.sharedMaterial  = (colour == 0) ? defaultFelt : feltColors[colour - 1];
            skinRenderer.enabled = style > 0;

            if (style > 0)
            {
                TableSkin skin = skins[style - 1];

                skinMaterial.SetTexture("_BaseMap", skin.image);
                BuildRing(skin);
            }

        }   // Apply()



        // Swaps the scene's own room for a pool hall prefab, only when the choice changes.
        private void ApplyRoom()
        {
            int choice = Mathf.Clamp(Mathf.RoundToInt(GameSettings.Get(Setting.RoomStyle)), 0, rooms.Length);

            if (choice == roomChoice)
            {
                return;
            }

            roomChoice = choice;

            if (shownRoom != null)
            {
                Destroy(shownRoom);
                shownRoom = null;
            }

            if (defaultRoom != null)
            {
                defaultRoom.SetActive(choice == 0);
            }

            if (choice == 0)
            {
                RenderSettings.ambientLight = defaultAmbient;
            }
            else
            {
                shownRoom = Instantiate(rooms[choice - 1]);
            }

        }   // ApplyRoom()


        // A 3 x 3 grid with the middle cell left open for the playing surface.
        private void BuildRing(TableSkin skin)
        {
            const float l = PoolPhysics.HalfLength;
            const float w = PoolPhysics.HalfWidth;

            // Create 16 vertices for a 4x4 grid representing the table top with rails
            Vector3[] vertices  = new Vector3[16];
            Vector2[] uvs       = new Vector2[16];
            Vector3[] normals   = new Vector3[16];
            int[]     triangles = new int[36];  // 12 triangles * 3 indices each

            float[] xs = { -l - RailWidth, -l, l, l + RailWidth };
            float[] zs = { -w - RailWidth, -w, w, w + RailWidth };

            // Generate 16 vertices in a 4x4 grid
            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    int i       = row * 4 + column;
                    vertices[i] = new Vector3(xs[column], SkinHeight, zs[row]);

                    // UV coordinates from the table skin - map the texture across the ring
                    uvs[i]      = new Vector2(skin.u[column], skin.v[row]);
                    normals[i]  = Vector3.up;
                }
            }

            triangles = new int[8 * 6];
            int t     = 0;

            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    int i = row * 4 + column;

                    if (row == 3 || column == 3 || (row == 1 && column == 1))
                    {
                        continue;
                    }

                    triangles[t++] = i;
                    triangles[t++] = i + 4;
                    triangles[t++] = i + 5;
                    triangles[t++] = i;
                    triangles[t++] = i + 5;
                    triangles[t++] = i + 1;
                }
            }

            mesh.Clear();
            mesh.vertices  = vertices;
            mesh.uv        = uvs;
            mesh.normals   = normals;
            mesh.triangles = triangles;

            // Recalculate bounds and normals
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();

        }   // BuildRing()


        // Picks the two bright or dark colours that stand furthest from the felt.
        private void ColourGuides(Color cloth)
        {
            Color[] choices =
            {
                Color.white,
                new(1.00f, 0.95f, 0.0f),
                new(0.00f, 1.00f, 1.0f),
                new(1.00f, 0.20f, 0.9f),
                new(0.55f, 1.00f, 0.0f),
                Color.black
            };

            // Green counts most towards how different two colours look.
            float Difference(Color c) => 3f * Mathf.Pow(c.r - cloth.r, 2f)
                                       + 6f * Mathf.Pow(c.g - cloth.g, 2f)
                                       + 1f * Mathf.Pow(c.b - cloth.b, 2f);

            System.Array.Sort(choices, (a, b) => Difference(b).CompareTo(Difference(a)));

            SetGuide("Aim  Guide",    choices[0]);
            SetGuide("Target  Guide", choices[1]);

        }   // ColourGuides()


        private void SetGuide(string guideName, Color colour)
        {
            // Compare without spaces, so renaming "Aim Guide" with extra spacing still matches.
            Transform guide = null;

            foreach (Transform child in transform)
            {
                if (child.name.Replace(" ", "") == guideName.Replace(" ", ""))
                {
                    guide = child;
                }
            }

            if (guide == null)
            {
                return;
            }

            LineRenderer line = guide.GetComponent<LineRenderer>();

            // Unlit, so the line keeps its colour in the dim room.
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");

            if (unlit != null)
            {
                line.sharedMaterial.shader = unlit;
            }

            line.sharedMaterial.SetColor("_BaseColor", colour);
            line.widthMultiplier = 0.08f;

        }   // SetGuide()


        private void Start()
        {
            // "Default" is whatever room the scene holds: a placed pool hall prefab, or "Room".
            RoomAmbient placed = FindObjectOfType<RoomAmbient>();
            defaultRoom        = (placed != null) ? placed.gameObject : GameObject.Find("Room");
            defaultAmbient     = RenderSettings.ambientLight;

            felt        = transform.Find("Felt").GetComponent<Renderer>();
            defaultFelt = felt.sharedMaterial;

            var skin = new GameObject("Table Skin", typeof(MeshFilter), typeof(MeshRenderer));
            skin.transform.SetParent(transform, false);

            mesh = new Mesh { name = "Table Skin" };
            skin.GetComponent<MeshFilter>().sharedMesh = mesh;

            skinMaterial = new Material(defaultFelt);
            skinMaterial.SetColor("_BaseColor",  Color.white);
            skinMaterial.SetFloat("_Smoothness", 0.1f);

            skinRenderer = skin.GetComponent<MeshRenderer>();
            skinRenderer.shadowCastingMode = ShadowCastingMode.Off;
            skinRenderer.sharedMaterial    = skinMaterial;

            Apply();

        }   // Start()


    }   // class PoolTableLook

}   // namespace Assets.Scenes.Billiards.Scripts