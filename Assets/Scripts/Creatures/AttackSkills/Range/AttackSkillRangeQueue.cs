using System.Collections;
using UnityEngine;

namespace FoxAndChiks.Creatures.AttackSkills
{
    [CreateAssetMenu(menuName = "Attack Skills/Range/Queue")]
    public class AttackSkillRangeQueue : AttackSkillRange
    {
        [SerializeField, Min(2)]
        private int projectileCount = 2;
        [SerializeField, Min(0.1f)]
        private float fireRate = 0.1f;
        public override void Attack(MonoBehaviour caller, Transform attacker, Transform target)
        {
            for (int i = 0; i < projectileCount; i++)
            {
                caller.StartCoroutine(LaunchQueue(attacker, target, fireRate * i));
            }
        }
        private IEnumerator LaunchQueue(Transform attacker, Transform target, float delay)
        {
            yield return new WaitForSeconds(delay);
            LaunchProjectile(attacker.position, target.position);
        }
    }
}