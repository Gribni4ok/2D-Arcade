using System.Collections.Generic;
using UnityEngine;

namespace FoxAndChiks.SoundFX
{
    public class SoundFXManager : MonoBehaviour
    {
        public static SoundFXManager Instance { get; private set; }
        [SerializeField]
        private AudioSource soundFXObject;
        private List<AudioClipOnCooldown> cooldowns = new();
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
        private void Update()
        {
            if (cooldowns.Count != 0)
            {
                for (int i = cooldowns.Count - 1; i >= 0; i--)
                {
                    cooldowns[i].Timer -= Time.deltaTime;
                    if (cooldowns[i].Timer <= 0)
                    {
                        cooldowns.RemoveAt(i);
                    }
                }
            }
        }
        //Создается объект с источником звука и удаляется через время
        public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume)
        {
            AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity, spawnTransform);
            audioSource.clip = audioClip;
            audioSource.volume = volume;
            audioSource.Play();
            float clipLength = audioSource.clip.length;
            Destroy(audioSource.gameObject, clipLength);
        }
        public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume, float cooldown, string audioName)
        {
            foreach (var item in cooldowns)
                if (item.AudioClipName.Equals(audioName)) return;
            cooldowns.Add(new AudioClipOnCooldown(audioName, cooldown));
            PlaySoundFXClip(audioClip, spawnTransform, volume);
        }

        public void PlayRandomSoundFXClip(AudioClip[] audioClip, Transform spawnTransform, float volume)
        {
            int rand = Random.Range(0, audioClip.Length);
            PlaySoundFXClip(audioClip[rand], spawnTransform, volume);
        }
        public void PlayRandomSoundFXClip(AudioClip[] audioClip, Transform spawnTransform, float volume, float cooldown, string audioName)
        {
            int rand = Random.Range(0, audioClip.Length);
            PlaySoundFXClip(audioClip[rand], spawnTransform, volume, cooldown, audioName);
        }
    }
}