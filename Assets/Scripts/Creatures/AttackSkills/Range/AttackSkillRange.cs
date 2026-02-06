using UnityEngine;

namespace FoxAndChiks.Creatures.AttackSkills
{
    public abstract class AttackSkillRange : AttackSkill
    {
        [Space(5)]
        [Header("Range attack variables")]
        [SerializeField]
        private Projectile projectilePrefab;
        [SerializeField, Min(0f)]
        private float projectileSpeed = 0f;
        [SerializeField, Range(0f, 100f)]
        private float distanceToActivation = 100f;
        protected void LaunchProjectile(Vector2 attackerPosition, Vector2 targetPosition)
        {
            if (projectilePrefab == null)
                return;
            //creature.PlaySound(SoundType.Attack);
            Projectile bullet = Instantiate(projectilePrefab.gameObject, attackerPosition, projectilePrefab.transform.rotation).GetComponent<Projectile>();
            float angle = GetAngleBetweenVectors(attackerPosition, targetPosition);
            bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
            bullet.AddForce(projectileSpeed);
        }
        protected void LaunchProjectile(Vector2 attackerPosition, float angle)
        {
            if (projectilePrefab == null)
                return;
            //creature.PlaySound(SoundType.Attack);
            Projectile bullet = Instantiate(projectilePrefab.gameObject, attackerPosition, projectilePrefab.transform.rotation).GetComponent<Projectile>();
            bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
            bullet.AddForce(projectileSpeed);
        }
    }
}