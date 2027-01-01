using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;


namespace Assets.Scenes.Billiards.Editor
{
    // LED strips on the felt at the foot of the rails, and bloom to make them glow.
    // Run from Tools > Billiards > Add Rail Glow. Running it again rebuilds the glow.
    public static class RailGlow
    {
        private const           string Folder     = "Assets/Scenes/Billiards/Room";
        private const           float  Brightness = 3f;    // Above 1 so that only the strips bloom.
        private static readonly Color  Colour     = new(0.05f, 0.6f, 1f);



        [MenuItem("Tools/Billiards/Add Rail Glow")]
        public static void Add()
        {
            Scene scene = EditorSceneManager.GetActiveScene();

            if (EditorApplication.isPlaying || !AssetDatabase.IsValidFolder(Folder))
            {
                Debug.LogWarning("Rail glow not added:  stop Play mode and build the room first.");

                return;
            }

            // Running it again replaces the previous glow.
            GameObject old = GameObject.Find("Rail Glow");

            if (old != null)
            {
                Object.DestroyImmediate(old);
            }

            Transform root     = new GameObject("Rail Glow").transform;
            Material  material = new(Shader.Find("Universal Render Pipeline/Unlit"));

            material.SetColor("_BaseColor", Colour * Brightness);
            AssetDatabase.CreateAsset(material, $"{Folder}/Rail Glow.mat");

            // On the felt against the foot of each rail, broken at the pockets.
            // Kept narrow so that balls resting on a cushion don't cut through them.
            foreach (float side in new[] { -1f, 1f })
            {
                foreach (float end in new[] { -1f, 1f })
                {
                    Strip(root, new Vector3(end * 6.275f, 0.03f, side * 6.31f), new Vector3(11.25f, 0.06f, 0.08f), material);
                }

                Strip(root, new Vector3(side * 12.66f, 0.03f, 0f), new Vector3(0.08f, 0.06f, 11.2f), material);
            }

            AddBloom(root);

            AssetDatabase     .SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            Debug.Log("Rail glow added.");

        }   // Add()


        private static void AddBloom(Transform root)
        {
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, $"{Folder}/Rail Glow Bloom.asset");

            Bloom bloom           = profile.Add<Bloom>(true);
            bloom.threshold.value = 1.1f;
            bloom.intensity.value = 1.2f;
            bloom.scatter  .value = 0.65f;
            AssetDatabase.AddObjectToAsset(bloom, profile);

            Volume volume         = new GameObject("Bloom Volume").AddComponent<Volume>();
            volume.isGlobal       = true;
            volume.sharedProfile  = profile;
            volume.transform.SetParent(root);

            Camera camera = Camera.main;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            EditorUtility.SetDirty(camera.gameObject);

        }   // AddBloom()


        private static void Strip(Transform root, Vector3 position, Vector3 scale, Material material)
        {
            GameObject strip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            strip.name       = "Strip";

            Object.DestroyImmediate(strip.GetComponent<Collider>());

            strip.transform.SetParent(root);
            strip.transform.localScale = scale;
            strip.transform.position   = position;

            MeshRenderer renderer      = strip.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.sharedMaterial    = material;

        }   // Strip()


    }   // class RailGlow

}   // namespace Assets.Scenes.Billiards.Editor
