using UnityEngine;
using NeonStrike.Player;

namespace NeonStrike.Systems
{
    public class AudioSettingsManager : MonoBehaviour
    {
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private PlayerController player;
        private SaveData data;

        private void Start()
        {
            data = SaveSystem.Load();
            ApplyMusic(data.musicVolume);
            ApplySfx(data.sfxVolume);
            if (player) player.Sensitivity = data.sensitivity;
        }

        public void ApplyMusic(float value)
        {
            if (musicSource) musicSource.volume = Mathf.Clamp01(value);
            if (data != null) { data.musicVolume = Mathf.Clamp01(value); SaveSystem.Save(data); }
        }

        public void ApplySfx(float value)
        {
            if (sfxSource) sfxSource.volume = Mathf.Clamp01(value);
            if (data != null) { data.sfxVolume = Mathf.Clamp01(value); SaveSystem.Save(data); }
        }

        public void ApplySensitivity(float value)
        {
            if (player) player.Sensitivity = value;
            if (data != null) { data.sensitivity = value; SaveSystem.Save(data); }
        }
    }
}
