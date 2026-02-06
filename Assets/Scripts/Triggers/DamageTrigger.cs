using UnityEngine;

namespace FoxAndChiks.Triggers
{
    public class DamageTrigger : MonoBehaviour
    {
        [SerializeField]
        private int damage = 1;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<IDamageable>(out var damageable))
            {
                other.GetComponent<IDamageable>().TakeDamage(damage);
            }
        }
    }
}
