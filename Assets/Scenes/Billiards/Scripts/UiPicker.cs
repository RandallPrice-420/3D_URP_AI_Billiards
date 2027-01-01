using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace Billiards
{
    // A themed picker that opens a scrollable list of options when clicked.
    public sealed class UiPicker : MonoBehaviour, IPointerClickHandler
    {
        private readonly List<string> options = new List<string>();

        private Scrollbar        bar;
        private Text             caption;
        private UnityAction<int> onChanged;
        private bool             open;
        private GameObject       popup;
        private RectTransform    popupRect;
        private RectTransform    rootRect;
        private int              selected;



        private void Awake()
        {
            caption = GetComponent<Text>();

        }   // Awake()


        public static UiPicker Create(UiTheme theme, Transform parent, Vector2 position, Vector2 size,
                                      List<string> options, int initialIndex, UnityAction<int> onChanged)
        {
            GameObject go = new GameObject("Picker", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            UiKit.Place((RectTransform)go.transform, UiKit.Center, position, size);

            UiPicker picker = go.AddComponent<UiPicker>();
            picker.Build(theme, options, initialIndex, onChanged, size);

            return picker;

        }


        private void Build(UiTheme theme, List<string> options, int initialIndex, UnityAction<int> onChanged, Vector2 size)
        {
            this.options.Clear();
            this.options.AddRange(options);
            this.onChanged = onChanged;
            selected = Mathf.Clamp(initialIndex, 0, this.options.Count - 1);

            rootRect = (RectTransform)transform;

            Image panel = UiKit.Panel(rootRect.transform, theme.generic, new Color(0.12f, 0.16f, 0.22f, 0.95f), UiKit.Center, Vector2.zero, size);

            Outline outline        = gameObject.AddComponent<Outline>();
            outline.effectColor    = theme.accent;
            outline.effectDistance = new Vector2(2f, -2f);

            ////caption = UiKit.Label(theme, transform, this.options[selected], 30, TextAnchor.MiddleLeft);
            ////caption.color = UiKit.Cream;

            UiKit.Label(theme, transform, "v", 24, new Vector2(size.x * 0.5f - 34f, 0f), new Vector2(28f, size.y),
                        TextAnchor.MiddleRight).color = UiKit.Sky;

            BuildPopup(theme, size);
            UpdateCaption();

        }


        private void BuildPopup(UiTheme theme, Vector2 size)
        {
            int height = (int)Mathf.Min(420f, Mathf.Max(120f, this.options.Count * 46f + 24f));

            popup = new GameObject("Popup", typeof(RectTransform), typeof(CanvasGroup));
            popup.transform.SetParent(transform, false);
            popupRect = (RectTransform)popup.transform;
            UiKit.Place(popupRect, new Vector2(0.5f, 0f), new Vector2(0f, -size.y * 0.5f - 8f), new Vector2(size.x, height));

            Image bg  = popup.AddComponent<Image>();
            bg.color  = new Color(0.09f, 0.13f, 0.19f, 0.98f);
            bg.sprite = theme.generic;
            bg.type   = Image.Type.Sliced;

            Outline outline        = popup.AddComponent<Outline>();
            outline.effectColor    = theme.accent;
            outline.effectDistance = new Vector2(2f, -2f);

            popup.AddComponent<CloseOnClick>().picker = this;
            popupRect = (RectTransform)popup.transform;

            GameObject viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
            viewportGo.transform.SetParent(popup.transform, false);
            RectTransform viewportRect = (RectTransform)viewportGo.transform;
            UiKit.Place(viewportRect, UiKit.Center, Vector2.zero, new Vector2(size.x - 46f, height - 24f));

            viewportGo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);

            GameObject contentGo          = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGo.transform.SetParent(viewportGo.transform, false);
            RectTransform contentRect     = (RectTransform)contentGo.transform;
            contentRect.anchorMin         = Vector2.zero;
            contentRect.anchorMax         = Vector2.one;
            contentRect.offsetMin         = Vector2.zero;
            contentRect.offsetMax         = Vector2.zero;

            VerticalLayoutGroup layout    = contentGo.GetComponent<VerticalLayoutGroup>();
            layout.padding                = new RectOffset(8, 8, 6, 6);
            layout.spacing                = 4f;
            layout.childAlignment         = TextAnchor.UpperCenter;
            layout.childControlWidth      = true;
            layout.childControlHeight     = true;
            layout.childForceExpandWidth  = true;
            layout.childForceExpandHeight = false;

            ContentSizeFitter fitter      = contentGo.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit          = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit            = ContentSizeFitter.FitMode.PreferredSize;

            ScrollRect scroll             = viewportGo.AddComponent<ScrollRect>();
            scroll.viewport               = viewportRect;
            scroll.content                = contentRect;
            scroll.horizontal             = false;
            scroll.vertical               = true;
            scroll.movementType           = ScrollRect.MovementType.Clamped;

            BuildScrollbar(theme, popup.transform, height);
            scroll.verticalScrollbar = bar;

            for (int i = 0; i < this.options.Count; i++)
            {
                int index = i;
                CreateOption(theme, contentRect, size, this.options[index], () => Choose(index));
            }

            popup.SetActive(false);

        }


        private void CreateOption(UiTheme theme, RectTransform content, Vector2 size, string label, System.Action clicked)
        {
            GameObject option = new GameObject($"Option {label}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            option.transform.SetParent(content, false);

            RectTransform optionRect = (RectTransform)option.transform;
            optionRect.anchorMin     = Vector2.zero;
            optionRect.anchorMax     = Vector2.one;
            optionRect.offsetMin     = Vector2.zero;
            optionRect.offsetMax     = Vector2.zero;

            LayoutElement element    = option.GetComponent<LayoutElement>();
            element.preferredHeight  = 46f;
            element.preferredWidth   = 0f;
            element.flexibleWidth    = 1f;
            element.flexibleHeight   = 0f;

            Image image              = option.GetComponent<Image>();
            image.color              = new Color(0.16f, 0.21f, 0.3f, 1f);
            image.sprite             = theme.generic;
            image.type               = Image.Type.Sliced;

            Button button            = option.GetComponent<Button>();
            button.targetGraphic     = image;

            ColorBlock colors        = button.colors;
            colors.normalColor       = Color.white;
            colors.highlightedColor  = new Color(1.35f, 1.35f, 1.35f);
            colors.pressedColor      = new Color(0.8f, 0.8f, 0.8f);
            colors.selectedColor     = Color.white;
            button.colors           = colors;

            button.onClick.AddListener(() => clicked());

            UiKit.Label(theme, option.transform, label, 28,
                        new Vector2(-size.x * 0.5f + 30f, 0f), new Vector2(size.x - 60f, 46f),
                        TextAnchor.MiddleLeft).color = UiKit.Cream;

        }


        private void BuildScrollbar(UiTheme theme, Transform parent, float height)
        {
            GameObject barGo = new GameObject("Scrollbar", typeof(RectTransform));
            barGo.transform.SetParent(parent, false);
            UiKit.Place((RectTransform)barGo.transform, new Vector2(1f, 0.5f), new Vector2(-10f, 0f), new Vector2(16f, height - 24f));

            Image bg  = barGo.AddComponent<Image>();
            bg.color  = new Color(1f, 1f, 1f, 0.12f);
            bg.sprite = theme.generic;
            bg.type   = Image.Type.Sliced;

            GameObject handleGo = new GameObject("Handle", typeof(RectTransform));
            handleGo.transform.SetParent(barGo.transform, false);
            UiKit.Place((RectTransform)handleGo.transform, UiKit.Center, Vector2.zero, new Vector2(12f, 40f));

            Image handle  = handleGo.AddComponent<Image>();
            handle.color  = new Color(0.35f, 0.75f, 1f, 0.9f);
            handle.sprite = theme.generic;
            handle.type   = Image.Type.Sliced;

            Scrollbar bar = barGo.AddComponent<Scrollbar>();
            if (bar == null)
            {
                bar = barGo.AddComponent<Scrollbar>();
            }

            bar.direction     = Scrollbar.Direction.BottomToTop;
            bar.targetGraphic = handle;
            this.bar          = bar;
            bar.handleRect    = (RectTransform)handleGo.transform;

        }


        private void UpdateCaption() 
        {
            if (caption != null)
            {
                caption.text = options[selected] ?? null;
            }
        }


        private void Choose(int index)
        {
            selected = index;
            UpdateCaption();
            Close();

            onChanged?.Invoke(index);

        }


        public void OnPointerClick(PointerEventData eventData)
        {
            if (open)
            {
                Close();
            }
            else
            {
                open = true;
                popup.SetActive(true);
            }

        }


        private void Close()
        {
            open = false;
            popup.SetActive(false);

        }


        private void Update()
        {
            if (!open)
            {
                return;
            }

            Vector2 mouse = Input.mousePosition;

            if (!RectTransformUtility.RectangleContainsScreenPoint(rootRect,  mouse, null) &&
                !RectTransformUtility.RectangleContainsScreenPoint(popupRect, mouse, null))
            {
                Close();
            }

        }


        // Closes the list when the popup background is clicked.
        private sealed class CloseOnClick : MonoBehaviour, IPointerClickHandler
        {
            public UiPicker picker;

            public void OnPointerClick(PointerEventData eventData) => picker.Close();
        }

    }   // class UiPicker
}   // namespace Billiards