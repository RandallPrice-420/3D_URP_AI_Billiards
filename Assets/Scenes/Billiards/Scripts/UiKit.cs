using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


namespace Assets.Scenes.Billiards.Scripts
{
    // Builds styled uGUI elements from a theme.
    public static class UiKit
    {

        public static readonly Vector2 Center = new(0.5f, 0.5f);

        // Text palette.
        public static readonly Color Gold  = new(1.00f, 0.82f, 0.25f);
        public static readonly Color Sky   = new(0.55f, 0.88f, 1.00f);
        public static readonly Color Mint  = new(0.55f, 1.00f, 0.72f);
        public static readonly Color Cream = new(1.00f, 0.94f, 0.72f);


        public static Canvas NewCanvas(Transform parent, string name, int order)
        {
            GameObject go = new(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);

            Canvas canvas       = go.GetComponent<Canvas>();
            canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;

            CanvasScaler scaler        = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            return canvas;

        }   // NewCanvas()


        // A full-screen layer that blocks clicks to whatever is behind it.
        public static GameObject Screen(Transform parent, string name, Sprite sprite, Color color)
        {
            GameObject go = new(name, typeof(Image), typeof(CanvasGroup));
            go.transform.SetParent(parent, false);

            Image image  = go.GetComponent<Image>();
            image.color  = color;
            image.sprite = sprite;

            RectTransform rect = image.rectTransform;
            rect.anchorMax     = Vector2.one;
            rect.anchorMin     = Vector2.zero;
            rect.offsetMax     = Vector2.zero;
            rect.offsetMin     = Vector2.zero;

            return go;

        }   // Screen()


        public static Image Panel(Transform parent, Sprite sprite, Color color, Vector2 anchor, Vector2 position, Vector2 size)
        {
            Image image = new GameObject("Panel", typeof(Image)).GetComponent<Image>();
            image.color                   = color;
            image.sprite                  = sprite;
            image.type                    = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 2f;
            image.transform.SetParent(parent, false);

            Place(image.rectTransform, anchor, position, size);

            return image;

        }   // Panel()


        public static Text Label(UiTheme theme, Transform parent, string text, int fontSize, Vector2 position, Vector2 size,
                                 TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            Text label = new GameObject("Label", typeof(Text)).GetComponent<Text>();

            label.transform.SetParent(parent, false);
            label.alignment          = alignment;
            label.color              = Sky;
            label.font               = theme.font;
            label.fontSize           = fontSize;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.raycastTarget      = false;
            label.text               = text;
            label.verticalOverflow   = VerticalWrapMode.Overflow;
            Place(label.rectTransform, Center, position, size);

            return label;

        }   // Label()


        public static void Title(UiTheme theme, Transform parent, string text, Vector2 position, float width)
        {
            Image image = Panel(parent, theme.title,     theme.accent, Center, position,     new Vector2(width, 90.0f));
            Text  label = Label(theme,  image.transform, text,         50,     Vector2.zero, new Vector2(width, 90.0f));

            label.color = Gold;

            Outline outline        = label.gameObject.AddComponent<Outline>();
            outline.effectColor    = new Color(0.55f, 0.2f, 0.0f, 0.9f);
            outline.effectDistance = new Vector2(2.0f, -2.0f);

        }   // Title()


        public static Button Button(UiTheme theme, Transform parent, string text, Vector2 position, Vector2 size, Action clicked)
        {
            Image  image  = Panel(parent, theme.button, Buttoncolor(theme, text), Center, position, size);
            Button button = image.gameObject.AddComponent<Button>();

            ColorBlock colors       = button.colors;
            colors.highlightedColor = Color.white;
            colors.normalColor      = new Color(0.82f, 0.82f, 0.82f);
            colors.pressedColor     = new Color(0.55f, 0.55f, 0.55f);
            colors.selectedColor    = colors.normalColor;
            button.colors           = colors;
            button.onClick.AddListener(() => clicked());

            image.gameObject.AddComponent<ButtonFx>();

            Text caption  = Label(theme, image.transform, text, Mathf.RoundToInt(size.y * 0.48f), Vector2.zero, size);
            caption.color = Cream;
            caption.gameObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.8f);

