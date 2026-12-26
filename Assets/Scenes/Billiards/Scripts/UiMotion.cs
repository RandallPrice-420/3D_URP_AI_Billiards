using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace Billiards
{
    // Small UI animations. All use unscaled time and are added from code.

    // Buttons grow and sway on hover, and squash when pressed.
    public sealed class ButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
                                   IPointerDownHandler, IPointerUpHandler
    {
        private bool  hover;
        private bool  pressed;
        private float scale = 1f;

        public void OnPointerEnter(PointerEventData data) => hover   = true;
        public void OnPointerExit (PointerEventData data) => hover   = false;
        public void OnPointerDown (PointerEventData data) => pressed = true;
        public void OnPointerUp   (PointerEventData data) => pressed = false;


        private void OnDisable()
        {
            hover                = false;
            pressed              = false;
            scale                = 1f;
            transform.localScale = Vector3.one;
            transform.localRotation = Quaternion.identity;

        }   // OnDisable()


        private void Update()
        {
            float target = pressed ? 0.92f : hover ? 1.1f : 1f;
            scale        = Mathf.Lerp(scale, target, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));
            float pulse  = hover ? Mathf.Sin(Time.unscaledTime * 8f) * 0.015f : 0f;
            float sway   = hover ? Mathf.Sin(Time.unscaledTime * 6f) * 0.8f : 0f;

            transform.localScale    = Vector3.one * (scale + pulse);
            transform.localRotation = Quaternion.Euler(0f, 0f, sway);

        }   // Update()


    }   // class ButtonFx



    // Breathing glow around the panel of the player whose turn it is.
    public sealed class PanelPulse : MonoBehaviour
    {
        public Color colour = Color.white;

        private Outline outline;


        private void Awake()
        {
            outline                = gameObject.AddComponent<Outline>();
            outline.effectDistance = new Vector2(5f, -5f);

        }   // Awake()


        private void OnEnable() => outline.enabled = true;


        private void OnDisable()
        {
            outline.enabled      = false;
            transform.localScale = Vector3.one;

        }   // OnDisable()


        private void Update()
        {
            float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4f);

            outline.effectColor  = new Color(colour.r, colour.g, colour.b, 0.25f + 0.65f * wave);
            transform.localScale = Vector3.one * (1f + 0.035f * wave);

        }   // Update()


    }   // class PanelPulse



    // Fades and scales a CanvasGroup in, or out and then destroys it.
    public sealed class UiTransition : MonoBehaviour
    {
        private CanvasGroup group;
        private float       from;
        private float       to;
        private float       duration;
        private float       time;
        private bool        leaving;


        public static void Play(GameObject target, float from, float to, float duration, bool leaving = false)
        {
            if (!target.TryGetComponent(out UiTransition transition))
            {
                transition = target.AddComponent<UiTransition>();
            }

            if (!target.TryGetComponent(out transition.group))
            {
                transition.group = target.AddComponent<CanvasGroup>();
            }

            transition.from                 = from;
            transition.to                   = to;
            transition.duration             = duration;
            transition.leaving              = leaving;
            transition.time                 = 0f;
            transition.group.blocksRaycasts = !leaving;
            transition.Apply(0f);

        }   // Play()


        private void Update()
        {
            time += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / duration);

            Apply(t);

            if (t >= 1f && leaving)
            {
                Destroy(gameObject);
            }

        }   // Update()


        private void Apply(float t)
        {
            // Arrivals overshoot slightly and settle.
            float back  = 1f + 2.7f * Mathf.Pow(t - 1f, 3f) + 1.7f * Mathf.Pow(t - 1f, 2f);
            float eased = leaving ? t * t : back;

            transform.localScale = Vector3.one * Mathf.LerpUnclamped(from, to, eased);
            group.alpha          = leaving ? 1f - t : Mathf.Clamp01(t * 1.6f);

        }   // Apply()


    }   // class UiTransition



    // A large message that pops up, holds, then fades away.
    public sealed class UiBanner : MonoBehaviour
    {
        private const float Life = 1.8f;

        private CanvasGroup group;
        private float       time;


        private void Awake() => group = gameObject.AddComponent<CanvasGroup>();


        private void Update()
        {
            time += Time.unscaledDeltaTime;

            float pop = Mathf.Clamp01(time / 0.25f);

            transform.localScale = Vector3.one * Mathf.Lerp(2.2f, 1f, pop * pop);
            group.alpha          = Mathf.Min(pop, Mathf.Clamp01((Life - time) / 0.4f));

            if (time >= Life)
            {
                Destroy(gameObject);
            }

        }   // Update()


    }   // class UiBanner



    // Falling confetti for the win screens.
    public sealed class UiConfetti : MonoBehaviour
    {
        private const int Count = 90;

        private readonly RectTransform[] pieces = new RectTransform[Count];
        private readonly Vector2[]       speeds = new Vector2[Count];


        private void Start()
        {
            for (int i = 0; i < Count; i++)
            {
                Image image         = new GameObject("Confetti", typeof(Image)).GetComponent<Image>();
                image.color         = Color.HSVToRGB(Random.value, 0.8f, 1f);
                image.raycastTarget = false;

                pieces[i] = image.rectTransform;
                pieces[i].SetParent(transform, false);
                pieces[i].sizeDelta        = new Vector2(12f, 20f);
                pieces[i].anchoredPosition = new Vector2(Random.Range(-960f, 960f), Random.Range(560f, 1400f));

                speeds[i] = new Vector2(Random.Range(-60f, 60f), Random.Range(-420f, -220f));
            }

        }   // Start()


        private void Update()
        {
            for (int i = 0; i < Count; i++)
            {
                pieces[i].anchoredPosition += speeds[i] * Time.unscaledDeltaTime;
                pieces[i].Rotate(speeds[i].x * Time.unscaledDeltaTime * 3f, 0f, speeds[i].y * Time.unscaledDeltaTime);
            }

        }   // Update()


    }   // class UiConfetti

}   // namespace Billiards
