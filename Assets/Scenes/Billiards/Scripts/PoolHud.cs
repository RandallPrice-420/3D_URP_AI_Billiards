using Assets.Scenes.Billiards.Scripts;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;


namespace Assets.Scenes.Billiards.Editor
{
    // Screen overlay: a panel per player, the aim and turn status, and potted balls.
    public sealed class PoolHud
    {
        public static readonly Color[] PlayerColors =
        {
            new(0.25f, 0.75f, 1.00f),
            new(1.00f, 0.45f, 0.65f)
        };



        private const int IconCount  = 8;    // Seven group balls plus the 8.
        private const int IconPixels = 64;

        // Brightened ball colors for text, for balls 1 to 8.
        private static readonly string[] BallTextColors =
        {
            "#FFE030", "#5C8CFF", "#FF4848", "#C070FF", "#FF9020", "#30E080", "#F06080", "#B0B0B0"
        };

        private readonly Text[]        details = new Text[2];
        private readonly Text[]        racks   = new Text[2];
        private readonly Texture2D[]   faces   = new Texture2D[16];
        private readonly Text          footer;
        private readonly RawImage[,]   icons   = new RawImage[2, IconCount];
        private readonly CanvasGroup[] panels  = new CanvasGroup[2];
        private readonly Text          potted;
        private readonly GameObject    root;
        private readonly Text          status;
        private readonly UiTheme       theme;
        private readonly Text[]        titles  = new Text[2];

        private int  shownState = int.MinValue;



        public PoolHud(Transform parent, Texture2D[] ballTextures, UiTheme theme)
        {
            this.theme = theme;

            for (int i = 1; i < faces.Length; i++)
            {
                faces[i] = BuildFace(ballTextures[i]);
            }

            Canvas canvas = UiKit.NewCanvas(parent, "HUD", 0);
            root          = canvas.gameObject;

            BuildPanel(canvas.transform, 0, new Vector2(0.0f, 1.0f), new Vector2( 20.0f, -20.0f));
            BuildPanel(canvas.transform, 1, new Vector2(1.0f, 1.0f), new Vector2(-20.0f, -20.0f));

            Vector2 top    = new(0.5f, 1.0f);
            Vector2 bottom = new(0.5f, 0.0f);

            UiKit.Panel(canvas.transform,
                        theme.title,
                        new Color(theme.accent.r, theme.accent.g, theme.accent.b, 0.8f),
                        top,
                        new Vector2(  0.0f, -20.0f),
                        new Vector2(900.0f,  90.0f));

            footer = NewText(canvas.transform, 34, bottom, new Vector2(0.0f,  10.0f), new Vector2(1400.0f, 34.0f));
            potted = NewText(canvas.transform, 38, top,    new Vector2(0.0f,-105.0f), new Vector2( 820.0f, 40.0f));
            status = NewText(canvas.transform, 40, top,    new Vector2(0.0f, -25.0f), new Vector2( 820.0f, 80.0f));

            potted.color = UiKit.Gold;
            status.color = UiKit.Cream;
            footer.color = new Color(0.45f, 0.82f, 0.78f);
            potted.horizontalOverflow = HorizontalWrapMode.Overflow;

        }   // PoolHud()



        // A button in the lower right corner of the game screen.
        public void AddButton(string text, System.Action clicked)
        {
            Button button = UiKit.Button(theme, root.transform, text, Vector2.zero, new Vector2(300f, 60f), () =>
            {
                // Deselect, so Space or Enter can't press it again.
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
                clicked();
            });

            Anchor((RectTransform)button.transform, new Vector2(1.0f, 0.0f), new Vector2(-20.0f, 50.0f), new Vector2(300.0f, 60.0f));

        }   // AddButton()


