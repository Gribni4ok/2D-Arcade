using FoxAndChiks.Constants;
using FoxAndChiks.Creatures.Stats;
using UnityEngine;

namespace FoxAndChiks.Fsm.States
{
    public abstract class FsmStatePlayer : FsmCreatureState
    {
        private Modifier crouchSpeedModifier = new(-0.35f, true);
        private Modifier crouchVisibilityModifier = new(-0.45f, true);
        public FsmStatePlayer(FsmController fsm) : base(fsm) { }
        public override void Update()
        {
            if (Input.GetKeyDown(ConstPlayerKeyCodes.CROUCH_KEY))
            {
                if (!creature.FlagsHandler.IsCrouching)
                {
                    creature.FlagsHandler.IsCrouching = true;
                    SetCrouch();
                }
                else
                {
                    creature.FlagsHandler.IsCrouching = false;
                    UnsetCrouch();
                }
            }
        }
        protected void SetCrouch()
        {
            creature.VisualEffectController.SetTransparency(0.7f);
            creature.AddStatModifier(CreatureStatType.Speed, crouchSpeedModifier);
            creature.AddStatModifier(CreatureStatType.Visibility, crouchVisibilityModifier);
        }
        protected void UnsetCrouch()
        {
            creature.VisualEffectController.SetTransparency(1f);
            creature.RemoveStatModifier(CreatureStatType.Speed, crouchSpeedModifier);
            creature.RemoveStatModifier(CreatureStatType.Visibility, crouchVisibilityModifier);
        }
        protected Vector2 ReadInput()
        {
            float dirX = Input.GetAxis("Horizontal");
            float dirY = Input.GetAxis("Vertical");
            return new Vector2(dirX, dirY);
        }
    }
}