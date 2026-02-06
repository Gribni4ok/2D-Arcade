using UnityEngine;

namespace FoxAndChiks.Creatures.AttackSkills
{
    public abstract class AttackSkillDash : AttackSkill
    {
        [Space(5)]
        [Header("Dash attack variables")]
        [SerializeField, Min(1)]
        private int damage = 1;
        [SerializeField, Min(0.1f)]
        private float strength = 0.1f;
        protected void Dash(Rigidbody2D attackerRigidbody, Vector2 targetPosition)
        {
            //targetPosition += Random.insideUnitCircle;
            attackerRigidbody.linearVelocity = Vector3.zero;
            attackerRigidbody.AddForce((targetPosition - (Vector2)attackerRigidbody.transform.position).normalized * strength, ForceMode2D.Impulse);
        }
    }
}