        // aimBall is the ball in line with the cue, or -1. Text is only rebuilt when something changes.
        public void Refresh(PoolRules rules, PoolPhysics table, int aimBall, bool shotRunning, float power,
                            int racksWon0 = 0, int racksWon1 = 0, int racksToWin = 0)
        {
            int state = System.HashCode.Combine(
                        System.HashCode.Combine(rules.Message,
                                                rules.Current,
                                                rules.Winner,
                                                rules.BallInHand,
                                                rules.Group(0)),
                                                rules.Shots(0) + rules.Shots(1),
                                                aimBall,
                                                shotRunning,
                                                Mathf.RoundToInt(power * 100.0f),
                                                table.PottedThisShot.Count,
                                                PottedMask(table));

            if (state == shownState)
            {
                return;
            }

            shownState = state;

            RefreshPanel(rules, table, 0, racksWon0, racksToWin);
            RefreshPanel(rules, table, 1, racksWon1, racksToWin);

            status.text = StatusText(rules, table, aimBall, shotRunning);
            potted.text = PottedText(table);
            footer.text = $"Power:  {Mathf.RoundToInt(power * 100.0f)}%     "
                        +  "Mouse:   aim  |  Hold  left  button  and  pull  down:   power  |  Tab:   view  |  R:   restart  |  Esc:   menu  |  F1:   settings";

        }   // Refresh()


        public void SetVisible(bool visible) => root.SetActive(visible);



        private static void Anchor(RectTransform rect, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            rect.anchoredPosition = offset;
            rect.anchorMax        = anchor;
            rect.anchorMin        = anchor;
            rect.pivot            = anchor;
            rect.sizeDelta        = size;

        }   // Anchor()


        private static Texture2D BuildFace(Texture2D stripes)
        {
            Texture2D face = new(IconPixels, IconPixels) { wrapMode = TextureWrapMode.Clamp };
            float     half = IconPixels * 0.5f;

            for (int y = 0; y < IconPixels; y++)
            {
                for (int x = 0; x < IconPixels; x++)
                {
                    float distance = new Vector2(x + 0.5f - half, y + 0.5f - half).magnitude;

                    Color color = (distance < half * 0.5f)
                                ? Color.white
                                : stripes.GetPixel(0, y * stripes.height / IconPixels);

                    color.a = Mathf.Clamp01(half - distance);
                    face.SetPixel(x, y, color);
                }
            }

            face.Apply();

            return face;

        }   // BuildFace()


        private void BuildPanel(Transform parent, int player, Vector2 anchor, Vector2 offset)
        {
            Image panel    = UiKit.Panel(parent, theme.window, Color.white, anchor, offset, new Vector2(470f, 180f));
            panel.name     = $"Player  {player + 1}";
            panels[player] = panel.gameObject.AddComponent<CanvasGroup>();

            GameObject bar = new("color Bar", typeof(Image));

            bar.transform.SetParent(panel.transform, false);
            bar.GetComponent<Image>().color = PlayerColors[player];

            Anchor((RectTransform)bar.transform, new Vector2(0.5f, 1.0f), Vector2.zero, new Vector2(470f, 6f));

            Vector2 top = new(0.5f, 0.95f);

            details[player]       = NewText(panel.transform, 34, top, new Vector2(0.0f, -44.0f), new Vector2(450.0f, 32.0f));
            racks  [player]       = NewText(panel.transform, 30, top, new Vector2(0.0f, -70.0f), new Vector2(450.0f, 30.0f));
            titles [player]       = NewText(panel.transform, 46, top, new Vector2(0.0f, -10.0f), new Vector2(450.0f, 44.0f));
            details[player].color = UiKit.Gold;
            racks  [player].color = UiKit.Mint;
            titles [player].color = PlayerColors[player];

            panel.gameObject.AddComponent<PanelPulse>().color = PlayerColors[player];

            for (int i = 0; i < IconCount; i++)
            {
                RawImage icon = new GameObject("Ball Icon", typeof(RawImage)).GetComponent<RawImage>();

                icon.transform.SetParent(panel.transform, false);
                Anchor(icon.rectTransform, new Vector2(0.0f, 0.0f), new Vector2(14.0f + i * 56.0f, 22.0f), new Vector2(48.0f, 48.0f));

                Text number  = NewText(icon.transform, 28, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(48.0f, 48.0f));
                number.color = Color.black;

                icons[player, i] = icon;
            }

        }   // BuildPanel()


        private Text NewText(Transform parent, int fontSize, Vector2 anchor, Vector2 offset, Vector2 area)
        {
            Text text = new GameObject("Text", typeof(Text)).GetComponent<Text>();

            text.transform.SetParent(parent, false);
            text.alignment        = TextAnchor.MiddleCenter;
            text.font             = theme.font;
            text.fontSize         = fontSize;
            text.raycastTarget    = false;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            Anchor(text.rectTransform, anchor, offset, area);

            return text;

        }   // NewText()


