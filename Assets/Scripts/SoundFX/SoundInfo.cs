using UnityEngine;

namespace FoxAndChiks.SoundFX
{
    [CreateAssetMenu(menuName = "Sounds/Sound Info")]
    public class SoundInfo : ScriptableObject
    {
        [SerializeField]
        private SoundType soundType;
        public SoundType SoundType { get => soundType; }
        [SerializeField]
        private AudioClip[] audios;
        public AudioClip[] Audios { get => audios; }
        [SerializeField]
        private float volume = 1;
        public float Volume { get => volume; }
        [SerializeField]
        private float cooldown = 1;
        public float Cooldown { get => cooldown; }
    }
    public enum SoundType
    {
        DetectTarget,
        PrepareAttack,
        Attack
    }
}