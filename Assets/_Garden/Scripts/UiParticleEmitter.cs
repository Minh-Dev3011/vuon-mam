using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SproutPuzzle
{
    public sealed class UiParticleEmitter : MonoBehaviour
    {
        private static readonly Color[] Colors =
        {
            new Color32(238, 175, 62, 255),
            new Color32(255, 235, 159, 255),
            new Color32(132, 174, 73, 255),
            new Color32(235, 119, 72, 255)
        };

        public void Burst(RectTransform layer, Sprite sprite, Vector2 origin, int count, float distance)
        {
            StartCoroutine(AnimateBurst(layer, sprite, origin, count, distance));
        }

        private static IEnumerator AnimateBurst(RectTransform layer, Sprite sprite, Vector2 origin, int count,
            float distance)
        {
            var root = new GameObject("Harvest Burst", typeof(RectTransform));
            var rootRect = (RectTransform)root.transform;
            rootRect.SetParent(layer, false);
            rootRect.anchoredPosition = origin;
            var particles = new Image[count];
            for (var i = 0; i < count; i++)
            {
                var particle = new GameObject("Petal", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                particle.transform.SetParent(rootRect, false);
                particle.sprite = sprite;
                particle.raycastTarget = false;
                particle.rectTransform.sizeDelta = new Vector2(9 + i % 4 * 2, 6 + i % 3 * 2);
                particles[i] = particle;
            }

            yield return CoroutineTween.Tween(0.43f, progress =>
            {
                for (var i = 0; i < particles.Length; i++)
                {
                    var angle = i * Mathf.PI * 2 / count + 0.3f;
                    var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    var petal = particles[i];
                    petal.rectTransform.anchoredPosition = direction * (0.6f + i % 5 * 0.11f) * distance *
                        CoroutineTween.EaseOut(progress) + Vector2.down * (progress * progress * 34);
                    petal.rectTransform.localEulerAngles = new Vector3(0, 0, angle * Mathf.Rad2Deg + 145 * progress);
                    petal.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.1f, 0.42f, progress);
                    var color = Colors[i % Colors.Length];
                    color.a = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.2f, 1, progress));
                    petal.color = color;
                }
            });
            Destroy(root);
        }
    }
}
