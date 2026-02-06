using UnityEngine;
using UnityEngine.Events;

namespace FoxAndChiks.Triggers
{
    public class CollectObjectTrigger : MonoBehaviour
    {
        public event UnityAction<ICollectable> OnCollectableEnter;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent<ICollectable>(out var collectable))
            {
                OnCollectableEnter?.Invoke(collectable);
            }
        }
    }
}