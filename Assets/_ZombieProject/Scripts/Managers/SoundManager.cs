using System;
using _ZombieProject.Scripts.Base;
using UnityEngine;

namespace _ZombieProject.Scripts.Managers
{
    public class SoundManager : Singleton<SoundManager>
    {
        public AudioSource bgAudioSource;
        public AudioSource sfxAudioSource;
        public AudioClip bgMusic;

        private void OnEnable()
        {
            EventManager.GameStarted += OnGameStarted;
            EventManager.GameEnded += OnGameOver;
            EventManager.PlayBGM += PlayBGM;
            EventManager.PlaySFX += PlaySFX;
        }

        private void OnDisable()
        {
            EventManager.GameStarted -= OnGameStarted;
            EventManager.GameEnded -= OnGameOver;
            EventManager.PlayBGM -= PlayBGM;
            EventManager.PlaySFX -= PlaySFX;
        }

        private void OnGameStarted()
        {
            EventManager.PlayBGM?.Invoke(bgMusic);
        }

        private void OnGameOver()
        {
            bgAudioSource.Stop();
        }

        private void PlayBGM(AudioClip bgmAudioClip)
        {
            bgAudioSource.clip = bgmAudioClip;
            bgAudioSource.Play();
        }

        private void PlaySFX(AudioClip sfxAudioClip)
        {
            sfxAudioSource.clip = sfxAudioClip;
            sfxAudioSource.Play();
        }
    }
}