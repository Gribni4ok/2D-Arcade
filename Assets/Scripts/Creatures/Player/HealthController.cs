using FoxAndChiks.UI.Game;
using UnityEngine;
using UnityEngine.Events;

namespace FoxAndChiks.Creatures
{
    public class HealthController : MonoBehaviour, IDamageable
    {
        [SerializeField]
        private int maxHealth;
        private int curHealth;

        public event UnityAction<int> HealthChanged;
        public event UnityAction ObjectDied;

        private float damageCooldownTimer = 0;
        [SerializeField]
        private float maxDamageCooldownTimer = 2.5f;
        private void Awake()
        {
            curHealth = maxHealth;
            UIManager.Instance.HealthChanged?.Invoke(curHealth);
        }
        private void Update()
        {
            if (damageCooldownTimer > 0) damageCooldownTimer -= Time.deltaTime;
        }
        public void TakeDamage(int damage)
        {
            if (damageCooldownTimer > 0) return;
            curHealth -= damage;
            if (curHealth <= 0)
            {
                curHealth = 0;
                ObjectDied?.Invoke();
            }
            HealthChanged?.Invoke(-damage);
            UIManager.Instance.HealthChanged?.Invoke(curHealth);
            damageCooldownTimer = maxDamageCooldownTimer;
        }
    }
}