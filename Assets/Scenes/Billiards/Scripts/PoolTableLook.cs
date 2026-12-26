using System;
using UnityEngine;
using UnityEngine.Rendering;


namespace Billiards
{
    // One top-view table image, with the positions of its frame edge and cushion line as UVs.
    [Serializable]
    public sealed class TableSkin
    {
        public Texture2D image;
        public Vector4   u;    // Left edge, left cushion, right cushion, right edge.
        public Vector4   v;    // Bottom edge, bottom cushion, top cushion, top edge.
    }



    // Applies the chosen felt colour, and wraps the chosen table image around the rails.
    [RequireComponent(typeof(PoolGame))]
    public sealed class PoolTableLook : MonoBehaviour
    {
        public Material[]  feltColors = new Material[0];
        public TableSkin[] skins      = new TableSkin[0];

        private const float RailWidth  = 1.4f;
        private const float SkinHeight = 0.405f;    // Just above the rails, below the pocket tops.

        private Renderer     felt;
        private Material     defaultFelt;
        private MeshRenderer skinRenderer;
        private Material     skinMaterial;
        private Mesh         mesh;



        private void Start()
        {
            felt        = transform.Find("Felt").GetComponent<Renderer>();
            defaultFelt = felt.sharedMaterial;

            var skin = new GameObject("Table Skin", typeof(MeshFilter), typeof(MeshRenderer));
            skin.transform.SetParent(transform, false);

            mesh = new Mesh { name = "Table Skin" };
            skin.GetComponent<MeshFilter>().sharedMesh = mesh;

            skinMaterial = new Material(defaultFelt);
            skinMaterial.SetColor("_BaseColor", Color.white);
            skinMaterial.SetFloat("_Smoothness", 0.1f);

            skinRenderer                   = skin.GetComponent<MeshRenderer>();
            skinRenderer.sharedMaterial    = skinMaterial;
            skinRenderer.shadowCastingMode = ShadowCastingMode.Off;

            Apply();

        }   // Start()


        // 0 keeps the original look, otherwise the values are 1-based list positions.
        public void Apply()
        {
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


        // A 3 x 3 grid with the middle cell left open for the playing surface.
        private void BuildRing(TableSkin skin)
        {
            const float l = PoolPhysics.HalfLength;
            const float w = PoolPhysics.HalfWidth;

            float[] xs = { -l - RailWidth, -l, l, l + RailWidth };
            float[] zs = { -w - RailWidth, -w, w, w + RailWidth };

            var vertices  = new Vector3[16];
            var uvs       = new Vector2[16];
            var normals   = new Vector3[16];
            var triangles = new int[8 * 6];
            int t         = 0;

            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    int i       = row * 4 + column;
                    vertices[i] = new Vector3(xs[column], SkinHeight, zs[row]);
                    uvs[i]      = new Vector2(skin.u[column], skin.v[row]);
                    normals[i]  = Vector3.up;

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

        }   // BuildRing()


    }   // class PoolTableLook

}   // namespace Billiards
