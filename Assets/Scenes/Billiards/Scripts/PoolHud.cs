using System.Text;
using UnityEngine;
using UnityEngine.UI;


namespace Billiards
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

        private readonly Text[]        details = new Text[2];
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

            BuildPanel(canvas.transform, 0, new Vector2(0f, 1f), new Vector2( 20f, -20f));
            BuildPanel(canvas.transform, 1, new Vector2(1f, 1f), new Vector2(-20f, -20f));

            Vector2 top    = new(0.5f, 1f);
            Vector2 bottom = new(0.5f, 0f);

            UiKit.Panel(canvas.transform,
                        theme.title,
                        new Color(theme.accent.r, theme.accent.g, theme.accent.b, 0.8f),
                        top,
                        new Vector2(0f, -20f),
                        new Vector2(900f, 90f));

            status = NewText(canvas.transform, 40, top,    new Vector2(0f, -25f), new Vector2( 820f,  80f));
            potted = NewText(canvas.transform, 38, top,    new Vector2(0f,-105f), new Vector2( 820f,  40f));
            footer = NewText(canvas.transform, 34, bottom, new Vector2(0f,  10f), new Vector2(1400f,  34f));

            potted.color = UiKit.Gold;
            status.color = UiKit.Cream;
            footer.color = new Color(0.45f, 0.82f, 0.78f);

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

            Anchor((RectTransform)button.transform, new Vector2(1f, 0f), new Vector2(-20f, 50f), new Vector2(300f, 60f));

        }   // AddButton()


        // aimBall is the ball in line with the cue, or -1. Text is only rebuilt when something changes.
        public void Refresh(PoolRules rules, PoolPhysics table, int aimBall, bool shotRunning, float power)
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
                                                Mathf.RoundToInt(power * 100f),
                                                table.PottedThisShot.Count,
                                                PottedMask(table));

            if (state == shownState)
            {
                return;
            }

            shownState = state;

            for (int player = 0; player < 2; player++)
            {
                RefreshPanel(rules, table, player);
            }

            status.text = StatusText(rules, table, aimBall, shotRunning);
            potted.text = PottedText(table);
            footer.text = $"Power:  {Mathf.RoundToInt(power * 100f)}%     "
                        +  "Mouse:  aim | Hold left button and pull down:  power | Tab:  view | R:  restart | Esc:  menu | F1:  settings";

        }   // Refresh()


        public void SetVisible(bool visible) => root.SetActive(visible);



        private static void Anchor(RectTransform rect, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            rect.anchorMin        = anchor;
            rect.anchorMax        = anchor;
            rect.anchoredPosition = offset;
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
            Image panel    = UiKit.Panel(parent, theme.window, Color.white, anchor, offset, new Vector2(470f, 150f));
            panel.name     = $"Player {player + 1}";
            panels[player] = panel.gameObject.AddComponent<CanvasGroup>();

            var bar = new GameObject("Colour Bar", typeof(Image));

            bar.transform.SetParent(panel.transform, false);
            bar.GetComponent<Image>().color = PlayerColors[player];

            Anchor((RectTransform)bar.transform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(470f, 6f));

            Vector2 top = new(0.5f, 1f);

            titles [player]       = NewText(panel.transform, 46, top, new Vector2(0f, -10f), new Vector2(450f, 44f));
            details[player]       = NewText(panel.transform, 34, top, new Vector2(0f, -54f), new Vector2(450f, 32f));
            titles [player].color = PlayerColors[player];
            details[player].color = UiKit.Gold;

            panel.gameObject.AddComponent<PanelPulse>().colour = PlayerColors[player];

            for (int i = 0; i < IconCount; i++)
            {
                RawImage icon = new GameObject("Ball Icon", typeof(RawImage)).GetComponent<RawImage>();

                icon.transform.SetParent(panel.transform, false);
                Anchor(icon.rectTransform, new Vector2(0f, 0f), new Vector2(14f + i * 56f, 12f), new Vector2(48f, 48f));

                Text number  = NewText(icon.transform, 28, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(48f, 48f));
                number.color = Color.black;

                icons[player, i] = icon;
            }

        }   // BuildPanel()


        private Text NewText(Transform parent, int size, Vector2 anchor, Vector2 offset, Vector2 area)
        {
            Text text = new GameObject("Text", typeof(Text)).GetComponent<Text>();

            text.transform.SetParent(parent, false);
            text.alignment        = TextAnchor.MiddleCenter;
            text.font             = theme.font;
            text.fontSize         = size;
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


        private static string PottedText(PoolPhysics table)
        {
            if (table.PottedThisShot.Count == 0)
            {
                return string.Empty;
            }

            StringBuilder text = new("Potted: ");

            foreach (int number in table.PottedThisShot)
            {
                text.Append((number == 0) ? "   Cue  ball" : $"  {number}  ball");
            }

            return text.ToString();

        }   // PottedText()


        private void RefreshPanel(PoolRules rules, PoolPhysics table, int player)
        {
            int  group  = rules.Group(player);
            int  left   = rules.Remaining(table, player);
            bool active = (rules.Winner < 0) ? rules.Current == player : rules.Winner == player;

            panels [player].alpha = active ? 1f : 0.5f;
            panels [player].GetComponent<PanelPulse>().enabled = active;
            titles [player].text  = $"{(active ? ">   " : "")}PLAYER  {player + 1}   -   {rules.GroupName(player)}";

            // What is left to pot is dropped once the rack is over.
            string remaining      = (rules.Winner >= 0) ? ""
                                  : (group == 0) ? "Open  table     "
                                  : (left  == 0) ? "On  the  8  ball     "
                                  : $"{left}  to  pot,  then  the  8     ";

            details[player].text  = $"{remaining}  Shots:  {rules.Shots(player)}";

            for (int i = 0; i < IconCount; i++)
            {
                RawImage icon = icons[player, i];
                icon.gameObject.SetActive(group != 0);

                if (group == 0)
                {
                    continue;
                }

                int number = (i == IconCount - 1) ? 8 : (group == 1) ? i + 1 : i + 9;

                icon.texture = faces[number];
                icon.color   = table.Balls[number].Potted ? new Color(1f, 1f, 1f, 0.15f) : Color.white;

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

}   // namespace Billiards 

