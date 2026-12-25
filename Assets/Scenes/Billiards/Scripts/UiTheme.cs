using UnityEngine;


namespace Billiards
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

    }   // class UiTheme

}   // namespace Billiards
