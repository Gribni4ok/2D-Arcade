using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace FoxAndChiks.Settings
{
    public class SettingsController : MonoBehaviour
    {
        [SerializeField]
        private Slider masterSlider, soundFXSlider, musicSlider;
        [SerializeField]
        private AudioMixer audioMixer;
        private readonly string masterName = "masterVolume", soundFXName = "soundFXVolume", musicName = "musicVolume";
        private void Start()
        {
            if (audioMixer == null)
                CustomDebugger.LogError("AudioMixer не назначен для SoundMixerManager");
            if (PlayerPrefs.HasKey(masterName))
            {
                float volume;
                volume = PlayerPrefs.GetFloat(masterName);
                SetMasterVolume(volume);
                masterSlider.value = volume;

                volume = PlayerPrefs.GetFloat(musicName);
                SetMusicVolume(volume);
                musicSlider.value = volume;

                volume = PlayerPrefs.GetFloat(soundFXName);
                SetSoundFXVolume(volume);
                soundFXSlider.value = volume;
            }
            else
            {
                SetMasterVolume(0.5f);
                SetMusicVolume(0.5f);
                SetSoundFXVolume(0.5f);
            }
            masterSlider.onValueChanged.AddListener(SetMasterVolume);
            soundFXSlider.onValueChanged.AddListener(SetSoundFXVolume);
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }
        public void SetMasterVolume(float level)
        {
            audioMixer.SetFloat(masterName, Mathf.Log10(level) * 20);
        }
        public void SetSoundFXVolume(float level)
        {
            audioMixer.SetFloat(soundFXName, Mathf.Log10(level) * 20);
        }

        public void SetMusicVolume(float level)
        {
            audioMixer.SetFloat(musicName, Mathf.Log10(level) * 20);
        }
        private void OnDisable()
        {
            SaveSettings();
        }
        private void SaveSettings()
        {
            PlayerPrefs.SetFloat(masterName, masterSlider.value);
            PlayerPrefs.SetFloat(soundFXName, soundFXSlider.value);
            PlayerPrefs.SetFloat(musicName, musicSlider.value);
            PlayerPrefs.Save();
        }
    }
}