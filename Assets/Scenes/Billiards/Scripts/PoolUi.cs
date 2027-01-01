using Assets.Scenes.Billiards.Scripts;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace Assets.Scenes.Billiards.Editor
{
    // Splash, main menu, settings, pause and result screens, plus the match score.
    [RequireComponent(typeof(PoolGame))]
    public sealed class PoolUi : MonoBehaviour
    {
        private enum Page
        {
            Splash,
            Menu,
            Settings,
            Playing,
            Pause,
            RackOver,
            MatchOver,
            ConfirmQuit
        }

        private static readonly string[] Tabs = { "AUDIO", "DISPLAY", "PHYSICS", "GAME", "TABLE" };

        // In the order of the PoolHall prefabs.
        private static readonly string[] RoomNames =
        {
            "Saloon  Bar", "Modern  Dark", "Green  Panelled", "Club  Study", "Sports  Den", "Vintage  Lounge",
            "Persian  Palace", "Hotel  Lounge", "Cozy  Pub", "Grand  Library", "Collectors  Room", "Neon  Arcade"
        };

        private const float ResultDelay = 1.5f;
        private const float SplashSeconds = 120.0f;         // 3.5f;

        private readonly int[] coins = new int[2];
        private readonly int[] score = new int[2];
        private readonly Text[] tabCaptions = new Text[5];

        private int breaker;
        private Transform canvas;
        private PoolGame game;
        private int matchAward;
        private Page page;
        private int rackAward;
        private bool coinsShown;    // The falling coins only play once per win.
        private bool rackScored;
        private RectTransform rows;
        private float rowStep = 75f;
        private GameObject screen;
        private Page settingsReturn;
        private int tab;
        private UiTheme theme;
        private float timer;
        private bool wasBallInHand;



        // Shower of coins over the screen, plus a counter for the coins just won.
        private void AddCoins(Transform window, float counterY, float rowY, bool showRow, int award, int shower)
        {
            Text counter = UiKit.Label(theme, window, "", 46, new Vector2(0f, counterY), new Vector2(600f, 56f));
            counter.color = UiKit.Gold;

            UiCoins effect = screen.AddComponent<UiCoins>();
            effect.award = award;
            effect.counter = counter;
            effect.rowParent = showRow ? window : null;
            effect.rowY = rowY;
            effect.shower = shower;
            effect.minimumSeconds = showRow ? 3f : 5f;    // Only the rack screen lines coins up.
            effect.sound = game.Audio;
            effect.alreadyShown = coinsShown;
            coinsShown = true;

        }   // AddCoins()


        private void ApplySettings()
        {
            GameSettings.ApplyDisplay();
            game.Audio  .ApplyVolumes();
            game        .ApplySettings();
                        
            if (TryGetComponent<PoolTableLook>(out var look))
            {
                look.Apply();
            }

        }   // ApplySettings()


        private void Banner(string text, Color colour)
        {
            Text label  = UiKit.Label(theme, canvas, text, 140, Vector2.zero, new Vector2(1200f, 200f));
            label.color = colour;

            label.gameObject.AddComponent<Outline>().effectDistance = new Vector2(4f, -4f);
            label.gameObject.AddComponent<UiBanner>();

        }   // Banner()


        private void Button(Transform parent, string text, Vector2 position, Vector2 size, Action clicked)
        {
            UiKit.Button(theme, parent, text, position, size, () =>
            {
                game.Audio.Button();
                clicked();
            });

        }   // Button()


        private void BuildConfirmQuit()
        {
            Transform window = Window(NewScreen(true), new Vector2(760f, 400f));

            UiKit.Title(theme, window, "ARE  YOU  SURE?",      new Vector2(0f, 100f), 620f);
            UiKit.Label(theme, window, "Quit  the  game?", 38, new Vector2(0f, 0f), new Vector2(600f, 60f));

            Button(window, "QUIT",   new Vector2(-170f, -110f), new Vector2(300f, 85f), Quit);
            Button(window, "CANCEL", new Vector2( 170f, -110f), new Vector2(300f, 85f), () => Show(Page.Menu));

        }   // BuildConfirmQuit()


        private void BuildMatchOver()
        {
            Transform root   = NewScreen(true);
            int       winner = game.Rules.Winner;

            // Fireworks sit between the background and the window.
            GameObject sky = new("Fireworks", typeof(RectTransform));
            sky.transform.SetParent(root, false);
            sky.AddComponent<UiFireworks>().sound = game.Audio;

            UiKit.Title(theme, root, $"Player  {winner + 1}  Wins  Match  !", new Vector2(0f, 340f), 1000f);

            Transform window = Window(root, new Vector2(900f, 580f));

            Text result  = UiKit.Label(theme, window, "VICTORY", 80, new Vector2(0f, 200f), new Vector2(700f, 100f));
            result.color = PoolHud.PlayerColors[winner];

            UiKit.Label(theme, window, $"Player {2 - winner}:   Better  luck  next  time", 34, new Vector2(0f, 120f), new Vector2(800f, 50f));
            UiKit.Label(theme, window, $"Final  Score   {score[0]}  -  {score[1]}", 44, new Vector2(0f, 55f), new Vector2(800f, 60f));
            UiKit.Label(theme, window, $"Total  Coins    Player  1:   {coins[0]}      Player  2:   {coins[1]}", 32,
                        new Vector2(0f, -100f), new Vector2(800f, 50f));

            AddCoins(window, -30f, 0f, false, rackAward + matchAward, 90);

            Button(window, "PLAY  AGAIN", new Vector2(-280f, -200f), new Vector2(260f, 85f), NewMatch);
            Button(window, "SETTINGS",    new Vector2(   0f, -200f), new Vector2(260f, 85f), () => OpenSettings(Page.MatchOver));
            Button(window, "MAIN  MENU",  new Vector2( 280f, -200f), new Vector2(260f, 85f), () => Show(Page.Menu));

        }   // BuildMatchOver()


        private void BuildMenu()
        {
            Transform root = NewScreen(true);

            UiKit.Title(theme, root, "BILLIARDS", new Vector2(0f, 300f), 800f);

            Transform window = Window(root, new Vector2(640f, 500f));
            Vector2   size   = new(380f, 90f);

            Button(window, "PLAY",     new Vector2(0f,  120f), size, NewMatch);
            Button(window, "SETTINGS", new Vector2(0f,    0f), size, () => OpenSettings(Page.Menu));
            Button(window, "QUIT",     new Vector2(0f, -120f), size, () => Show(Page.ConfirmQuit));

        }   // BuildMenu()


        private void BuildPause()
        {
            Transform window = Window(NewScreen(false), new Vector2(640f, 660f));
            Vector2   size   = new(400f, 85f);

            UiKit.Title(theme, window, "PAUSED", new Vector2(0f, 240f), 500f);

            Button(window, "RESUME",        new Vector2(0f,  110f), size, () => Show(Page.Playing));
            Button(window, "RESTART  RACK", new Vector2(0f,    5f), size, NewRack);
            Button(window, "SETTINGS",      new Vector2(0f, -100f), size, () => OpenSettings(Page.Pause));
            Button(window, "MAIN  MENU",    new Vector2(0f, -205f), size, () => Show(Page.Menu));

        }   // BuildPause()


        private void BuildRackOver()
        {
            Transform window = Window(NewScreen(false), new Vector2(1000f, 700f));
            int       winner = game.Rules.Winner;

            UiKit.Title(theme, window, $"Player  {winner + 1}  Wins  Rack  !", new Vector2(0f, 260f), 900f);
            UiKit.Label(theme, window, $"Player  {2 - winner}  loses  this  one", 36, new Vector2(0f, 170f), new Vector2(800f, 50f));
            UiKit.Label(theme, window, game.Rules.Message, 28, new Vector2(0f, 120f), new Vector2(800f, 50f));
            UiKit.Label(theme, window, $"{score[0]}  -  {score[1]}", 72, new Vector2(0f, 45f), new Vector2(600f, 90f)).color = UiKit.Gold;
            UiKit.Label(theme, window, $"Total  Coins          Player  1:  {coins[0]}          Player  2:  {coins[1]}", 30, new Vector2(0f, -140f), new Vector2(800f, 40f));

            AddCoins(window, -30f, -90f, true, rackAward, 35);

            Button(window, "NEXT  RACK", new Vector2(-290f, -240f), new Vector2(270f, 85f), () =>
            {
                breaker = 1 - breaker;
                NewRack();
            });

            Button(window, "SETTINGS",   new Vector2(  0f, -240f), new Vector2(270f, 85f), () => OpenSettings(Page.RackOver));
            Button(window, "MAIN  MENU", new Vector2(290f, -240f), new Vector2(270f, 85f), () => Show(Page.Menu));

        }   // BuildRackOver()


        private void BuildRows()
        {
            foreach (Transform child in rows)
            {
                Destroy(child.gameObject);
            }

            float y = 165f;
            rowStep = (tab == 3) ? 62f : 75f;    // The Game tab has the most rows.

            UiTransition.Play(rows.gameObject, 0.85f, 1f, 0.25f);

            for (int i = 0; i < tabCaptions.Length; i++)
            {
                tabCaptions[i].color = (i == tab) ? UiKit.Gold : UiKit.Cream;
            }

            switch (tab)
            {
                case 0:
                    VolumeRow(ref y, "Master  Volume",       Setting.MasterVolume,  () => game.Audio.Button());
                    VolumeRow(ref y, "Effects  Volume",      Setting.EffectsVolume, () => game.Audio.PlayRandomEffect());
                    ToggleRow(ref y, "Music",                Setting.Music);
                    SliderRow(ref y, "Music  Volume",        Setting.MusicVolume, 0f, 1f, v => $"{v:P0}");
                    MusicTrackRow(ref y);
                    break;

                case 1:
                    ToggleRow(ref y, "Full  Screen",         Setting.Fullscreen);
                    ToggleRow(ref y, "VSync",                Setting.VSync);
                    StepRow  (ref y, "Graphics  quality",    Setting.Quality, 0, QualitySettings.names.Length - 1, v => QualitySettings.names[v]);
                    ToggleRow(ref y, "Start  in  Top  View", Setting.TopDownStart);
                    break;

                case 2:
                    SliderRow(ref y, "Ball  Speed",          Setting.BallSpeed, 0.5f, 1.5f, v => $"{v:F2}x");
                    SliderRow(ref y, "Cue  Stick  Power",    Setting.CuePower, 40f, 110f, v => $"{v / 75f:P0}");
                    SliderRow(ref y, "Ball  Bounciness",     Setting.BallBounce, 0.7f, 1f, v => $"{v:F2}");
                    SliderRow(ref y, "Rail  Bounciness",     Setting.RailBounce, 0.5f, 0.95f, v => $"{v:F2}");
                    SliderRow(ref y, "Cloth  Friction",      Setting.Friction, 1f, 5f, v => $"{v:F1}");
                    break;

                case 4:
                    BuildTableRows(ref y);
                    break;

                default:
                    StepRow  (ref y, "Racks  to  Win",       Setting.RacksToWin,     1, 5, v => v.ToString());
                    ToggleRow(ref y, "Aim  Line",            Setting.AimLine);
                    ToggleRow(ref y, "Target  Line",         Setting.TargetLine);
                    StepRow  (ref y, "Cushion  Bounces",     Setting.AimBounces,     0, 4, v => v.ToString());
                    ToggleRow(ref y, "Ball  Glow",           Setting.TargetRings);
                    SliderRow(ref y, "Aim  Sensitivity",     Setting.AimSensitivity, 0.5f, 4f, v => $"{v:F1}");
                    CoinRow  (ref y, "Coins  per  Rack",     Setting.RackCoins,  Setting.RackCoinsMin,  Setting.RackCoinsMax);
                    CoinRow  (ref y, "Coins  per  Match",    Setting.MatchCoins, Setting.MatchCoinsMin, Setting.MatchCoinsMax);
                    break;
            }

        }   // BuildRows()


        private void BuildSettings()
        {
            Transform window = Window(NewScreen(settingsReturn == Page.Menu), new Vector2(1200f, 940f));

            UiKit.Title(theme, window, "SETTINGS", new Vector2(0f, 385f), 700f);

            for (int i = 0; i < Tabs.Length; i++)
            {
                int index = i;

                Button tabButton = UiKit.Button(theme, window, Tabs[i], new Vector2(-440f + i * 220f, 275f),
                                                new Vector2(205f, 70f), () =>
                                                {
                                                    game.Audio.Button();
                                                    tab = index;
                                                    BuildRows();
                                                });

                tabCaptions[i] = tabButton.GetComponentInChildren<Text>();
            }

            rows = (RectTransform)new GameObject("Rows", typeof(RectTransform)).transform;
            rows.SetParent(window, false);
            UiKit.Place(rows, UiKit.Center, Vector2.zero, Vector2.zero);

            BuildRows();

            Button(window, "DEFAULTS", new Vector2(-190f, -370f), new Vector2(330f, 80f), () =>
            {
                GameSettings.ResetToDefaults();
                ApplySettings();
                BuildRows();
            });

            Button(window, "BACK", new Vector2(190f, -370f), new Vector2(330f, 80f), () => Show(settingsReturn));

        }   // BuildSettings()


        private void BuildSplash()
        {
            Transform root = NewScreen(true);

            UiKit.Title(theme, root, "BILLIARDS",                      new Vector2(0f,  300f), 900f);
            UiKit.Label(theme, root, "8-BALL  -  TWO  PLAYERS",    40, new Vector2(0f,  200f), new Vector2(900f, 60f));
            UiKit.Label(theme, root, "Press  any  key  to  start", 40, new Vector2(0f, -300f), new Vector2(600f, 50f));

        }   // BuildSplash()


        // Felt colour and table style pickers, with a preview since the menu hides the table.
        private void BuildTableRows(ref float y)
        {
            if (!TryGetComponent<PoolTableLook>(out var look))
            {
                RowLabel(y, "Run Tools > Billiards > Refresh Table Options");

                return;
            }

            RawImage preview = new GameObject("Preview", typeof(RawImage)).GetComponent<RawImage>();
            Image    swatch  = UiKit.Panel(rows, null, Color.clear, UiKit.Center, new Vector2(390f, 165f), new Vector2(60f, 60f));

            preview.transform.SetParent(rows, false);
            preview.raycastTarget = false;
            UiKit.Place(preview.rectTransform, UiKit.Center, new Vector2(0f, -155f), new Vector2(450f, 250f));

            string FeltName(int index)
            {
                swatch.color = (index == 0) ? Color.clear : look.feltColors[index - 1].GetColor("_BaseColor");

                return (index == 0) ? "Default" : look.feltColors[index - 1].name.Replace('_', ' ');
            }

            string StyleName(int index)
            {
                preview.enabled = index > 0;
                preview.texture = (index > 0) ? look.skins[index - 1].image : null;

                return (index == 0) ? "Default" : $"Style {index}";
            }

            StepRow(ref y, "Felt color",  Setting.FeltColor,  0, look.feltColors.Length, FeltName);
            StepRow(ref y, "Table style", Setting.TableStyle, 0, look.skins     .Length, StyleName);
            StepRow(ref y, "Room",        Setting.RoomStyle,  0, look.rooms     .Length,
                    index => (index == 0) ? "Default"
                           : (index <= RoomNames.Length) ? RoomNames[index - 1]
                           : look.rooms[index - 1].name);

        }   // BuildTableRows()


        private static int CoinAward(Setting value, Setting min, Setting max) =>
                                     Mathf.RoundToInt(Mathf.Clamp(GameSettings.Get(value),
                                                                  GameSettings.Get(min),
                                                                  GameSettings.Get(max)));


        // A coin amount with editable limits. The minimum always stays below the maximum.
        private void CoinRow(ref float y, string name, Setting amount, Setting minimum, Setting maximum)
        {
            const int Highest = 999;
            const int Lowest  = 1;

            RowLabel(y, name);

            Text       value        = UiKit.Label(theme, rows, "", 30, new Vector2(-30f, y), new Vector2(90f, 50f));
            InputField minimumField = null;
            InputField maximumField = null;
            value.color             = UiKit.Gold;

            void Show(int current)
            {
                int high   = Mathf.RoundToInt(GameSettings.Get(maximum));
                int low    = Mathf.RoundToInt(GameSettings.Get(minimum));
                current    = Mathf.Clamp(current, low, high);
                value.text = current.ToString();

                GameSettings.Set(amount, current);

                minimumField.SetTextWithoutNotify(low.ToString());
                maximumField.SetTextWithoutNotify(high.ToString());
            }

            int Current() => Mathf.RoundToInt(GameSettings.Get(amount));

            minimumField = NumberField(new Vector2(285f, y), text =>
            {
                int high = Mathf.RoundToInt(GameSettings.Get(maximum));
                int low  = int.TryParse(text, out int typed) ? typed : Lowest;

                GameSettings.Set(minimum, Mathf.Clamp(low, Lowest, high - 1));
                Show(Current());
            });

            maximumField = NumberField(new Vector2(475f, y), text =>
            {
                int high = int.TryParse(text, out int typed) ? typed : Highest;
                int low  = Mathf.RoundToInt(GameSettings.Get(minimum));

                GameSettings.Set(maximum, Mathf.Clamp(high, low + 1, Highest));
                Show(Current());
            });

            Button(rows, "<", new Vector2(-110f, y), new Vector2(60f, 55f), () => Show(Current() - 1));
            Button(rows, ">", new Vector2(50f, y), new Vector2(60f, 55f), () => Show(Current() + 1));

            UiKit.Label(theme, rows, "Min", 28, new Vector2(190f, y), new Vector2(80f, 50f)).color = UiKit.Mint;
            UiKit.Label(theme, rows, "Max", 28, new Vector2(380f, y), new Vector2(80f, 50f)).color = UiKit.Mint;

            Show(Current());
            y -= rowStep;

        }   // CoinRow()


        private void NewMatch()
        {
            breaker = 0;
            coins[0] = 0;
            coins[1] = 0;
            score[0] = 0;
            score[1] = 0;

            game.Rules.RacksWon[0] = 0;
            game.Rules.RacksWon[1] = 0;

            NewRack();

        }   // NewMatch()


        private void NewRack()
        {
            rackScored = false;
            game.StartRack(breaker);
            Show(Page.Playing);

        }   // NewRack()


        private Transform NewScreen(bool opaque)
        {
            screen = UiKit.Screen(canvas,
                                  page.ToString(),
                                  opaque ? theme.background : null,
                                  opaque ? Color.white : new Color(0f, 0f, 0f, 0.65f));

            return screen.transform;

        }   // NewScreen()


        private InputField NumberField(Vector2 position, Action<string> edited)
        {
            Image box = UiKit.Panel(rows, null, new Color(0f, 0f, 0f, 0.6f), UiKit.Center, position, new Vector2(100f, 50f));
            Text text = UiKit.Label(theme, box.transform, "", 30, Vector2.zero, new Vector2(90f, 46f));

            text.color = UiKit.Gold;
            text.supportRichText = false;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            InputField field = box.gameObject.AddComponent<InputField>();
            field.textComponent = text;
            field.targetGraphic = box;
            field.contentType = InputField.ContentType.IntegerNumber;
            field.characterLimit = 3;
            field.onEndEdit.AddListener(value => edited(value));

            return field;

        }   // NumberField()


        private void OpenSettings(Page from)
        {
            settingsReturn = from;
            Show(Page.Settings);

        }   // OpenSettings()


        private void Quit()
        {
            PlayerPrefs.Save();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif

        }   // Quit()


        private void RowLabel(float y, string text) => UiKit.Label(theme,
                                                                   rows,
                                                                   text,
                                                                   34,
                                                                   new Vector2(-270f, y),
                                                                   new Vector2(420f, 50f),
                                                                   TextAnchor.MiddleLeft).color = UiKit.Mint;


        private void Show(Page next)
        {
            page = next;
            timer = 0f;

            // The old screen animates away underneath the new one.
            if (screen != null)
            {
                UiTransition.Play(screen, 1f, 1.12f, 0.25f, true);
                screen = null;
            }

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }

            game.SetPlaying(next == Page.Playing);
            game.SetHudVisible(next == Page.Playing || next == Page.Pause || next == Page.RackOver);

            switch (next)
            {
                case Page.ConfirmQuit: BuildConfirmQuit(); break;
                case Page.MatchOver: BuildMatchOver(); break;
                case Page.Menu: BuildMenu(); break;
                case Page.Pause: BuildPause(); break;
                case Page.RackOver: BuildRackOver(); break;
                case Page.Settings: BuildSettings(); break;
                case Page.Splash: BuildSplash(); break;
            }

            if (screen != null)
            {
                UiTransition.Play(screen, 1.12f, 1f, 0.35f);
            }

        }   // Show()



        private void VolumeRow(ref float y, string name, Setting setting, Action test)
        {
            RowLabel(y, name);

            Slider slider = UiKit.Slider(theme, rows, new Vector2(100f, y), 340f, 0f, 1f, GameSettings.Get(setting));
            Text value = UiKit.Label(theme, rows, $"{slider.value:P0}", 30, new Vector2(390f, y), new Vector2(180f, 50f));
            value.color = UiKit.Gold;

            slider.onValueChanged.AddListener(v =>
            {
                value.text = $"{v:P0}";
                GameSettings.Set(setting, v);
                ApplySettings();
            });

            Button(rows, "TEST", new Vector2(520f, y), new Vector2(90f, 55f), test);

            y -= rowStep;

        }   // VolumeRow()


        private void MusicTrackRow(ref float y)
        {
            RowLabel(y, "Music  Track");

            var options = new List<string> { "Random" };
            foreach (AudioClip track in theme.tracks)
            {
                options.Add(track.name.Replace('_', ' '));
            }

            int current = Mathf.Clamp(Mathf.RoundToInt(GameSettings.Get(Setting.MusicTrack)), 0, theme.tracks.Length);

            UiPicker.Create(theme, rows, new Vector2(100f, y), new Vector2(420f, 60f), options, current, index =>
            {
                GameSettings.Set(Setting.MusicTrack, index);
                ApplySettings();
            });

            y -= rowStep + 20f;

        }   // MusicTrackRow()


        private void SliderRow(ref float y, string name, Setting setting, float min, float max, Func<float, string> format)
        {
            RowLabel(y, name);

            Slider slider = UiKit.Slider(theme, rows, new Vector2(100f, y), 340f, min, max, GameSettings.Get(setting));
            Text value = UiKit.Label(theme, rows, format(slider.value), 30, new Vector2(390f, y), new Vector2(180f, 50f));
            value.color = UiKit.Gold;

            slider.onValueChanged.AddListener(v =>
            {
                value.text = format(v);
                GameSettings.Set(setting, v);
                ApplySettings();
            });

            y -= rowStep;

        }   // SliderRow()


        private void Start()
        {
            game = GetComponent<PoolGame>();
            theme = game.Theme;

            if (EventSystem.current == null)
            {
                new GameObject("Event System", typeof(EventSystem), typeof(StandaloneInputModule));
            }

            canvas = UiKit.NewCanvas(transform, "Menus", 10).transform;

            game.AddHudButton("SETTINGS  (F1)", () =>
            {
                game.Audio.Button();
                OpenSettings(Page.Playing);
            });

            GameSettings.ApplyDisplay();
            Show(Page.Splash);

        }   // Start()


        private void StepRow(ref float y, string name, Setting setting, int min, int max, Func<int, string> format)
        {
            RowLabel(y, name);

            int current = Mathf.Clamp(Mathf.RoundToInt(GameSettings.Get(setting)), min, max);
            Text value = UiKit.Label(theme, rows, format(current), 30, new Vector2(150f, y), new Vector2(260f, 50f));
            value.color = UiKit.Gold;

            // Long names, such as music tracks, shrink to fit.
            value.horizontalOverflow = HorizontalWrapMode.Wrap;
            value.verticalOverflow = VerticalWrapMode.Truncate;
            value.resizeTextForBestFit = true;
            value.resizeTextMaxSize = 30;
            value.resizeTextMinSize = 16;

            void Step(int delta)
            {
                current = Mathf.Clamp(current + delta, min, max);
                value.text = format(current);
                GameSettings.Set(setting, current);
                ApplySettings();
            }

            Button(rows, "<", new Vector2(-20f, y), new Vector2(70f, 60f), () => Step(-1));
            Button(rows, ">", new Vector2(320f, y), new Vector2(70f, 60f), () => Step(1));

            y -= rowStep;

        }   // StepRow()


        private void ToggleRow(ref float y, string name, Setting setting)
        {
            RowLabel(y, name);

            UiKit.Toggle(theme, rows, new Vector2(100f, y), GameSettings.IsOn(setting)).onValueChanged.AddListener(on =>
            {
                game.Audio.Button();
                GameSettings.Set(setting, on ? 1f : 0f);
                ApplySettings();
            });

            y -= rowStep;

        }   // ToggleRow()


        private void Update()
        {
            timer += Time.unscaledDeltaTime;

            bool escape = Input.GetKeyDown(KeyCode.Escape);

            if (page == Page.Splash && (timer > SplashSeconds || (timer > 0.5f && Input.anyKeyDown)))
            {
                Show(Page.Menu);
            }
            else if (page == Page.Playing)
            {
                if (escape)
                {
                    Show(Page.Pause);
                }
                else if (Input.GetKeyDown(KeyCode.F1))
                {
                    OpenSettings(Page.Playing);
                }
                else
                {
                    WatchForFoul();
                    WatchForWinner();
                }
            }
            else if (page == Page.ConfirmQuit && escape)
            {
                Show(Page.Menu);
            }
            else if (page == Page.Pause && escape)
            {
                Show(Page.Playing);
            }
            else if (page == Page.Settings && escape)
            {
                Show(settingsReturn);
            }

        }   // Update()


        // Ball in hand is only ever awarded after a foul; potting the cue ball is a scratch.
        private void WatchForFoul()
        {
            bool inHand = game.Rules.BallInHand;

            if (inHand && !wasBallInHand)
            {
                if (game.Table.PottedThisShot.Contains(0))
                {
                    game.Audio.Scratch();
                    Banner("SCRATCH!", new Color(1f, 0.55f, 0.1f));
                }
                else
                {
                    game.Audio.Foul();
                    Banner("FOUL!", new Color(1f, 0.25f, 0.3f));
                }
            }

            wasBallInHand = inHand;

        }   // WatchForFoul()


        private void WatchForWinner()
        {
            int winner = game.Rules.Winner;

            if (winner < 0)
            {
                timer = 0f;

                return;
            }

            if (timer < ResultDelay)
            {
                return;
            }

            if (!rackScored)
            {
                rackScored = true;
                score[winner]++;
                game.Rules.RacksWon[winner] = score[winner];
            }

            bool matchWon = score[winner] >= Mathf.RoundToInt(GameSettings.Get(Setting.RacksToWin));

            // The deciding rack earns both the rack and the match coins.
            rackAward = CoinAward(Setting.RackCoins, Setting.RackCoinsMin, Setting.RackCoinsMax);
            matchAward = matchWon ? CoinAward(Setting.MatchCoins, Setting.MatchCoinsMin, Setting.MatchCoinsMax) : 0;
            coins[winner] += rackAward + matchAward;
            coinsShown = false;

            if (matchWon)
            {
                game.Audio.MatchWin();
            }
            else
            {
                game.Audio.RackWin();
            }

            Show(matchWon ? Page.MatchOver : Page.RackOver);

        }   // WatchForWinner()


        private Transform Window(Transform parent, Vector2 size)
        {
            // Dark backing so text stays readable over the bright background art.
            Image backing = UiKit.Panel(parent, null, new Color(0.02f, 0.05f, 0.1f, 0.85f), UiKit.Center,
                                        Vector2.zero, size - new Vector2(16f, 16f));

            UiKit.Panel(backing.transform, theme.window, new Color(1f, 1f, 1f, 0.6f), UiKit.Center, Vector2.zero, size);
            UiTransition.Play(backing.gameObject, 0.6f, 1f, 0.45f);

            return backing.transform;

        }   // Window()


    }   // class PoolUi

}   // namespace Assets.Scenes.Billiards.Editor
