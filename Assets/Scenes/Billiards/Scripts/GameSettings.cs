using UnityEngine;


namespace Billiards
{
    public enum Setting
    {
        MasterVolume,
        EffectsVolume,
        MusicVolume,
        Music,
        Fullscreen,
        VSync,
        Quality,
        TopDownStart,
        BallSpeed,
        CuePower,
        BallBounce,
        RailBounce,
        Friction,
        AimLine,
        TargetLine,
        AimBounces,
        TargetRings,
        AimSensitivity,
        RacksToWin,
        MusicTrack,   // 0 = random, otherwise 1-based track number.
        FeltColor,    // 0 = default, otherwise 1-based list position.
        TableStyle    // 0 = default, otherwise 1-based list position.
    }



    // Player settings, saved in PlayerPrefs. Toggles are stored as 0 or 1.
    public static class GameSettings
    {
        private const string Prefix = "Billiards.";

        private static float[] values;



        public static void ApplyDisplay()
        {
            QualitySettings.SetQualityLevel(Mathf.RoundToInt(Get(Setting.Quality)), true);
            QualitySettings.vSyncCount = IsOn(Setting.VSync) ? 1 : 0;
            Screen.fullScreen          = IsOn(Setting.Fullscreen);

        }   // ApplyDisplay()


        public static float Get(Setting setting)
        {
            Load();

            return values[(int)setting];

        }   // Get()


        public static bool IsOn(Setting setting) => Get(setting) > 0.5f;


        public static void ResetToDefaults()
        {
            foreach (Setting setting in System.Enum.GetValues(typeof(Setting)))
            {
                Set(setting, Default(setting));
            }

        }   // ResetToDefaults()


        public static void Set(Setting setting, float value)
        {
            Load();

            values[(int)setting] = value;
            PlayerPrefs.SetFloat(Prefix + setting, value);

        }   // Set()



        private static float Default(Setting setting) => setting switch
        {
            Setting.MasterVolume   => 0.8f,
            Setting.EffectsVolume  => 0.8f,
            Setting.MusicVolume    => 0.4f,
            Setting.Music          => 1f,
            Setting.Fullscreen     => Screen.fullScreen ? 1f : 0f,
            Setting.VSync          => 1f,
            Setting.Quality        => QualitySettings.GetQualityLevel(),
            Setting.TopDownStart   => 0f,
            Setting.BallSpeed      => 1f,
            Setting.CuePower       => 75f,
            Setting.BallBounce     => 0.95f,
            Setting.RailBounce     => 0.8f,
            Setting.Friction       => 2.2f,
            Setting.AimLine        => 1f,
            Setting.TargetLine     => 1f,
            Setting.AimBounces     => 2f,
            Setting.TargetRings    => 1f,
            Setting.AimSensitivity => 2f,
            Setting.RacksToWin     => 2f,
            _                      => 0f
        };


        private static void Load()
        {
            if (values != null)
            {
                return;
            }

            var all = (Setting[])System.Enum.GetValues(typeof(Setting));
            values  = new float[all.Length];

            foreach (Setting setting in all)
            {
                values[(int)setting] = PlayerPrefs.GetFloat(Prefix + setting, Default(setting));
            }

        }   // Load()


    }   // class GameSettings

}   // namespace Billiards
