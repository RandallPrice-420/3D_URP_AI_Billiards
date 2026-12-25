using System;
using UnityEngine;
using UnityEngine.UI;


namespace Billiards
{
    // Builds styled uGUI elements from a theme.
    public static class UiKit
    {
        public static readonly Vector2 Center = new(0.5f, 0.5f);



        public static Canvas NewCanvas(Transform parent, string name, int order)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);

            Canvas canvas       = go.GetComponent<Canvas>();
            canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;

            CanvasScaler scaler        = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight  = 0.5f;

            return canvas;

        }   // NewCanvas()


        // A full-screen layer that blocks clicks to whatever is behind it.
        public static GameObject Screen(Transform parent, string name, Sprite sprite, Color colour)
        {
            var go = new GameObject(name, typeof(Image), typeof(CanvasGroup));
            go.transform.SetParent(parent, false);

            Image image  = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color  = colour;

            RectTransform rect = image.rectTransform;
            rect.anchorMin     = Vector2.zero;
            rect.anchorMax     = Vector2.one;
            rect.offsetMin     = Vector2.zero;
            rect.offsetMax     = Vector2.zero;

            return go;

        }   // Screen()


        public static Image Panel(Transform parent, Sprite sprite, Color colour, Vector2 anchor, Vector2 position, Vector2 size)
        {
            Image image = new GameObject("Panel", typeof(Image)).GetComponent<Image>();

            image.transform.SetParent(parent, false);
            image.sprite                  = sprite;
            image.color                   = colour;
            image.type                    = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 2f;
            Place(image.rectTransform, anchor, position, size);

            return image;

        }   // Panel()


        public static Text Label(UiTheme theme, Transform parent, string text, int fontSize, Vector2 position, Vector2 size,
                                 TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            Text label = new GameObject("Label", typeof(Text)).GetComponent<Text>();

            label.transform.SetParent(parent, false);
            label.font               = theme.font;
            label.fontSize           = fontSize;
            label.alignment          = alignment;
            label.text               = text;
            label.color              = Color.white;
            label.raycastTarget      = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow   = VerticalWrapMode.Overflow;
            Place(label.rectTransform, Center, position, size);

            return label;

        }   // Label()


        public static void Title(UiTheme theme, Transform parent, string text, Vector2 position, float width)
        {
            Image image = Panel(parent, theme.title, theme.accent, Center, position, new Vector2(width, 90f));
            Label(theme, image.transform, text, 50, Vector2.zero, new Vector2(width, 90f));

        }   // Title()


        public static Button Button(UiTheme theme, Transform parent, string text, Vector2 position, Vector2 size, Action clicked)
        {
            Image image  = Panel(parent, theme.button, theme.accent, Center, position, size);
            var   button = image.gameObject.AddComponent<Button>();

            ColorBlock colours       = button.colors;
            colours.normalColor      = new Color(0.82f, 0.82f, 0.82f);
            colours.highlightedColor = Color.white;
            colours.pressedColor     = new Color(0.55f, 0.55f, 0.55f);
            colours.selectedColor    = colours.normalColor;
            button.colors            = colours;
            button.onClick.AddListener(() => clicked());

            Label(theme, image.transform, text, Mathf.RoundToInt(size.y * 0.48f), Vector2.zero, size);

            return button;

        }   // Button()


        public static Slider Slider(UiTheme theme, Transform parent, Vector2 position, float width, float min, float max, float value)
        {
            var root = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
            root.transform.SetParent(parent, false);
            Place((RectTransform)root.transform, Center, position, new Vector2(width, 30f));

            Panel(root.transform, theme.generic, new Color(1f, 1f, 1f, 0.2f), Center, Vector2.zero, new Vector2(width, 14f));

            Image handle = Panel(root.transform, theme.generic, Color.white, Center, Vector2.zero, new Vector2(30f, 0f));

            Slider slider        = root.GetComponent<Slider>();
            slider.handleRect    = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.minValue      = min;
            slider.maxValue      = max;
            slider.value         = value;

            // The handle stretches to the slider's height and keeps its own width.
            handle.rectTransform.sizeDelta = new Vector2(30f, 0f);

            return slider;

        }   // Slider()


        public static Toggle Toggle(UiTheme theme, Transform parent, Vector2 position, bool value)
        {
            Image box    = Panel(parent, theme.generic, Color.white, Center, position, new Vector2(40f, 40f));
            Image check  = Panel(box.transform, theme.generic, theme.accent, Center, Vector2.zero, new Vector2(24f, 24f));
            var   toggle = box.gameObject.AddComponent<Toggle>();

            toggle.targetGraphic = box;
            toggle.graphic       = check;
            toggle.isOn          = !value;    // Forces the checkmark to match the value.
            toggle.isOn          = value;

            return toggle;

        }   // Toggle()


        public static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin        = anchor;
            rect.anchorMax        = anchor;
            rect.pivot            = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta        = size;

        }   // Place()


    }   // class UiKit

}   // namespace Billiards
