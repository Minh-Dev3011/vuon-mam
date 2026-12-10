using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SproutPuzzle
{
    [RequireComponent(typeof(Button))]
    public sealed class ButtonPressFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private Button button;
        private float target = 1;

        private void Awake() => button = GetComponent<Button>();

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && button.IsInteractable())
                target = 0.94f;
        }

        public void OnPointerUp(PointerEventData eventData) => target = 1;
        public void OnPointerExit(PointerEventData eventData) => target = 1;

        private void OnDisable()
        {
            target = 1;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            var scale = Mathf.MoveTowards(transform.localScale.x, target, Time.unscaledDeltaTime * 1.45f);
            transform.localScale = Vector3.one * scale;
        }
    }
}
