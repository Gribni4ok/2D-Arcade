using UnityEngine;

namespace FoxAndChiks.Creatures.AttackSkills
{
    [CreateAssetMenu(menuName = "Attack Skills/Range/Cone")]
    public class AttackSkillRangeCone : AttackSkillRange
    {
        [SerializeField, Range(0, 360)]
        protected int angle;
        [SerializeField, Min(2)]
        protected int projectilesAmount = 2;
        public override void Attack(MonoBehaviour caller, Transform attacker, Transform target)
        {
            float baseAngle = GetAngleBetweenVectors(attacker.position, target.position);
            float angleStep = angle / (projectilesAmount - 1f);
            float startAngle = baseAngle - angle / 2;
            for (int i = 0; i < projectilesAmount; i++)
            {
                float currentAngle = startAngle + angleStep * i;
                LaunchProjectile(attacker.position, currentAngle);
            }
        }

    }
}
