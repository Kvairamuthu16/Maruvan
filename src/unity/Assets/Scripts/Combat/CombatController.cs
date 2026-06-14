using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Maruvan.Core;
using Maruvan.Player;
using Maruvan.Shapeshifting;
using Maruvan.Audio;

namespace Maruvan.Combat
{
    public enum CombatState
    {
        Idle,
        Attacking,
        Parrying,
        Dodging,
        Staggered,
        Finisher,
        Dead
    }

    public sealed class CombatController : MonoBehaviour
    {
        [Header("Attack")]
        [SerializeField] private float lightAttackDamage = 15f;
        [SerializeField] private float heavyAttackDamage = 40f;
        [SerializeField] private float magicalAttackDamage = 55f;
        [SerializeField] private float attackRange = 1.8f;
        [SerializeField] private float heavyAttackChargeTime = 0.6f;
        [SerializeField] private LayerMask enemyLayers;

        [Header("Parry")]
        [SerializeField] private float parryWindow = 0.2f;
        [SerializeField] private float perfectParryWindow = 0.08f;
        [SerializeField] private float parryStunDuration = 2.0f;
        [SerializeField] private float perfectParryDamageMultiplier = 2.5f;

        [Header("Dodge")]
        [SerializeField] private float dodgeDistance = 3f;
        [SerializeField] private float dodgeDuration = 0.4f;
        [SerializeField] private float dodgeCooldown = 0.6f;
        [SerializeField] private AnimationCurve dodgeCurve;

        [Header("Combo System")]
        [SerializeField] private float comboInputWindow = 0.8f;
        [SerializeField] private int maxComboLength = 5;
        [SerializeField] private List<ComboDefinition> humanCombos;

        [Header("References")]
        [SerializeField] private Transform attackOrigin;
        [SerializeField] private Animator animator;
        [SerializeField] private TrailRenderer attackTrail;

        private PlayerStats _stats;
        private ShapeshiftingSystem _shapeshifting;
        private CharacterController _characterController;

        private CombatState _state = CombatState.Idle;
        private int _currentComboStep;
        private float _comboResetTimer;
        private float _dodgeCooldownTimer;
        private bool _parryInputActive;
        private float _parryActiveTimer;
        private bool _isChargingHeavy;
        private float _heavyChargeTimer;

        private readonly Queue<string> _inputBuffer = new();
        private const int InputBufferMax = 3;

        public CombatState State => _state;
        public int CurrentCombo => _currentComboStep;

        public event Action<float> OnDamageDealt;
        public event Action OnComboCompleted;
        public event Action OnPerfectParry;
        public event Action OnDodge;

        private static readonly int AnimAttack = Animator.StringToHash("Attack");
        private static readonly int AnimComboStep = Animator.StringToHash("ComboStep");
        private static readonly int AnimParry = Animator.StringToHash("Parry");
        private static readonly int AnimDodge = Animator.StringToHash("Dodge");
        private static readonly int AnimHeavyAttack = Animator.StringToHash("HeavyAttack");
        private static readonly int AnimFinisher = Animator.StringToHash("Finisher");

        private void Awake()
        {
            _stats = GetComponent<PlayerStats>();
            _shapeshifting = GetComponent<ShapeshiftingSystem>();
            _characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            UpdateComboTimer();
            UpdateParryWindow();
            UpdateHeavyCharge();
            UpdateDodgeCooldown();
        }

        private void UpdateComboTimer()
        {
            if (_currentComboStep <= 0) return;

            _comboResetTimer -= Time.deltaTime;
            if (_comboResetTimer <= 0)
                ResetCombo();
        }

        private void UpdateParryWindow()
        {
            if (!_parryInputActive) return;
            _parryActiveTimer -= Time.deltaTime;
            if (_parryActiveTimer <= 0)
            {
                _parryInputActive = false;
                animator.SetBool("ParryActive", false);
            }
        }

        private void UpdateHeavyCharge()
        {
            if (!_isChargingHeavy) return;
            _heavyChargeTimer += Time.deltaTime;
        }

        private void UpdateDodgeCooldown()
        {
            if (_dodgeCooldownTimer > 0)
                _dodgeCooldownTimer -= Time.deltaTime;
        }

        public void InputLightAttack()
        {
            if (_state is CombatState.Dead or CombatState.Finisher) return;
            if (_state == CombatState.Dodging) return;

            BufferInput("light");
            TryExecuteAttack();
        }

        public void InputHeavyAttack()
        {
            if (_state is CombatState.Dead or CombatState.Finisher) return;
            _isChargingHeavy = true;
            _heavyChargeTimer = 0;
        }

        public void InputHeavyAttackRelease()
        {
            if (!_isChargingHeavy) return;
            _isChargingHeavy = false;

            bool isCharged = _heavyChargeTimer >= heavyAttackChargeTime;
            ExecuteHeavyAttack(isCharged);
        }

        public void InputParry()
        {
            if (_state is CombatState.Dead or CombatState.Dodging or CombatState.Attacking) return;

            _parryInputActive = true;
            _parryActiveTimer = parryWindow;
            animator.SetBool("ParryActive", true);
            animator.SetTrigger(AnimParry);
        }

        public void InputDodge()
        {
            if (_state == CombatState.Dead) return;
            if (_dodgeCooldownTimer > 0) return;

            StartCoroutine(PerformDodge());
        }

