using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IfOnly.Core
{
    public class AudioManager : MonoBehaviour
    {
        [System.Serializable]
        public class AudioEntry
        {
            public string id;
            public AudioClip clip;
            [Range(0f, 1f)] public float volume = 1f;
        }

        [SerializeField] private AudioSource musicA;
        [SerializeField] private AudioSource musicB;
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private AudioSource oneShotSource;
        [SerializeField] private List<AudioEntry> music = new();
        [SerializeField] private List<AudioEntry> ambience = new();
        [SerializeField] private List<AudioEntry> sfx = new();
        [SerializeField] private float crossfadeSeconds = 1.5f;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.75f;
        [SerializeField, Range(0f, 1f)] private float ambienceVolume = 0.7f;

        private AudioSource activeMusic;
        private AudioSource inactiveMusic;
        private Coroutine musicRoutine;

        private void Awake()
        {
            activeMusic = musicA;
            inactiveMusic = musicB;
            ConfigureLoopSource(musicA);
            ConfigureLoopSource(musicB);
            ConfigureLoopSource(ambienceSource);
            if (oneShotSource != null)
            {
                oneShotSource.playOnAwake = false;
                oneShotSource.loop = false;
            }
        }

        public void PlayMusic(string id)
        {
            var entry = music.Find(item => item.id == id);
            if (entry == null || entry.clip == null)
            {
                return;
            }

            if (musicRoutine != null)
            {
                StopCoroutine(musicRoutine);
            }

            musicRoutine = StartCoroutine(CrossfadeMusic(entry));
        }

        public void PlayAmbience(string id)
        {
            var entry = ambience.Find(item => item.id == id);
            if (entry == null || entry.clip == null)
            {
                ambienceSource.Stop();
                return;
            }

            ambienceSource.clip = entry.clip;
            ambienceSource.volume = ambienceVolume * entry.volume;
            ambienceSource.Play();
        }

        public void SetMusicVolume(float value)
        {
            musicVolume = Mathf.Clamp01(value);
            if (activeMusic != null)
            {
                activeMusic.volume = musicVolume;
            }
        }

        public void SetAmbienceVolume(float value)
        {
            ambienceVolume = Mathf.Clamp01(value);
            if (ambienceSource != null)
            {
                ambienceSource.volume = ambienceVolume;
            }
        }

        public void PlaySfx(string id)
        {
            if (oneShotSource == null)
            {
                return;
            }

            var entry = sfx.Find(item => item.id == id);
            if (entry != null && entry.clip != null)
            {
                oneShotSource.PlayOneShot(entry.clip, entry.volume);
            }
        }

        private IEnumerator CrossfadeMusic(AudioEntry entry)
        {
            inactiveMusic.clip = entry.clip;
            inactiveMusic.volume = 0f;
            inactiveMusic.Play();

            var elapsed = 0f;
            var startVolume = activeMusic.volume;
            var targetVolume = musicVolume * entry.volume;

            while (elapsed < crossfadeSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / crossfadeSeconds);
                activeMusic.volume = Mathf.Lerp(startVolume, 0f, t);
                inactiveMusic.volume = Mathf.Lerp(0f, targetVolume, t);
                yield return null;
            }

            activeMusic.Stop();
            (activeMusic, inactiveMusic) = (inactiveMusic, activeMusic);
        }

        private static void ConfigureLoopSource(AudioSource source)
        {
            if (source == null)
            {
                return;
            }

            source.loop = true;
            source.playOnAwake = false;
        }
    }
}
