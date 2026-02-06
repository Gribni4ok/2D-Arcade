using UnityEngine;

namespace FoxAndChiks.Triggers
{
    public class FoxHoleTrigger : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent<ICollector>(out var collector))
            {
                collector.Deliver();
            }
        }
    }
}
