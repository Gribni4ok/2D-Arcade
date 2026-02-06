using System.Collections.Generic;
using UnityEngine;

namespace FoxAndChiks
{
    public class DestroyOnCollision : MonoBehaviour
    {
        [SerializeField]
        private List<LayerMask> targetLayers;
        [SerializeField]
        private List<string> targetTags;
        private void OnCollisionEnter2D(Collision2D collision)
        {
            CheckCollision(collision.gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            CheckCollision(other.gameObject);
        }

        private void CheckCollision(GameObject other)
        {
            // Проверка по слоям
            foreach (LayerMask layer in targetLayers)
            {
                if (((1 << other.layer) & layer) != 0)
                {
                    Destroy(gameObject);
                    return;
                }
            }
            // Проверка по тегам
            foreach (string tag in targetTags)
            {
                if (other.CompareTag(tag))
                {
                    Destroy(gameObject);
                    return;
                }
            }
        }
    }
}
