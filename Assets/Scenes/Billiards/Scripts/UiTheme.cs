using UnityEngine;


namespace Assets.Scenes.Billiards.Scripts
{
    // Art from the Unity UI Samples package, shared by every screen.
    public sealed class UiTheme : ScriptableObject
    {
        public Color  accent = new(0f, 0.549f, 1f);
        public Sprite background;
        public Sprite button;
        public Font   font;
        public Sprite generic;
        public Sprite title;
        public Sprite window;

        // Filled from Audio/Music by the MusicLibrary editor script.
        public AudioClip[] tracks;



        #region .  Partial Code for Pool Halls  --  COMMENTED OUT  .
        //private string Test()
        //{
        //    List<GameObject> hidden = new System.Collections.Generic.List<GameObject>();
        //    GameObject       room   = GameObject.Find("Room");

        //    if (room != null)
        //    {
        //        room.SetActive(false);
        //        hidden.Add(room);
        //    }

        //    Color         amb         = RenderSettings.ambientLight;
        //    AmbientMode   ambientMode = RenderSettings.ambientMode;
        //    GameObject    cameraTemp  = new("CameraTemp");
        //    Camera        camera      = cameraTemp.AddComponent<Camera>();
        //    RenderTexture rt          = new(520, 330, 24);
        //    Texture2D     sheet       = new(1560, 1320, TextureFormat.RGB24, false);

        //    camera.backgroundColor    = Color.black;
        //    camera.clearFlags         = CameraClearFlags.SolidColor;
        //    camera.enabled            = false;
        //    camera.fieldOfView        = 72f;
        //    camera.transform.position = new Vector3(-12f, 9f, -34f);
        //    camera.transform.LookAt(new Vector3(2f, 2f, 16f));


        //    for (int i = 1; i <= 12; i++)
        //    {
        //        GameObject prefab           = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Scenes/Billiards/Prefabs/Rooms/PoolHall_{i}.prefab");
        //        GameObject inst             = UnityEngine.Object.Instantiate(prefab);
        //        GameObject felt             = GameObject .CreatePrimitive(PrimitiveType.Cube);
        //        felt  .transform.position   = new Vector3(0, -0.25f, 0);
        //        felt  .transform.localScale = new Vector3(28.2f, 0.5f, 15.5f);
        //        camera.targetTexture        = rt;
        //        camera.Render();
                
        //        RenderTexture.active = rt;
        //        sheet.ReadPixels(new Rect(0, 0, 520, 330),
        //                                 ((i - 1) % 3) * 520,
        //                                 990 - ((i - 1) / 3) * 330);
                
        //        RenderTexture.active = null;
        //        UnityEngine  .Object.DestroyImmediate(inst);
        //        UnityEngine  .Object.DestroyImmediate(felt);
        //    }

        //    sheet.Apply();

        //    string path = $"{System.IO.Directory.GetParent(Application.dataPath).FullName}/Temp/halls_preview.png";

        //    System.IO.File.WriteAllBytes(path, sheet.EncodeToPNG());

        //    camera.targetTexture = null;
            
        //    UnityEngine.Object.DestroyImmediate(cameraTemp);
        //    UnityEngine.Object.DestroyImmediate(rt);
        //    UnityEngine.Object.DestroyImmediate(sheet);

        //    foreach (GameObject g in hidden)
        //    {
        //        g.SetActive(true);
        //    }

        //    RenderSettings.ambientMode = ambientMode; RenderSettings.ambientLight = amb;

        //    return path;
        //}   // Test()
        #endregion

    }   // class UITheme

}   // namespace Assets.Scenes.Billiards.Scripts
