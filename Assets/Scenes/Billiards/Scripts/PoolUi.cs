using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace Billiards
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
            MatchOver
        }

        private static readonly string[] Tabs = { "AUDIO", "DISPLAY", "PHYSICS", "GAME", "TABLE" };

        private const float ResultDelay   = 1.5f;
        private const float SplashSeconds = 3.5f;

        private readonly int[]  score       = new int[2];
        private readonly Text[] tabCaptions = new Text[5];

        private bool          wasBallInHand;
        private int           breaker;
        private Transform     canvas;
        private PoolGame      game;
        private Page          page;
        private bool          rackScored;
        private RectTransform rows;
        private GameObject    screen;
        private Page          settingsReturn;
        private int           tab;
        private UiTheme       theme;
        private float         timer;



        private void ApplySettings()
        {
            GameSettings.ApplyDisplay();
            game.Audio.ApplyVolumes();
            game.ApplySettings();

            PoolTableLook look = GetComponent<PoolTableLook>();

            if (look != null)
            {
                look.Apply();
            }

        }   // ApplySettings()


        private void Button(Transform parent, string text, Vector2 position, Vector2 size, Action clicked)
        {
            UiKit.Button(theme, parent, text, position, size, () =>
            {
                game.Audio.Button();
                clicked();
            });

        }   // Button()


        private void BuildMatchOver()
        {
            Transform root   = NewScreen(true);
            int       winner = game.Rules.Winner;

            UiKit.Title(theme, root, $"PLAYER {winner + 1} WINS!", new Vector2(0f, 300f), 1000f);

            Transform window = Window(root, new Vector2(900f, 500f));
            screen.AddComponent<UiConfetti>();

            Text result  = UiKit.Label(theme, window, "VICTORY", 80, new Vector2(0f, 130f), new Vector2(700f, 100f));
            result.color = PoolHud.PlayerColors[winner];

            UiKit.Label(theme, window, $"Player {2 - winner}:  Better luck next time", 34, new Vector2(0f, 40f), new Vector2(800f, 50f));
            UiKit.Label(theme, window, $"Final Score   {score[0]}  -  {score[1]}", 44, new Vector2(0f, -40f), new Vector2(800f, 60f));

            Button(window, "PLAY AGAIN", new Vector2(-280f, -150f), new Vector2(260f, 85f), NewMatch);
            Button(window, "SETTINGS",   new Vector2(   0f, -150f), new Vector2(260f, 85f), () => OpenSettings(Page.MatchOver));
            Button(window, "MAIN MENU",  new Vector2( 280f, -150f), new Vector2(260f, 85f), () => Show(Page.Menu));

        }   // BuildMatchOver()


        private void BuildMenu()
        {
            Transform root = NewScreen(true);

            UiKit.Title(theme, root, "BILLIARDS", new Vector2(0f, 300f), 800f);

            Transform window = Window(root, new Vector2(640f, 500f));
            Vector2   size   = new(380f, 90f);

            Button(window, "PLAY",     new Vector2(0f,  120f), size, NewMatch);
            Button(window, "SETTINGS", new Vector2(0f,    0f), size, () => OpenSettings(Page.Menu));
            Button(window, "QUIT",     new Vector2(0f, -120f), size, Quit);

        }   // BuildMenu()


        private void BuildPause()
        {
            Transform window = Window(NewScreen(false), new Vector2(640f, 660f));
            Vector2   size   = new(400f, 85f);

            UiKit.Title(theme, window, "PAUSED", new Vector2(0f, 240f), 500f);

            Button(window, "RESUME",       new Vector2(0f,  110f), size, () => Show(Page.Playing));
            Button(window, "RESTART RACK", new Vector2(0f,    5f), size, NewRack);
            Button(window, "SETTINGS",     new Vector2(0f, -100f), size, () => OpenSettings(Page.Pause));
            Button(window, "MAIN MENU",    new Vector2(0f, -205f), size, () => Show(Page.Menu));

        }   // BuildPause()


        private void BuildRackOver()
        {
            Transform window = Window(NewScreen(false), new Vector2(1000f, 620f));
            int       winner = game.Rules.Winner;

            UiKit.Title(theme, window, $"PLAYER {winner + 1} WINS THE RACK", new Vector2(0f, 200f), 900f);
            UiKit.Label(theme, window, $"Player {2 - winner} loses this one", 36, new Vector2(0f, 80f), new Vector2(800f, 50f));
            UiKit.Label(theme, window, game.Rules.Message, 28, new Vector2(0f, 20f), new Vector2(800f, 50f));
            UiKit.Label(theme, window, $"{score[0]}  -  {score[1]}", 72, new Vector2(0f, -70f), new Vector2(600f, 90f))
                 .color = UiKit.Gold;
            screen.AddComponent<UiConfetti>();

            Button(window, "NEXT RACK", new Vector2(-290f, -200f), new Vector2(270f, 85f), () =>
            {
                breaker = 1 - breaker;
                NewRack();
            });

            Button(window, "SETTINGS",  new Vector2(   0f, -200f), new Vector2(270f, 85f), () => OpenSettings(Page.RackOver));
            Button(window, "MAIN MENU", new Vector2( 290f, -200f), new Vector2(270f, 85f), () => Show(Page.Menu));

        }   // BuildRackOver()


        private void BuildRows()
        {
            foreach (Transform child in rows)
            {
                Destroy(child.gameObject);
            }

            float y = 165f;

            UiTransition.Play(rows.gameObject, 0.85f, 1f, 0.25f);

            for (int i = 0; i < tabCaptions.Length; i++)
            {
                tabCaptions[i].color = (i == tab) ? UiKit.Gold : UiKit.Cream;
            }

            switch (tab)
            {
                case 0:
                    SliderRow(ref y, "Master volume",  Setting.MasterVolume,  0f, 1f, v => $"{v:P0}");
                    SliderRow(ref y, "Effects volume", Setting.EffectsVolume, 0f, 1f, v => $"{v:P0}");
                    ToggleRow(ref y, "Music",          Setting.Music);
                    SliderRow(ref y, "Music volume",   Setting.MusicVolume,   0f, 1f, v => $"{v:P0}");
                    StepRow  (ref y, "Music track",    Setting.MusicTrack,    0, theme.tracks.Length,
                              v => v == 0 ? "Random" : theme.tracks[v - 1].name.Replace('_', ' '));
                    break;

                case 1:
                    ToggleRow(ref y, "Full screen",       Setting.Fullscreen);
                    ToggleRow(ref y, "VSync",             Setting.VSync);
                    StepRow  (ref y, "Graphics quality",  Setting.Quality, 0, QualitySettings.names.Length - 1,
                              v => QualitySettings.names[v]);
                    ToggleRow(ref y, "Start in top view", Setting.TopDownStart);
                    break;

                case 2:
                    SliderRow(ref y, "Ball speed",      Setting.BallSpeed,  0.5f,  1.5f, v => $"{v:F2}x");
                    SliderRow(ref y, "Cue stick power", Setting.CuePower,    40f,  110f, v => $"{v / 75f:P0}");
                    SliderRow(ref y, "Ball bounciness", Setting.BallBounce, 0.7f,    1f, v => $"{v:F2}");
                    SliderRow(ref y, "Rail bounciness", Setting.RailBounce, 0.5f, 0.95f, v => $"{v:F2}");
                    SliderRow(ref y, "Cloth friction",  Setting.Friction,     1f,    5f, v => $"{v:F1}");
                    break;

                case 4:
                    BuildTableRows(ref y);
                    break;

                default:
                    StepRow  (ref y, "Racks to win",    Setting.RacksToWin, 1, 5, v => v.ToString());
                    ToggleRow(ref y, "Aim line",        Setting.AimLine);
                    ToggleRow(ref y, "Target line",     Setting.TargetLine);
                    StepRow  (ref y, "Cushion bounces", Setting.AimBounces, 0, 4, v => v.ToString());
                    ToggleRow(ref y, "Target rings",    Setting.TargetRings);
                    SliderRow(ref y, "Aim sensitivity", Setting.AimSensitivity, 0.5f, 4f, v => $"{v:F1}");
                    break;
            }

        }   // BuildRows()


        // Felt colour and table style pickers, with a preview since the menu hides the table.
        private void BuildTableRows(ref float y)
        {
            PoolTableLook look = GetComponent<PoolTableLook>();

            if (look == null)
            {
                RowLabel(y, "Run Tools > Billiards > Refresh Table Options");

                return;
            }

            var preview = new GameObject("Preview", typeof(RawImage)).GetComponent<RawImage>();
            var swatch  = UiKit.Panel(rows, null, Color.clear, UiKit.Center, new Vector2(390f, 165f), new Vector2(60f, 60f));

            preview.transform.SetParent(rows, false);
            preview.raycastTarget = false;
            UiKit.Place(preview.rectTransform, UiKit.Center, new Vector2(0f, -120f), new Vector2(520f, 290f));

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
            StepRow(ref y, "Table style", Setting.TableStyle, 0, look.skins.Length,      StyleName);

        }   // BuildTableRows()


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

            UiKit.Title(theme, root, "BILLIARDS", new Vector2(0f, 90f), 900f);
            UiKit.Label(theme, root, "8-BALL  -  TWO PLAYERS", 40, new Vector2(0f, -30f), new Vector2(900f, 60f));
            UiKit.Label(theme, root, "Press  any  key", 32, new Vector2(0f, -320f), new Vector2(600f, 50f));

        }   // BuildSplash()


        private void NewMatch()
        {
            breaker  = 0;
            score[0] = 0;
            score[1] = 0;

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


        private void RowLabel(float y, string text) =>
            UiKit.Label(theme, rows, text, 34, new Vector2(-270f, y), new Vector2(420f, 50f), TextAnchor.MiddleLeft)
                 .color = UiKit.Mint;


        private void Show(Page next)
        {
            page  = next;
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

            game.SetPlaying   (next == Page.Playing);
            game.SetHudVisible(next == Page.Playing || next == Page.Pause || next == Page.RackOver);

            switch (next)
            {
                case Page.MatchOver: BuildMatchOver(); break;
                case Page.Menu:      BuildMenu();      break;
                case Page.Pause:     BuildPause();     break;
                case Page.RackOver:  BuildRackOver();  break;
                case Page.Settings:  BuildSettings();  break;
                case Page.Splash:    BuildSplash();    break;
            }

            if (screen != null)
            {
                UiTransition.Play(screen, 1.12f, 1f, 0.35f);
            }

        }   // Show()


        private void SliderRow(ref float y, string name, Setting setting, float min, float max, Func<float, string> format)
        {
            RowLabel(y, name);

            Slider slider = UiKit.Slider(theme, rows, new Vector2(100f, y), 340f, min, max, GameSettings.Get(setting));
            Text   value  = UiKit.Label (theme, rows, format(slider.value), 30, new Vector2(390f, y), new Vector2(180f, 50f));
            value.color   = UiKit.Gold;

            slider.onValueChanged.AddListener(v =>
            {
                value.text = format(v);
                GameSettings.Set(setting, v);
                ApplySettings();
            });

            y -= 75f;

        }   // SliderRow()


        private void Start()
        {
            game  = GetComponent<PoolGame>();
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

            int  current = Mathf.Clamp(Mathf.RoundToInt(GameSettings.Get(setting)), min, max);
            Text value   = UiKit.Label(theme, rows, format(current), 30, new Vector2(150f, y), new Vector2(260f, 50f));
            value.color = UiKit.Gold;

            // Long names, such as music tracks, shrink to fit.
            value.horizontalOverflow   = HorizontalWrapMode.Wrap;
            value.verticalOverflow     = VerticalWrapMode.Truncate;
            value.resizeTextForBestFit = true;
            value.resizeTextMaxSize    = 30;
            value.resizeTextMinSize    = 16;

            void Step(int delta)
            {
                current    = Mathf.Clamp(current + delta, min, max);
                value.text = format(current);
                GameSettings.Set(setting, current);
                ApplySettings();
            }

            Button(rows, "<", new Vector2(-20f, y), new Vector2(70f, 60f), () => Step(-1));
            Button(rows, ">", new Vector2(320f, y), new Vector2(70f, 60f), () => Step( 1));

            y -= 75f;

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

            y -= 75f;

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


        private void Banner(string text, Color colour)
        {
            Text label  = UiKit.Label(theme, canvas, text, 140, Vector2.zero, new Vector2(1200f, 200f));
            label.color = colour;

            label.gameObject.AddComponent<Outline>().effectDistance = new Vector2(4f, -4f);
            label.gameObject.AddComponent<UiBanner>();

        }   // Banner()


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
            }

            bool matchWon = score[winner] >= Mathf.RoundToInt(GameSettings.Get(Setting.RacksToWin));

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

}   // namespace Billiards
