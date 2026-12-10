using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SproutPuzzle
{
    [RequireComponent(typeof(Button))]
    public sealed class Tween : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private const float PressedScale = 0.94f;
        private const float ScaleSpeed = 1.45f;

        private Button button;
        private Coroutine scaleTween;
        private float targetScale = 1f;

        private void Awake() => button = GetComponent<Button>();

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && button.IsInteractable())
                ChangeScale(PressedScale);
        }

        public void OnPointerUp(PointerEventData eventData) => ChangeScale(1f);
        public void OnPointerExit(PointerEventData eventData) => ChangeScale(1f);

        private void OnDisable()
        {
            StopScaleTween();
            targetScale = 1f;
            transform.localScale = Vector3.one;
        }

        private void ChangeScale(float scale)
        {
            if (targetScale == scale)
                return;

            targetScale = scale;
            StopScaleTween();
            var start = transform.localScale.x;
            var duration = Mathf.Abs(scale - start) / ScaleSpeed;
            scaleTween = StartCoroutine(Run(duration, progress =>
                transform.localScale = Vector3.one * Mathf.Lerp(start, scale, progress)));
        }

        private void StopScaleTween()
        {
            if (scaleTween != null)
                StopCoroutine(scaleTween);
            scaleTween = null;
        }

        public static IEnumerator Run(float duration, Action<float> update)
        {
            var elapsed = 0f;
            update(0);
            while (elapsed < duration)
            {
                yield return null;
                elapsed += Time.unscaledDeltaTime;
                update(Mathf.Clamp01(elapsed / duration));
            }
        }

        public static float EaseOut(float t) => 1 - Mathf.Pow(1 - t, 3);
        public static float Smooth(float t) => t * t * (3 - 2 * t);
    }
}
