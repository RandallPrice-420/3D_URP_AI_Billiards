using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace Assets.Scenes.Billiards.Scripts
{
    // Small UI animations. All use unscaled time and are added from code.

    // Buttons grow and sway on hover, and squash when pressed.
    public sealed class ButtonFx : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
                                                  IPointerDownHandler,  IPointerUpHandler
    {
        private bool  hover;
        private bool  pressed;
        private float scale = 1f;

        public void OnPointerDown (PointerEventData data) => pressed = true;
        public void OnPointerEnter(PointerEventData data) => hover   = true;
        public void OnPointerExit (PointerEventData data) => hover   = false;
        public void OnPointerUp   (PointerEventData data) => pressed = false;


        private void OnDisable()
        {
            hover                   = false;
            pressed                 = false;
            scale                   = 1f;
            transform.localRotation = Quaternion.identity;
            transform.localScale    = Vector3.one;

        }   // OnDisable()


        private void Update()
        {
            float pulse  = hover   ? Mathf.Sin(Time.unscaledTime * 8f) * 0.015f : 0f;
            float sway   = hover   ? Mathf.Sin(Time.unscaledTime * 6f) * 0.8f   : 0f;
            float target = pressed ? 0.92f : hover ? 1.1f : 1f;
            scale        = Mathf.Lerp(scale, target, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));

            transform.localScale    = Vector3.one * (scale + pulse);
            transform.localRotation = Quaternion.Euler(0f, 0f, sway);

        }   // Update()


    }   // class ButtonFx



    // Breathing glow around the panel of the player whose turn it is.
    public sealed class PanelPulse : MonoBehaviour
    {
        public Color color = Color.white;



        private Outline outline;



        private void Awake()
        {
            outline                = gameObject.AddComponent<Outline>();
            outline.effectDistance = new Vector2(5f, -5f);

        }   // Awake()


        private void OnEnable() => outline.enabled = true;


        private void OnDisable()
        {
            outline  .enabled    = false;
            transform.localScale = Vector3.one;

        }   // OnDisable()


        private void Update()
        {
            float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4.0f);

            outline  .effectColor = new Color(color.r, color.g, color.b, 0.25f + 0.65f * wave);
            transform.localScale  = Vector3.one * (1.0f + 0.035f * wave);

        }   // Update()


    }   // class PanelPulse



    // Fades and scales a CanvasGroup in, or out and then destroys it.
    public sealed class UiTransition : MonoBehaviour
    {
        private CanvasGroup group;
        private float       duration;
        private bool        leaving;
        private float       from;
        private float       to;
        private float       time;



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

            transition.duration             = duration;
            transition.from                 = from;
            transition.group.blocksRaycasts = !leaving;
            transition.leaving              = leaving;
            transition.time                 = 0.0f;
            transition.to                   = to;
            transition.Apply(0f);

        }   // Play()



        private void Apply(float t)
        {
            // Arrivals overshoot slightly and settle.
            float back  = 1.0f + 2.7f * Mathf.Pow(t - 1.0f, 3.0f) + 1.7f * Mathf.Pow(t - 1.0f, 2.0f);
            float eased = (leaving) ? t * t : back;

            transform.localScale = Vector3.one * Mathf.LerpUnclamped(from, to, eased);
            group.alpha          = (leaving) ? 1.0f - t : Mathf.Clamp01(t * 1.6f);

        }   // Apply()


        private void Update()
        {
            time   += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(time / duration);

            Apply(t);

            if (t >= 1f && leaving)
            {
                Destroy(gameObject);
            }

        }   // Update()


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

            transform.localScale = Vector3.one * Mathf.Lerp(2.2f, 1.0f, pop * pop);
            group.alpha          = Mathf.Min(pop, Mathf.Clamp01((Life - time) / 0.4f));

            if (time >= Life)
            {
                Destroy(gameObject);
            }

        }   // Update()


    }   // class UiBanner

}   // namespace Assets.Scenes.Billiards.Scripts
