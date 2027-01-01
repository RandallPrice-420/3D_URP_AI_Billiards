using UnityEngine;


namespace Assets.Scenes.Billiards.Scripts
{
    public enum Setting
    {
        AimBounces,
        AimLine,
        AimSensitivity,
        BallBounce,
        BallSpeed,
        CuePower,
        EffectsVolume,
        FeltColor,    // 0 = default, otherwise 1-based list position.
        Friction,
        Fullscreen,
        MasterVolume,
        MatchCoins,
        MatchCoinsMax,
        MatchCoinsMin,
        Music,
        MusicTrack,   // 0 = random,  otherwise 1-based track number.
        MusicVolume,
        Quality,
        RackCoins,
        RackCoinsMax,
        RackCoinsMin,
        RacksToWin,
        RailBounce,
        RoomStyle,    // 0 = the scene's own room, otherwise 1-based list position.
        TableStyle,   // 0 = default, otherwise 1-based list position.
        TargetLine,
        TargetRings,
        TopDownStart,
        VSync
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
            Screen         .fullScreen = IsOn(Setting.Fullscreen);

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
            Setting.AimBounces     =>   2.00f,
            Setting.AimLine        =>   1.00f,
            Setting.AimSensitivity =>   2.00f,
            Setting.BallBounce     =>   0.95f,
            Setting.BallSpeed      =>   1.00f,
            Setting.CuePower       =>  75.00f,
            Setting.EffectsVolume  =>   0.80f,
            Setting.Friction       =>   2.20f,
            Setting.Fullscreen     => Screen.fullScreen ? 1.00f : 0.00f,
            Setting.MasterVolume   =>   0.80f,
            Setting.MatchCoins     =>  10.00f,
            Setting.MatchCoinsMax  => 100.00f,
            Setting.MatchCoinsMin  =>  10.00f,
            Setting.Music          =>   1.00f,
            Setting.MusicVolume    =>   0.40f,
            Setting.Quality        => QualitySettings.GetQualityLevel(),
            Setting.RackCoins      =>   1.00f,
            Setting.RackCoinsMax   =>  10.00f,
            Setting.RackCoinsMin   =>   1.00f,
            Setting.RacksToWin     =>   2.00f,
            Setting.RailBounce     =>   0.80f,
            Setting.TargetLine     =>   1.00f,
            Setting.TargetRings    =>   1.00f,
            Setting.TopDownStart   =>   0.00f,
            Setting.VSync          =>   1.00f,
                                 _ => .000f
        };


        private static void Load()
        {
            if (values != null)
            {
                return;
            }

            Setting[] all = (Setting[])System.Enum.GetValues(typeof(Setting));
            values = new float[all.Length];

            foreach (Setting setting in all)
            {
                values[(int)setting] = PlayerPrefs.GetFloat(Prefix + setting, Default(setting));
            }

        }   // Load()


    }   // class GameSettings

}   // namespace Assets.Scenes.Billiards.Scripts
