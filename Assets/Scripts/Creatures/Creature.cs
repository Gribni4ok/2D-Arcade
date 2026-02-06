using FoxAndChiks.Creatures.Stats;
using FoxAndChiks.Fsm;
using FoxAndChiks.Fsm.States;
using FoxAndChiks.SoundFX;
using FoxAndChiks.Visuals;
using System.Collections.Generic;
using UnityEngine;

namespace FoxAndChiks.Creatures
{
    public abstract class Creature : MonoBehaviour, IModifiable, ISoundSource
    {
        // ƒобавить событие изменени€ характеристики, на которую подписываютс€ состо€ни€?
        public CreatureBehaviourFlagsHandler FlagsHandler { get; private set; } = new();
        public MovementController MovementController { get; private set; }
        public VisualEffectController VisualEffectController { get; private set; }

        [SerializeField]
        protected CreatureStats stats;
        [SerializeField]
        protected List<SoundInfo> sounds;
        [SerializeField]

        protected ModifiersController modifiersController;
        protected Animator animator;
        protected FsmController fsm;

        private Modifier runModifier;
        protected virtual void Awake()
        {
            MovementController = GetComponent<MovementController>();
            animator = GetComponent<Animator>();
            VisualEffectController = GetComponent<VisualEffectController>();
            stats.TryGetStatValue(CreatureStatType.RunMultiplicator, out float runMult);
            runModifier = new Modifier(runMult, true);
            modifiersController = new(stats);
        }

        protected virtual void Start()
        {
            fsm = new FsmController(this);
            FsmInit();
        }
        protected virtual void Update()
        {
            FsmState.GenericFsmUpdates[fsm.CurrentState.GetType()].Invoke(fsm, null);
        }
        public void ApplyRunModificator()
        {
            AddStatModifier(CreatureStatType.Speed, runModifier);
        }
        public void RemoveRunModificator()
        {
            RemoveStatModifier(CreatureStatType.Speed, runModifier);
        }
        public void AddStatModifier(CreatureStatType stat, Modifier mod)
        {
            modifiersController.AddModifier(stat, mod);
            if (stat == CreatureStatType.Speed && GetStat(stat, out var value))
                MovementController.SetAgentSpeed(value);
        }
        public void RemoveStatModifier(CreatureStatType stat, Modifier mod)
        {
            modifiersController.RemoveModifier(stat, mod);
            if (stat == CreatureStatType.Speed && GetStat(stat, out var value))
                MovementController.SetAgentSpeed(value);
        }
        public bool GetStat(CreatureStatType statType, out float value)
        {
            return modifiersController.GetStatValue(statType, out value);
        }
        // ¬опроизвести звук по его имени. ѕередаваемый параметр = имени, указанном в SoundInfo
        public void PlaySound(SoundType soundType)
        {
            if (sounds == null) return;
            foreach (var sound in sounds)
            {
                if (sound.SoundType == soundType)
                {
                    if (sound.Cooldown == 0)
                        SoundFXManager.Instance.PlayRandomSoundFXClip(sound.Audios, transform, sound.Volume);
                    else
                        SoundFXManager.Instance.PlayRandomSoundFXClip(sound.Audios, transform, sound.Volume, sound.Cooldown, sound.name);
                    break;
                }
            }
        }
        public void SetAnimatorState(string animation)
        {
            if (animator)
                animator.Play(animation);
        }
        protected abstract void FsmInit();

    }
}
