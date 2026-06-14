using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace Maruvan.World
{
    /// <summary>
    /// Drives HDRP Volume parameters for each Western Ghats zone.
    /// Attach to a GameObject that also has a Global Volume component
    /// with Fog, ColorAdjustments, Bloom, AmbientOcclusion, and DepthOfField overrides enabled.
    /// </summary>
    [RequireComponent(typeof(Volume))]
    public sealed class WesternGhatsAtmosphere : MonoBehaviour
    {
        public enum ForestZone
        {
            SholaForest,      // Image 1 — misty eucalyptus, soft diffuse green light
            CliffEscarpment,  // Image 2 — orange rock face, partial cloud cover
            ValleyOverlook,   // Image 3 — layered mist across deep valley
            RootForest,       // Image 4 — dark canopy, dappled shafts, dense AO
            MistySpires       // Image 5 — cloud-wrapped granite pinnacles
        }

        [SerializeField] private ForestZone startingZone = ForestZone.SholaForest;
        [SerializeField] private float transitionDuration = 4f;

        private Volume _volume;
        private ForestZone _current;
        private Coroutine _activeTransition;

        // ── Presets derived from image colour/depth analysis ─────────────────

        private static readonly AtmospherePreset[] Presets =
        {
            // SholaForest — tall pale trunks, mist sitting at 5–30 m, green cast
            new AtmospherePreset
            {
                FogAttenuation  = 180f,
                FogMaxHeight    = 600f,
                FogAlbedo       = new Color(0.78f, 0.88f, 0.75f),
                MeanFreePath    = 90f,
                Anisotropy      = 0.65f,
                Saturation      = 18f,
                ColorFilter     = new Color(0.92f, 1.00f, 0.88f),
                BloomIntensity  = 0.25f,
                AoIntensity     = 0.65f,
                FocusDistance   = 40f
            },

            // CliffEscarpment — wide open, orange-grey rock, cloud above 1200 m
            new AtmospherePreset
            {
                FogAttenuation  = 600f,
                FogMaxHeight    = 1200f,
                FogAlbedo       = new Color(0.85f, 0.88f, 0.82f),
                MeanFreePath    = 200f,
                Anisotropy      = 0.50f,
                Saturation      = 12f,
                ColorFilter     = Color.white,
                BloomIntensity  = 0.15f,
                AoIntensity     = 0.50f,
                FocusDistance   = 80f
            },

            // ValleyOverlook — cool blue-green haze, infinite depth, horizon fog
            new AtmospherePreset
            {
                FogAttenuation  = 300f,
                FogMaxHeight    = 2000f,
                FogAlbedo       = new Color(0.75f, 0.82f, 0.78f),
                MeanFreePath    = 150f,
                Anisotropy      = 0.70f,
                Saturation      = 15f,
                ColorFilter     = new Color(0.90f, 0.95f, 1.00f),
                BloomIntensity  = 0.20f,
                AoIntensity     = 0.40f,
                FocusDistance   = 120f
            },

            // RootForest — close canopy, very dense AO, tight fog, dappled bloom
            new AtmospherePreset
            {
                FogAttenuation  = 80f,
                FogMaxHeight    = 200f,
                FogAlbedo       = new Color(0.55f, 0.62f, 0.50f),
                MeanFreePath    = 50f,
                Anisotropy      = 0.40f,
                Saturation      = 8f,
                ColorFilter     = new Color(0.85f, 0.92f, 0.78f),
                BloomIntensity  = 0.35f,
                AoIntensity     = 0.85f,
                FocusDistance   = 20f
            },

            // MistySpires — near-white fog, high anisotropy (forward scatter), desaturated
            new AtmospherePreset
            {
                FogAttenuation  = 120f,
                FogMaxHeight    = 3000f,
                FogAlbedo       = new Color(0.88f, 0.92f, 0.95f),
                MeanFreePath    = 60f,
                Anisotropy      = 0.80f,
                Saturation      = 5f,
                ColorFilter     = new Color(0.90f, 0.95f, 1.00f),
                BloomIntensity  = 0.40f,
                AoIntensity     = 0.30f,
                FocusDistance   = 60f
            }
        };

        // ── Unity lifecycle ───────────────────────────────────────────────────

        private void Awake()
        {
            _volume = GetComponent<Volume>();
            _current = startingZone;
            Apply(Presets[(int)_current]);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!Application.isPlaying) return;
            _current = startingZone;
            Apply(Presets[(int)_current]);
        }
#endif

        // ── Public API ────────────────────────────────────────────────────────

        public void TransitionTo(ForestZone target)
        {
            if (_activeTransition != null) StopCoroutine(_activeTransition);
            _activeTransition = StartCoroutine(DoTransition(_current, target));
        }

        public void SetImmediate(ForestZone target)
        {
            if (_activeTransition != null) StopCoroutine(_activeTransition);
            _current = target;
            Apply(Presets[(int)_current]);
        }

        // ── Internal ──────────────────────────────────────────────────────────

        private IEnumerator DoTransition(ForestZone from, ForestZone to)
        {
            var a = Presets[(int)from];
            var b = Presets[(int)to];
            float elapsed = 0f;

            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                Apply(AtmospherePreset.Lerp(a, b, elapsed / transitionDuration));
                yield return null;
            }

            _current = to;
            Apply(b);
            _activeTransition = null;
        }

        private void Apply(AtmospherePreset p)
        {
            if (_volume.profile.TryGet<Fog>(out var fog))
            {
                fog.enabled.Override(true);
                fog.enableVolumetricFog.Override(true);
                fog.fogAttenuationDistance.Override(p.FogAttenuation);
                fog.maximumHeight.Override(p.FogMaxHeight);
                fog.albedo.Override(p.FogAlbedo);
                fog.meanFreePath.Override(p.MeanFreePath);
                fog.anisotropy.Override(p.Anisotropy);
            }

            if (_volume.profile.TryGet<ColorAdjustments>(out var ca))
            {
                ca.saturation.Override(p.Saturation);
                ca.colorFilter.Override(p.ColorFilter);
            }

            if (_volume.profile.TryGet<Bloom>(out var bloom))
                bloom.intensity.Override(p.BloomIntensity);

            if (_volume.profile.TryGet<AmbientOcclusion>(out var ao))
                ao.intensity.Override(p.AoIntensity);

            if (_volume.profile.TryGet<DepthOfField>(out var dof))
                dof.focusDistance.Override(p.FocusDistance);
        }

        // ── Preset data ───────────────────────────────────────────────────────

        private sealed class AtmospherePreset
        {
            public float FogAttenuation;
            public float FogMaxHeight;
            public Color FogAlbedo;
            public float MeanFreePath;
            public float Anisotropy;
            public float Saturation;
            public Color ColorFilter;
            public float BloomIntensity;
            public float AoIntensity;
            public float FocusDistance;

            public static AtmospherePreset Lerp(AtmospherePreset a, AtmospherePreset b, float t) => new()
            {
                FogAttenuation = Mathf.Lerp(a.FogAttenuation, b.FogAttenuation, t),
                FogMaxHeight   = Mathf.Lerp(a.FogMaxHeight,   b.FogMaxHeight,   t),
                FogAlbedo      = Color.Lerp(a.FogAlbedo,      b.FogAlbedo,      t),
                MeanFreePath   = Mathf.Lerp(a.MeanFreePath,   b.MeanFreePath,   t),
                Anisotropy     = Mathf.Lerp(a.Anisotropy,     b.Anisotropy,     t),
                Saturation     = Mathf.Lerp(a.Saturation,     b.Saturation,     t),
                ColorFilter    = Color.Lerp(a.ColorFilter,    b.ColorFilter,    t),
                BloomIntensity = Mathf.Lerp(a.BloomIntensity, b.BloomIntensity, t),
                AoIntensity    = Mathf.Lerp(a.AoIntensity,    b.AoIntensity,    t),
                FocusDistance  = Mathf.Lerp(a.FocusDistance,  b.FocusDistance,  t)
            };
        }
    }
}
