using FoxAndChiks.SoundFX;
using UnityEngine;

namespace FoxAndChiks.Creatures.AttackSkills
{
    [CreateAssetMenu(menuName = "Attack Skills/Range/Long")]
    public abstract class AttackSkill : ScriptableObject
    {
        [Header("Base attack variables")]
        [SerializeField, Min(0f)]
        protected float cooldown = 0f;
        public float Cooldown { get => cooldown; }
        [SerializeField, Min(0f)]
        protected float delay = 0f;
        public float Delay { get => delay; }
        [SerializeField, Min(-1f)]
        protected float duration = 0f;
        public float Duration { get => duration; }
        [SerializeField]
        protected SoundInfo prepareSound, attackSound;
        public abstract void Attack(MonoBehaviour caller, Transform attacker, Transform target);
        protected float GetAngleBetweenVectors(Vector2 attackerPosition, Vector2 targetPosition)
        {
            Vector2 directionToTarget = (targetPosition - attackerPosition).normalized;
            return Mathf.Atan2(directionToTarget.y, directionToTarget.x) * Mathf.Rad2Deg;
        }
        //public void PlaySound(SoundInfo sound)
        //{
        //    if (sound == null) return;
        //        if (sound.Cooldown == 0)
        //            SoundFXManager.Instance.PlayRandomSoundFXClip(sound.Audios, transform, sound.Volume);
        //        else
        //            SoundFXManager.Instance.PlayRandomSoundFXClip(sound.Audios, transform, sound.Volume, sound.Cooldown, sound.name);
        //}
    }
}