        private void TryExecuteAttack()
        {
            if (_state == CombatState.Attacking) return;

            _comboResetTimer = comboInputWindow;
            _currentComboStep = Mathf.Min(_currentComboStep + 1, maxComboLength);

            ExecuteLightAttack(_currentComboStep);
        }

        private void ExecuteLightAttack(int comboStep)
        {
            _state = CombatState.Attacking;
            animator.SetInteger(AnimComboStep, comboStep);
            animator.SetTrigger(AnimAttack);

            float damage = CalculateDamage(lightAttackDamage, comboStep);
            StartCoroutine(ApplyAttackDamage(damage, 0.3f));

            if (comboStep >= maxComboLength)
                StartCoroutine(TriggerComboFinisher());
        }

        private void ExecuteHeavyAttack(bool fullCharge)
        {
            _state = CombatState.Attacking;
            float damage = fullCharge ? heavyAttackDamage * 1.5f : heavyAttackDamage;
            animator.SetTrigger(AnimHeavyAttack);

            StartCoroutine(ApplyAttackDamage(damage, 0.5f));
            ResetCombo();
        }

        private IEnumerator ApplyAttackDamage(float damage, float delay)
        {
            yield return new WaitForSeconds(delay);

            Collider[] hits = Physics.OverlapSphere(attackOrigin.position, attackRange, enemyLayers);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<IDamageable>(out var damageable))
                {
                    float finalDamage = damage * _stats.DamageMultiplier;
                    damageable.TakeDamage(finalDamage, transform.position);
                    OnDamageDealt?.Invoke(finalDamage);

                    GameManager.Instance?.analyticsService?.TrackEvent("damage_dealt",
                        finalDamage.ToString("F0"));
                }
            }

            _state = CombatState.Idle;
        }

        private IEnumerator TriggerComboFinisher()
        {
            yield return new WaitForSeconds(0.1f);
            _state = CombatState.Finisher;
            animator.SetTrigger(AnimFinisher);

            float finisherDamage = lightAttackDamage * 3f * _stats.DamageMultiplier;
            yield return ApplyAttackDamage(finisherDamage, 0.4f);

            OnComboCompleted?.Invoke();
            ResetCombo();
            _state = CombatState.Idle;
        }

        private IEnumerator PerformDodge()
        {
            _state = CombatState.Dodging;
            _dodgeCooldownTimer = dodgeCooldown;

            Vector3 dodgeDir = transform.forward;
            if (Input.GetKey(KeyCode.A)) dodgeDir = -transform.right;
            if (Input.GetKey(KeyCode.D)) dodgeDir = transform.right;
            if (Input.GetKey(KeyCode.S)) dodgeDir = -transform.forward;

            animator.SetTrigger(AnimDodge);
            OnDodge?.Invoke();

            float elapsed = 0;
            Vector3 startPos = transform.position;
            Vector3 targetPos = transform.position + dodgeDir * dodgeDistance;

            while (elapsed < dodgeDuration)
            {
                elapsed += Time.deltaTime;
                float t = dodgeCurve.Evaluate(elapsed / dodgeDuration);
                _characterController.Move((targetPos - startPos) * t * Time.deltaTime / dodgeDuration);
                yield return null;
            }

            _state = CombatState.Idle;
        }

        // Called by enemy attack system when an attack is incoming
        public bool TryParry(float incomingDamage, Vector3 attackOriginPos)
        {
            if (!_parryInputActive) return false;

            float timingQuality = 1f - (_parryActiveTimer / parryWindow);
            bool isPerfect = timingQuality >= (1f - perfectParryWindow / parryWindow);

            if (isPerfect)
            {
                float counterDamage = incomingDamage * perfectParryDamageMultiplier;
                animator.SetTrigger("PerfectParry");
                OnPerfectParry?.Invoke();
                AudioManager.Instance?.PlaySFX("perfect_parry", transform.position);
                return true;
            }

            animator.SetTrigger("Parry");
            return true;
        }

        public bool IsInvincible() => _state == CombatState.Dodging;

        private float CalculateDamage(float baseDamage, int comboStep)
        {
            float comboMultiplier = 1f + (comboStep - 1) * 0.15f;
            float formMultiplier = GetFormDamageMultiplier();
            return baseDamage * comboMultiplier * formMultiplier * _stats.DamageMultiplier;
        }

        private float GetFormDamageMultiplier()
        {
            return _shapeshifting?.CurrentForm switch
            {
                AnimalForm.Tiger => 1.8f,
                AnimalForm.Yali => 2.5f,
                AnimalForm.Elephant => 2.2f,
                AnimalForm.Wolf => 1.4f,
                AnimalForm.Garuda => 1.6f,
                _ => 1.0f
            };
        }

        private void ResetCombo()
        {
            _currentComboStep = 0;
            _comboResetTimer = 0;
        }

        private void BufferInput(string input)
        {
            if (_inputBuffer.Count >= InputBufferMax)
                _inputBuffer.Dequeue();
            _inputBuffer.Enqueue(input);
        }

        public void SetState(CombatState state) => _state = state;

        private void OnDrawGizmosSelected()
        {
            if (attackOrigin == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackOrigin.position, attackRange);
        }
    }

    public interface IDamageable
    {
        void TakeDamage(float damage, Vector3 sourcePosition);
        bool IsAlive { get; }
    }
}
