using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Maruvan.Audio
{
    public enum MusicLayer
    {
        Ambience,
        Exploration,
        Stealth,
        Tension,
        Combat,
        Boss,
        Cinematic
    }

    [Serializable]
    public struct MusicTrack
    {
        public MusicLayer Layer;
        public AudioClip Clip;
        [Range(0, 1)] public float Volume;
        public float FadeInTime;
        public float FadeOutTime;
        public bool Loop;
    }

    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Mixer")]
        [SerializeField] private AudioMixer masterMixer;

        [Header("Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource musicSourceB;
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Music Tracks")]
        [SerializeField] private List<MusicTrack> musicTracks;

        [Header("SFX Library")]
        [SerializeField] private List<NamedAudioClip> sfxLibrary;

        [Header("Tamil Instruments")]
        [SerializeField] private AudioClip[] nadaswaramClips;
        [SerializeField] private AudioClip[] thavil;
        [SerializeField] private AudioClip[] veena;
        [SerializeField] private AudioClip[] udukkai;

        [Header("Spatial Audio")]
        [SerializeField] private int maxConcurrentSFX = 32;

        private readonly Dictionary<string, AudioClip> _sfxLookup = new();
        private readonly Dictionary<MusicLayer, MusicTrack> _trackLookup = new();
        private MusicLayer _currentLayer = MusicLayer.Exploration;
        private bool _isCrossFading;
        private bool _musicSourceAActive = true;

        private AudioSource _activeMusic => _musicSourceAActive ? musicSource : musicSourceB;
        private AudioSource _inactiveMusic => _musicSourceAActive ? musicSourceB : musicSource;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Initialize()
        {
            foreach (var track in musicTracks)
                _trackLookup[track.Layer] = track;

            foreach (var sfx in sfxLibrary)
                _sfxLookup[sfx.Name] = sfx.Clip;

            LoadVolumePref();
        }

        private void LoadVolumePref()
        {
            SetMasterVolume(PlayerPrefs.GetFloat("MasterVolume", 1f));
            SetMusicVolume(PlayerPrefs.GetFloat("MusicVolume", 0.8f));
            SetSFXVolume(PlayerPrefs.GetFloat("SFXVolume", 1f));
        }

        public void SetMasterVolume(float value)
        {
            float db = value > 0.001f ? Mathf.Log10(value) * 20f : -80f;
            masterMixer.SetFloat("MasterVolume", db);
            PlayerPrefs.SetFloat("MasterVolume", value);
        }

        public void SetMusicVolume(float value)
        {
            float db = value > 0.001f ? Mathf.Log10(value) * 20f : -80f;
            masterMixer.SetFloat("MusicVolume", db);
            PlayerPrefs.SetFloat("MusicVolume", value);
        }

        public void SetSFXVolume(float value)
        {
            float db = value > 0.001f ? Mathf.Log10(value) * 20f : -80f;
            masterMixer.SetFloat("SFXVolume", db);
            PlayerPrefs.SetFloat("SFXVolume", value);
        }

        public void TransitionToMusicLayer(MusicLayer layer, float crossFadeTime = 1.5f)
        {
            if (_currentLayer == layer || _isCrossFading) return;
            if (!_trackLookup.TryGetValue(layer, out var track)) return;

            _currentLayer = layer;
            StartCoroutine(CrossFadeTo(track, crossFadeTime));
        }

        public void TransitionToCombatMusic() => TransitionToMusicLayer(MusicLayer.Combat, 0.8f);
        public void TransitionToStealthMusic() => TransitionToMusicLayer(MusicLayer.Stealth, 1.2f);
        public void TransitionToBossMusic() => TransitionToMusicLayer(MusicLayer.Boss, 0.5f);
        public void PlayAmbienceLayer() => TransitionToMusicLayer(MusicLayer.Exploration, 2f);

        private IEnumerator CrossFadeTo(MusicTrack newTrack, float duration)
        {
            _isCrossFading = true;

            var incoming = _inactiveMusic;
            var outgoing = _activeMusic;

            incoming.clip = newTrack.Clip;
            incoming.volume = 0f;
            incoming.loop = newTrack.Loop;
            incoming.Play();

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                outgoing.volume = Mathf.Lerp(outgoing.volume, 0f, t);
                incoming.volume = Mathf.Lerp(0f, newTrack.Volume, t);
                yield return null;
            }

            outgoing.Stop();
            _musicSourceAActive = !_musicSourceAActive;
            _isCrossFading = false;
        }

        public void PlaySFX(string sfxId, Vector3 position, float volumeScale = 1f)
        {
            if (!_sfxLookup.TryGetValue(sfxId, out var clip)) return;
            AudioSource.PlayClipAtPoint(clip, position, volumeScale);
        }

        public void PlayOneShot(AudioClip clip, Vector3 position)
        {
            if (clip == null) return;
            AudioSource.PlayClipAtPoint(clip, position);
        }

        public void PlayFormSpecificAudio(Shapeshifting.AnimalForm form)
        {
            AudioClip[] clips = form switch
            {
                Shapeshifting.AnimalForm.Tiger => thavil,
                Shapeshifting.AnimalForm.Eagle => nadaswaramClips,
                Shapeshifting.AnimalForm.Snake => udukkai,
                _ => veena
            };

            if (clips != null && clips.Length > 0)
            {
                var clip = clips[UnityEngine.Random.Range(0, clips.Length)];
                sfxSource.PlayOneShot(clip, 0.7f);
            }
        }

        public void PlayAmbienceForRegion(string regionId)
        {
            // Load and play region-specific ambience
            var clip = Resources.Load<AudioClip>($"Audio/Ambience/{regionId}");
            if (clip != null)
            {
                ambienceSource.clip = clip;
                ambienceSource.loop = true;
                ambienceSource.Play();
            }
        }

        public void StopMusic(float fadeTime = 1f) => StartCoroutine(FadeOut(_activeMusic, fadeTime));

        private IEnumerator FadeOut(AudioSource source, float duration)
        {
            float startVolume = source.volume;
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                source.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
                yield return null;
            }
            source.Stop();
        }

        [Serializable]
        private struct NamedAudioClip
        {
            public string Name;
            public AudioClip Clip;
        }
    }
}
