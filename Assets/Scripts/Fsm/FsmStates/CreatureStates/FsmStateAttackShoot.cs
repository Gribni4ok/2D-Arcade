using UnityEngine;
using FoxAndChiks.Creatures.AttackSkills;
using FoxAndChiks.Creatures;
using FoxAndChiks.Creatures.Stats;
using FoxAndChiks.SoundFX;

namespace FoxAndChiks.Fsm.States
{
    public class FsmStateAttackShoot : FsmCreatureState
    {
        private float prepareAttackTimer;
        private Transform target;
        private GameObject throwablePrefab;
        private Transform shootPoint;
        public FsmStateAttackShoot(FsmController fsm) : base(fsm)
        {
            target = Player.PlayerTransform;
            if (creature is RangeEnemy enemy)
            {
                shootPoint = enemy.ThrowPoint;
                throwablePrefab = enemy.ThrowablePrefab;
            }
            else
            {
                CustomDebugger.LogError("Сущность не является RangeEnemy", creature.gameObject);
            }
        }
        public override void Enter()
        {
            creature.MovementController.SetTransformToLookAt(target);
            if (creature.GetStat(CreatureStatType.TimeBtwAttacks, out var attackSpeedValue))
                prepareAttackTimer = attackSpeedValue;
            else
                CustomDebugger.LogError("Отсутствует характеристика " + CreatureStatType.TimeBtwAttacks);
            creature.SetAnimatorState("Idle");
            creature.PlaySound(SoundType.PrepareAttack);
        }
        public override void Update()
        {
            if (prepareAttackTimer <= 0)
            {
                if (!Raycaster.RaycastToPoint(creature.transform.position, target.position, 7))
                    Attack(target.position);
                else
                {
                    fsm.SetState<FsmStateWander>();
                    return;
                }
                if (creature.GetStat(CreatureStatType.TimeBtwAttacks, out var attackSpeedValue))
                    prepareAttackTimer = attackSpeedValue;
                else
                    CustomDebugger.LogError("Отсутствует характеристика " + CreatureStatType.TimeBtwAttacks);
                if (!creature.FlagsHandler.IsAttackingRange)
                {
                    fsm.SetState<FsmStateWander>();
                    return;
                }
            }
            else
                prepareAttackTimer -= Time.deltaTime;
        }
        public override void Exit()
        {
            creature.MovementController.SetTransformToLookAt(null);
        }
        public void Attack(Vector3 position)
        {
            if (throwablePrefab == null || shootPoint == null)
                return;
            creature.PlaySound(SoundType.Attack);
            GameObject bullet = GameObject.Instantiate(throwablePrefab, shootPoint.position, throwablePrefab.transform.rotation);
            if (creature.GetStat(CreatureStatType.AttackStrength, out var attackStrengthValue))
                bullet.GetComponent<Rigidbody2D>().AddForce((position - shootPoint.position).normalized * attackStrengthValue, ForceMode2D.Impulse);
            else
                CustomDebugger.LogError("Отсутствует характеристика " + CreatureStatType.AttackStrength);

        }
    }
}