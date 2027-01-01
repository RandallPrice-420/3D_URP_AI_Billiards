using UnityEngine;


namespace Assets.Scenes.Billiards.Scripts
{
    // Hides hanging lamps and ceiling details while the camera is above them, so they never block the table.
    public sealed class RoomOverhead : MonoBehaviour
    {
        public float height = 9f;

        private Renderer[] renderers;
        private bool       shown = true;



        private void Awake() => renderers = GetComponentsInChildren<Renderer>();


        private void LateUpdate()
        {
            Camera cam  = Camera.main;
            bool   show = cam != null && !cam.orthographic && cam.transform.position.y < height;

            if (show == shown)
            {
                return;
            }

            shown = show;

            foreach (Renderer item in renderers)
            {
                item.enabled = show;
            }

        }   // LateUpdate()


    }   // class RoomOverhead

}   // namespace Assets.Scenes.Billiards.Scripts
