using UnityEngine;

namespace FoxAndChiks.Creatures.AttackSkills
{
    [CreateAssetMenu(menuName = "Attack Skills/Dash/Single")]
    public class AttackSkillDashSingle : AttackSkillDash
    {
        public override void Attack(MonoBehaviour caller, Transform attacker, Transform target)
        {
            if (!attacker.TryGetComponent<Rigidbody2D>(out var rb))
                return;
            Dash(rb, target.position);
        }
    }
}
