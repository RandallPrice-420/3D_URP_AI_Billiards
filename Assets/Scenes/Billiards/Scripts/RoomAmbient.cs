using UnityEngine;
using UnityEngine.Rendering;


namespace Assets.Scenes.Billiards.Scripts
{
    // Applies a room's ambient light when its prefab is in the scene.
    [ExecuteAlways]
    public sealed class RoomAmbient : MonoBehaviour
    {
        public Color ambient = new(0.36f, 0.33f, 0.32f);



        private void OnEnable()
        {
            RenderSettings.ambientMode  = AmbientMode.Flat;
            RenderSettings.ambientLight = ambient;

        }   // OnEnable()


    }   // class RoomAmbient

}   // namespace Assets.Scenes.Billiards.Scripts
