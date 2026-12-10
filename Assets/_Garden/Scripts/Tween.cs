using System;
using System.Collections;
using UnityEngine;

namespace SproutPuzzle
{
    public static class Tween
    {
        internal static IEnumerator ScaleTo(Transform target, float scale, float unitsPerSecond)
        {
            var start = target.localScale.x;
            var duration = Mathf.Abs(scale - start) / unitsPerSecond;
            return Run(duration, progress =>
                target.localScale = Vector3.one * Mathf.Lerp(start, scale, progress));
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