        private static int PottedMask(PoolPhysics table)
        {
            int mask = 0;

            foreach (Ball ball in table.Balls)
            {
                if (ball.Potted)
                {
                    mask |= 1 << ball.Number;
                }
            }

            return mask;

        }   // PottedMask()


        // Balls potted this shot, in number order: cue (0), solids, the 8, then stripes.
        private static string PottedText(PoolPhysics table)
        {
            if (table.PottedThisShot.Count == 0)
            {
                return string.Empty;
            }

            List<int> sorted = new(table.PottedThisShot);
            sorted.Sort();

            StringBuilder text  = new("Potted:");
            string        shown = null;

            foreach (int number in sorted)
            {
                string group = (number == 0) ? "<color=#FFFFFF>CUE</color>"
                             : (number <  8) ? "<color=#FFB020>SOLIDS</color>"
                             : (number == 8) ? "<color=#D0D0D0>EIGHT</color>"
                             :                 "<color=#5CFFB0>STRIPES</color>";

                if (group != shown)
                {
                    text.Append((shown == null) ? "   " : "   <color=#7090C0>|</color>   ").Append(group);
                    shown = group;
                }

                if (number > 0)
                {
                    string color = BallTextColors[(number <= 8) ? number - 1 : number - 9];
                    text.Append($"  <color={color}>{number}</color>");
                }
            }

            return text.ToString();

        }   // PottedText()


        private void RefreshPanel(PoolRules rules, PoolPhysics table, int player, int racksWon, int racksToWin)
        {
            int  group  = rules.Group(player);
            int  left   = rules.Remaining(table, player);
            bool active = (rules.Winner < 0)
                        ? (rules.Current == player)
                        : (rules.Winner  == player);

            panels [player].alpha = (active) ? 1.0f : 0.5f;
            panels [player].GetComponent<PanelPulse>().enabled = active;
            titles [player].text  = $"PLAYER  {player + 1}   -   {rules.GroupName(player)}";

            // What is left to pot is dropped once the rack is over.
            string remaining      = (rules.Winner >= 0) ? ""
                                  : (group == 0)        ? "Open  table     "
                                  : (left  == 0)        ? "On  the  8  ball     "
                                  : $"{left}  to  pot,  then  the  8     ";

            details[player].text  = $"{remaining}  Shots:  {rules.Shots(player)}";
            racks  [player].text  = $"Racks:  {racksWon}  of  {racksToWin}";

            for (int i = 0; i < IconCount; i++)
            {
                RawImage icon = icons[player, i];
                icon.gameObject.SetActive(group != 0);

                if (group == 0)
                {
                    continue;
                }

                int number = (i == IconCount - 1) ? 8
                           : (group == 1) ? i + 1 : i + 9;

                icon.texture = faces[number];
                icon.color   = table.Balls[number].Potted
                             ? new Color(1.0f, 1.0f, 1.0f, 0.15f)
                             : Color.white;

                icon.GetComponentInChildren<Text>().text = number.ToString();
            }

        }   // RefreshPanel()


        private static string StatusText(PoolRules rules, PoolPhysics table, int aimBall, bool shotRunning)
        {
            if (rules.Winner >= 0 || rules.BallInHand)
            {
                return rules.Message;
            }

            int    player = rules.Current;
            int    group  = rules.Group(player);
            string who    = $"Player  {player + 1}     -     {rules.GroupName(player)}     -     ";

            if (shotRunning)
            {
                return who + " shot  in  progress";
            }

            if (aimBall < 0)
            {
                return $"{who}No  ball  in  line\n{rules.Message}";
            }

            bool onEight = (group != 0) && (rules.Remaining(table, player) == 0);
            bool foul    = onEight    ? aimBall != 8
                         : group != 0 ? PoolRules.GroupOf(aimBall) != group
                         : aimBall == 8 && !rules.Break;

            string aim = (onEight && aimBall == 8) ? "Shooting  the  8  ball  to  win!"
                       : $"Aiming  at  {aimBall}  ball{(foul ? "  (foul!)" : "")}";

            return $"{who}{aim}\n{rules.Message}";

        }   // StatusText()


    }   // class PoolHud

}   // namespace Assets.Scenes.Billiards.Scripts 

