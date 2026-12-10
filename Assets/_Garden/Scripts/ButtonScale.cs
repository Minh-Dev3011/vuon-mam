using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SproutPuzzle
{
    [RequireComponent(typeof(Button))]
    public sealed class ButtonScale : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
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
            scaleTween = StartCoroutine(Tween.ScaleTo(transform, scale, ScaleSpeed));
        }

        private void StopScaleTween()
        {
            if (scaleTween != null)
                StopCoroutine(scaleTween);
            scaleTween = null;
        }
    }
}
