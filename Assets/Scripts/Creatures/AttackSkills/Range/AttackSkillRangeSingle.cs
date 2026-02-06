using UnityEngine;

namespace FoxAndChiks.Creatures.AttackSkills
{
    [CreateAssetMenu(menuName = "Attack Skills/Range/Single")]
    public class AttackSkillRangeSingle : AttackSkillRange
    {
        public override void Attack(MonoBehaviour caller, Transform attacker, Transform target)
        {
            LaunchProjectile(attacker.position, target.position);
        }
    }
}