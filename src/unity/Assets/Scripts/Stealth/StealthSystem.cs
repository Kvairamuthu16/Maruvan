using System;
using System.Collections.Generic;
using UnityEngine;
using Maruvan.Shapeshifting;
using Maruvan.AI;

namespace Maruvan.Stealth
{
    public enum StealthLevel
    {
        Hidden,
        Detected,
        Spotted,
        Compromised
    }

    public sealed class StealthSystem : MonoBehaviour
    {
        [Header("Detection Settings")]
        [SerializeField] private float hiddenThreshold = 0f;
        [SerializeField] private float detectedThreshold = 30f;
        [SerializeField] private float spottedThreshold = 70f;
        [SerializeField] private float detectionDecayRate = 15f;

        [Header("Noise")]
        [SerializeField] private float walkNoiseRadius = 8f;
        [SerializeField] private float runNoiseRadius = 15f;
        [SerializeField] private float crouchNoiseRadius = 3f;
        [SerializeField] private float landingNoiseRadius = 12f;

        [Header("Disguise")]
        [SerializeField] private float disguiseSuspicionCap = 40f;
        [SerializeField] private LayerMask npcLayer;

        [Header("References")]
        [SerializeField] private Renderer[] playerRenderers;
        [SerializeField] private Material hiddenMaterial;

        private ShapeshiftingSystem _shapeshifting;
        private CharacterController _characterController;

        private StealthLevel _stealthLevel = StealthLevel.Hidden;
        private float _detectionValue;
        private bool _isDisguised;
        private string _currentDisguiseId;
        private float _disguiseSuspicion;

        // Tracking active detecting enemies
        private readonly List<EnemyAIController> _detectingEnemies = new();

        public StealthLevel CurrentStealthLevel => _stealthLevel;
        public float DetectionValue => _detectionValue;
        public bool IsDisguised => _isDisguised;

        public event Action<StealthLevel> OnStealthLevelChanged;
        public event Action OnDisguiseBlown;

        private void Awake()
        {
            _shapeshifting = GetComponent<ShapeshiftingSystem>();
            _characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            UpdateDetectionValue();
            UpdateStealthLevel();
            EmitNoise();
        }

        private void UpdateDetectionValue()
        {
            if (_detectingEnemies.Count == 0)
            {
                _detectionValue = Mathf.Max(0, _detectionValue - detectionDecayRate * Time.deltaTime);
                return;
            }

            // Detection is set by enemy AI — this just caps/floors it
            _detectionValue = Mathf.Clamp(_detectionValue, 0, 100);
        }

        private void UpdateStealthLevel()
        {
            StealthLevel newLevel;

            if (_detectionValue <= hiddenThreshold)
                newLevel = StealthLevel.Hidden;
            else if (_detectionValue < detectedThreshold)
                newLevel = StealthLevel.Detected;
            else if (_detectionValue < spottedThreshold)
                newLevel = StealthLevel.Spotted;
            else
                newLevel = StealthLevel.Compromised;

            if (newLevel != _stealthLevel)
            {
                _stealthLevel = newLevel;
                OnStealthLevelChanged?.Invoke(_stealthLevel);
            }
        }

        private void EmitNoise()
        {
            if (_characterController == null) return;

            float speed = _characterController.velocity.magnitude;
            float noiseRadius = 0f;

            if (speed > 5f) noiseRadius = runNoiseRadius;
            else if (speed > 0.1f) noiseRadius = walkNoiseRadius;

            ApplyFormNoiseMod(ref noiseRadius);

            if (noiseRadius > 0)
                PropagateNoise(transform.position, noiseRadius);
        }

        private void ApplyFormNoiseMod(ref float noise)
        {
            var form = _shapeshifting?.CurrentForm ?? AnimalForm.Human;
            noise *= form switch
            {
                AnimalForm.Snake => 0.1f,
                AnimalForm.Monkey => 0.5f,
                AnimalForm.Tiger => 0.7f,
                AnimalForm.Wolf => 0.6f,
                AnimalForm.Elephant => 3.0f,
                _ => 1.0f
            };
        }

        private void PropagateNoise(Vector3 position, float radius)
        {
            Collider[] nearbyObjects = Physics.OverlapSphere(position, radius, npcLayer);
            foreach (var col in nearbyObjects)
            {
                var enemy = col.GetComponent<EnemyAIController>();
                enemy?.ReceiveAlert(position);
            }
        }

        public void OnLandedFromHeight(float fallHeight)
        {
            if (fallHeight > 3f)
                PropagateNoise(transform.position, landingNoiseRadius * (fallHeight / 3f));
        }

        public bool AttemptDisguise(string disguiseId, int accessLevel)
        {
            if (_isDisguised) return true;

            _isDisguised = true;
            _currentDisguiseId = disguiseId;
            _disguiseSuspicion = 0;

            // Cap detection for this disguise
            _detectionValue = Mathf.Min(_detectionValue, disguiseSuspicionCap);

            return true;
        }

        public void RemoveDisguise()
        {
            _isDisguised = false;
            _currentDisguiseId = null;
        }

        public void RaiseDisguiseSuspicion(float amount)
        {
            if (!_isDisguised) return;
            _disguiseSuspicion += amount;

            if (_disguiseSuspicion >= 100)
            {
                RemoveDisguise();
                OnDisguiseBlown?.Invoke();
            }
        }

        public void RegisterDetectingEnemy(EnemyAIController enemy)
        {
            if (!_detectingEnemies.Contains(enemy))
                _detectingEnemies.Add(enemy);
        }

        public void UnregisterDetectingEnemy(EnemyAIController enemy)
        {
            _detectingEnemies.Remove(enemy);
        }

        public float GetVisibilityModifier()
        {
            float modifier = 1f;

            var form = _shapeshifting?.CurrentForm ?? AnimalForm.Human;
            modifier *= form switch
            {
                AnimalForm.Snake => 0.15f,
                AnimalForm.Eagle => 0.5f,
                AnimalForm.Tiger => 0.6f,
                AnimalForm.Monkey => 0.4f,
                AnimalForm.Wolf => 0.55f,
                AnimalForm.Elephant => 3.0f,
                _ => 1.0f
            };

            return modifier;
        }

        public bool IsInShadow()
        {
            return !Physics.Raycast(transform.position + Vector3.up,
                -Vector3.up + Vector3.forward * 0.1f, 5f,
                LayerMask.GetMask("Terrain", "Architecture"));
        }
    }
}