            return button;

        }   // Button()


        // Buttons are color coded by what they do.
        private static Color Buttoncolor(UiTheme theme, string text)
        {
            if (text.StartsWith("PLAY") || text.StartsWith("NEXT") || text == "RESUME")
            {
                return new Color(0.1f, 0.85f, 0.35f);
            }

            if (text.StartsWith("SETTINGS"))
            {
                return new Color(0.65f, 0.35f, 1.0f);
            }

            if (text == "QUIT" || text == "MAIN MENU")
            {
                return new Color(1.0f, 0.28f, 0.3f);
            }

            return (text == "RESTART RACK") ? new Color(1f, 0.55f, 0.1f) : theme.accent;

        }   // Buttoncolor()


        public static Slider Slider(UiTheme theme, Transform parent, Vector2 position, float width, float min, float max, float value)
        {
            GameObject root = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
            root.transform.SetParent(parent, false);
            Place((RectTransform)root.transform, Center, position, new Vector2(width, 30.0f));

            Panel(root.transform, theme.generic, new Color(1.0f, 1.0f, 1.0f, 0.2f), Center, Vector2.zero, new Vector2(width, 14.0f));

            Image handle = Panel(root.transform, theme.generic, Color.white, Center, Vector2.zero, new Vector2(30.0f, 0.0f));

            Slider slider        = root.GetComponent<Slider>();
            slider.handleRect    = handle.rectTransform;
            slider.minValue      = min;
            slider.maxValue      = max;
            slider.targetGraphic = handle;
            slider.value         = value;

            // The handle stretches to the slider's height and keeps its own width.
            handle.rectTransform.sizeDelta = new Vector2(30.0f, 0.0f);

            return slider;

        }   // Slider()


        public static Toggle Toggle(UiTheme theme, Transform parent, Vector2 position, bool value)
        {
            Image  box    = Panel(parent, theme.generic, Color.white, Center, position, new Vector2(40.0f, 40.0f));
            Image  check  = Panel(box.transform, null, theme.accent, Center, Vector2.zero, new Vector2(26.0f, 26.0f));
            Toggle toggle = box.gameObject.AddComponent<Toggle>();

            toggle.targetGraphic = box;
            toggle.graphic       = check;
            toggle.isOn          = !value;    // Forces the checkmark to match the value.
            toggle.isOn          = value;

            return toggle;

        }   // Toggle()


        public static Dropdown Dropdown(UiTheme theme, Transform parent, Vector2 position, Vector2 size, List<string> options, int initialIndex, UnityAction<int> onValueChanged)
        {
            GameObject go = new GameObject("Dropdown", typeof(RectTransform), typeof(CanvasGroup), typeof(Dropdown));
            go.transform.SetParent(parent, false);
            Dropdown dropdown = go.GetComponent<Dropdown>();

            dropdown.options = new List<Dropdown.OptionData>();
            foreach (string option in options)
            {
                dropdown.options.Add(new Dropdown.OptionData { text = option });
            }

            RectTransform rectTransform    = (RectTransform)dropdown.GetComponent<Transform>();    
            rectTransform.sizeDelta        = size;
            rectTransform.anchoredPosition = position;

            // Add a label above the dropdown
            Text label = Label(theme, go.transform, "", 30, Vector2.zero, size);
            label.alignment = TextAnchor.UpperCenter;

            // Handle value changed
            dropdown.onValueChanged.AddListener(onValueChanged);

            return dropdown;

        }   // Dropdown()


        public static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin        = anchor;
            rect.anchorMax        = anchor;
            rect.anchoredPosition = position;
            rect.pivot            = anchor;
            rect.sizeDelta        = size;

        }   // Place()


    }   // class UiKit

}   // namespace Assets.Scenes.Billiards.Scripts