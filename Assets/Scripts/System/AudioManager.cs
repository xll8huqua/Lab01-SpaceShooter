using UnityEngine;
using UnityEngine.UI;

namespace Lab01
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Volume Sliders")]
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (musicSource == null || sfxSource == null ||
                musicSlider == null || sfxSlider == null)
            {
                Debug.LogError("AudioManager chua duoc gan day du!");
                return;
            }

            musicSlider.minValue = 0f;
            musicSlider.maxValue = 1f;

            sfxSlider.minValue = 0f;
            sfxSlider.maxValue = 1f;

            musicSlider.value = musicSource.volume;
            sfxSlider.value = sfxSource.volume;

            musicSlider.onValueChanged.AddListener(SetMusicVolume);
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        public void SetMusicVolume(float volume)
        {
            if (musicSource != null)
                musicSource.volume = volume;
        }

        public void SetSFXVolume(float volume)
        {
            if (sfxSource != null)
                sfxSource.volume = volume;
        }

        public void PlaySFX(AudioClip clip)
        {
            if (sfxSource != null && clip != null)
                sfxSource.PlayOneShot(clip);
        }
    }
}
