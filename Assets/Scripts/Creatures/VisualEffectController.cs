using System.Collections;
using UnityEngine;

namespace FoxAndChiks.Visuals
{
    public class VisualEffectController : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer spriteRenderer;
        private void Awake()
        {
            if (spriteRenderer == null)
                CustomDebugger.LogError("Не найден компонент SpriteRenderer", gameObject);
        }
        public void SetTransparency(float value = 0.7f)
        {
            Color newColor = spriteRenderer.color;
            newColor.a = value;
            spriteRenderer.color = newColor;
        }
        public void FlickSprite(float time, float rate = 0.25f)
        {
            StartCoroutine(FlickSpriteCoroutine(time, rate));
        }
        private IEnumerator FlickSpriteCoroutine(float time, float rate)
        {
            float timer = 0;
            do
            {
                yield return new WaitForSeconds(rate);
                spriteRenderer.enabled = false;
                yield return new WaitForSeconds(rate);
                spriteRenderer.enabled = true;
                timer += rate + rate;

            } while (timer <= time);
        }
    }
}