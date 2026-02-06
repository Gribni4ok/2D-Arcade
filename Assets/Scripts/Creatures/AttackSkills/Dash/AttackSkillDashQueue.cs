using System.Collections;
using UnityEngine;


namespace FoxAndChiks.Creatures.AttackSkills
{
    [CreateAssetMenu(menuName = "Attack Skills/Dash/Queue")]
    public class AttackSkillDashQueue : AttackSkillDash
    {
        [SerializeField, Min(2)]
        private int dashCount = 2;
        [SerializeField, Min(0.1f)]
        private float dashRate = 0.1f;
        public override void Attack(MonoBehaviour caller, Transform attacker, Transform target)
        {
            if (!attacker.TryGetComponent<Rigidbody2D>(out var rb))
                return;
            for (int i = 0; i < dashCount; i++)
            {
                caller.StartCoroutine(LaunchQueue(rb, target, dashRate * i));
            }
        }
        private IEnumerator LaunchQueue(Rigidbody2D rb, Transform target, float delay)
        {
            yield return new WaitForSeconds(delay);
            Dash(rb, target.position);
        }
    }
}