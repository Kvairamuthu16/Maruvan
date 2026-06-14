using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Maruvan.Combat;
using Maruvan.Shapeshifting;

namespace Maruvan.AI
{
    public enum AIState
    {
        Idle,
        Patrol,
        Investigate,
        Suspicious,
        Alert,
        Combat,
        Search,
        Return,
        Dead
    }

    public enum EnemyTier
    {
        Grunt,
        Specialist,
        Elite,
        Commander,
        Boss
    }

    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class EnemyAIController : MonoBehaviour, IDamageable
    {
        [Header("Enemy Profile")]
        [SerializeField] private EnemyTier tier;
        [SerializeField] private string enemyId;
        [SerializeField] private float maxHealth = 100f;

        [Header("Patrol")]
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private float patrolWaitTime = 2f;
        [SerializeField] private float patrolSpeed = 2.5f;

        [Header("Detection")]
        [SerializeField] private float visionRange = 15f;
        [SerializeField] private float visionAngle = 45f;
        [SerializeField] private float hearingRange = 8f;
        [SerializeField] private float peripheralRange = 6f;
        [SerializeField] private LayerMask sightBlockers;
        [SerializeField] private LayerMask playerLayer;

        [Header("Combat")]
        [SerializeField] private float attackRange = 2f;
        [SerializeField] private float attackDamage = 15f;
        [SerializeField] private float attackCooldown = 1.5f;
        [SerializeField] private float combatSpeed = 4f;
        [SerializeField] private float combatStopDistance = 1.5f;

        [Header("Alert System")]
        [SerializeField] private float suspicionBuildRate = 25f;
        [SerializeField] private float suspicionDecayRate = 10f;
        [SerializeField] private float alertCooldown = 8f;
        [SerializeField] private float searchDuration = 20f;

        [Header("Communication")]
        [SerializeField] private float communicationRange = 20f;
        [SerializeField] private bool canCallReinforcements;
        [SerializeField] private float reinforcementCallDelay = 3f;

        [Header("Form Reactions")]
        [SerializeField] private AnimalForm[] fearForms;
        [SerializeField] private float fearFleeDistance = 15f;

        private NavMeshAgent _agent;
        private Animator _animator;
        private Transform _player;
        private IDamageable _playerDamageable;

        private AIState _currentState = AIState.Patrol;
        private float _currentHealth;
        private float _suspicionLevel;
        private float _attackCooldownTimer;
        private float _searchTimer;
        private float _alertCooldownTimer;
        private int _currentPatrolIndex;
        private float _patrolWaitTimer;
        private Vector3 _lastKnownPlayerPosition;
        private Vector3 _homePosition;
        private bool _hasLineOfSight;
        private float _stateEnterTime;

        // Memory
        private AnimalForm _lastSeenPlayerForm = AnimalForm.Human;
        private readonly List<EnemyAIController> _nearbyAllies = new();

        public bool IsAlive => _currentHealth > 0;
        public AIState CurrentState => _currentState;
        public float SuspicionLevel => _suspicionLevel;

        public event Action<EnemyAIController> OnDeath;
        public event Action<Vector3> OnPlayerSpotted;

        private static readonly int AnimSpeed = Animator.StringToHash("Speed");
        private static readonly int AnimInCombat = Animator.StringToHash("InCombat");
        private static readonly int AnimDead = Animator.StringToHash("Dead");
        private static readonly int AnimAttack = Animator.StringToHash("Attack");

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _animator = GetComponent<Animator>();
            _currentHealth = maxHealth;
            _homePosition = transform.position;
        }

        private void Start()
        {
            _player = GameObject.FindGameObjectWithTag("Player")?.transform;
            if (_player != null)
                _playerDamageable = _player.GetComponent<IDamageable>();

            EnterState(AIState.Patrol);
            FindNearbyAllies();
        }

        private void Update()
        {
            if (!IsAlive) return;

            PerformDetection();
            UpdateCurrentState();
            UpdateAnimator();
        }

        private void PerformDetection()
        {
            if (_player == null) return;

            _hasLineOfSight = CheckLineOfSight();
            float distance = Vector3.Distance(transform.position, _player.position);
            var playerForm = _player.GetComponent<ShapeshiftingSystem>()?.CurrentForm ?? AnimalForm.Human;

            if (_hasLineOfSight && distance <= visionRange)
            {
                float detectionMultiplier = GetFormDetectionModifier(playerForm);
                float detectionGain = suspicionBuildRate * detectionMultiplier * Time.deltaTime;

                // Closer and in front = faster detection
                float distanceFactor = 1f - (distance / visionRange);
                _suspicionLevel += detectionGain * (1f + distanceFactor);
                _lastKnownPlayerPosition = _player.position;
                _lastSeenPlayerForm = playerForm;
            }
            else if (distance <= hearingRange)
            {
                // Sound-based detection
                float soundLevel = GetPlayerSoundLevel(playerForm);
                _suspicionLevel += soundLevel * Time.deltaTime;
            }
            else
            {
                _suspicionLevel = Mathf.Max(0, _suspicionLevel - suspicionDecayRate * Time.deltaTime);
            }

            _suspicionLevel = Mathf.Clamp(_suspicionLevel, 0, 100);
            EvaluateSuspicion();
        }

        private void EvaluateSuspicion()
        {
            if (_currentState == AIState.Combat || _currentState == AIState.Dead) return;

            if (_suspicionLevel >= 100 && _currentState != AIState.Alert)
            {
                AlertNearbyAllies();
                EnterState(AIState.Alert);
                OnPlayerSpotted?.Invoke(_lastKnownPlayerPosition);
            }
            else if (_suspicionLevel >= 50 && _currentState == AIState.Patrol)
            {
                EnterState(AIState.Suspicious);
            }
            else if (_suspicionLevel >= 25 && _currentState == AIState.Patrol)
            {
                EnterState(AIState.Investigate);
            }
        }

        private void UpdateCurrentState()
        {
            switch (_currentState)
            {
                case AIState.Patrol: StatePatrol(); break;
                case AIState.Investigate: StateInvestigate(); break;
                case AIState.Suspicious: StateSuspicious(); break;
                case AIState.Alert: StateAlert(); break;
                case AIState.Combat: StateCombat(); break;
                case AIState.Search: StateSearch(); break;
                case AIState.Return: StateReturn(); break;
            }
        }

        private void StatePatrol()
        {
            if (patrolPoints.Length == 0)
            {
                _agent.isStopped = true;
                return;
            }

            if (!_agent.pathPending && _agent.remainingDistance < 0.5f)
            {
                _patrolWaitTimer += Time.deltaTime;
                if (_patrolWaitTimer >= patrolWaitTime)
                {
                    _patrolWaitTimer = 0;
                    _currentPatrolIndex = (_currentPatrolIndex + 1) % patrolPoints.Length;
                    _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);
                }
            }
            _agent.speed = patrolSpeed;
        }

        private void StateInvestigate()
        {
            _agent.speed = patrolSpeed * 1.5f;
            _agent.SetDestination(_lastKnownPlayerPosition);

            if (_agent.remainingDistance < 1f)
            {
                LookAround();
                if (Time.time - _stateEnterTime > 5f && _suspicionLevel < 60)
                    EnterState(AIState.Patrol);
            }
        }

        private void StateSuspicious()
        {
            // Slow, careful approach
            _agent.speed = patrolSpeed;
            _agent.SetDestination(_lastKnownPlayerPosition);

            if (_suspicionLevel >= 100)
                EnterState(AIState.Alert);
            else if (_suspicionLevel < 20)
                EnterState(AIState.Patrol);
        }

        private void StateAlert()
        {
            if (_player == null) return;

            float distance = Vector3.Distance(transform.position, _player.position);
            _agent.speed = combatSpeed;

            if (_hasLineOfSight && distance <= attackRange * 1.5f)
            {
                EnterState(AIState.Combat);
            }
            else if (_hasLineOfSight)
            {
                _agent.SetDestination(_player.position);
                _lastKnownPlayerPosition = _player.position;
            }
            else
            {
                _agent.SetDestination(_lastKnownPlayerPosition);
                if (_agent.remainingDistance < 1f)
                    EnterState(AIState.Search);
            }
        }

        private void StateCombat()
        {
            if (_player == null) return;

            float distance = Vector3.Distance(transform.position, _player.position);

            if (!_hasLineOfSight && distance > visionRange * 1.5f)
            {
                EnterState(AIState.Search);
                return;
            }

            // Check if player form causes fear
            var playerForm = _player.GetComponent<ShapeshiftingSystem>()?.CurrentForm ?? AnimalForm.Human;
            if (ShouldFearForm(playerForm))
            {
                Flee();
                return;
            }

            FaceTarget(_player.position);
            _agent.speed = combatSpeed;

            if (distance > combatStopDistance + 0.5f)
                _agent.SetDestination(_player.position);
            else
                _agent.isStopped = true;

            if (_hasLineOfSight && distance <= attackRange)
                TryAttack();

            if (_hasLineOfSight)
                _lastKnownPlayerPosition = _player.position;

            _attackCooldownTimer -= Time.deltaTime;
        }

        private void StateSearch()
        {
            _searchTimer += Time.deltaTime;
            _agent.speed = patrolSpeed * 1.2f;

            if (_agent.remainingDistance < 1f)
            {
                // Search pattern: check nearby positions
                Vector3 searchPoint = _lastKnownPlayerPosition + UnityEngine.Random.insideUnitSphere * 8f;
                searchPoint.y = transform.position.y;
                if (NavMesh.SamplePosition(searchPoint, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                    _agent.SetDestination(hit.position);
            }

            if (_searchTimer >= searchDuration)
                EnterState(AIState.Return);
        }

        private void StateReturn()
        {
            _agent.speed = patrolSpeed;
            _agent.SetDestination(_homePosition);
            _suspicionLevel = 0;

            if (_agent.remainingDistance < 0.5f)
                EnterState(AIState.Patrol);
        }

        private void TryAttack()
        {
            if (_attackCooldownTimer > 0) return;

            _attackCooldownTimer = attackCooldown;
            animator?.SetTrigger(AnimAttack);

            // Notify player's combat system for parry window
            var playerCombat = _player?.GetComponent<CombatController>();
            bool wasParried = playerCombat?.TryParry(attackDamage, transform.position) ?? false;

            if (!wasParried)
                _playerDamageable?.TakeDamage(attackDamage, transform.position);
        }

        private bool CheckLineOfSight()
        {
            if (_player == null) return false;

            Vector3 dirToPlayer = _player.position - transform.position;
            float angle = Vector3.Angle(transform.forward, dirToPlayer);

            if (angle > visionAngle) return false;

            Vector3 eyePos = transform.position + Vector3.up * 1.6f;
            if (Physics.Raycast(eyePos, dirToPlayer.normalized, out RaycastHit hit,
                visionRange, sightBlockers | playerLayer))
            {
                return hit.transform == _player;
            }

            return false;
        }

        private float GetFormDetectionModifier(AnimalForm form)
        {
            return form switch
            {
                AnimalForm.Snake => 0.1f,   // Very hard to spot
                AnimalForm.Eagle => 0.3f,   // Hard at ground level
                AnimalForm.Monkey => 0.4f,  // Blends in temples
                AnimalForm.Tiger => 0.7f,   // Visible but intimidating
                AnimalForm.Elephant => 2.0f, // Impossible to miss
                _ => 1.0f
            };
        }

        private float GetPlayerSoundLevel(AnimalForm form)
        {
            float distanceFactor = 1f - (Vector3.Distance(transform.position, _player.position) / hearingRange);
            return form switch
            {
                AnimalForm.Snake => 1f * distanceFactor,
                AnimalForm.Eagle => 3f * distanceFactor,
                AnimalForm.Human => 8f * distanceFactor,
                AnimalForm.Elephant => 25f * distanceFactor,
                _ => 8f * distanceFactor
            };
        }

        private bool ShouldFearForm(AnimalForm form)
        {
            if (tier == EnemyTier.Elite || tier == EnemyTier.Boss) return false;
            foreach (var fearForm in fearForms)
                if (fearForm == form) return true;
            return false;
        }

        private void Flee()
        {
            Vector3 fleeDir = (transform.position - _player.position).normalized;
            Vector3 fleeTarget = transform.position + fleeDir * fearFleeDistance;
            if (NavMesh.SamplePosition(fleeTarget, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                _agent.SetDestination(hit.position);
        }

        private void AlertNearbyAllies()
        {
            foreach (var ally in _nearbyAllies)
            {
                if (ally == null || !ally.IsAlive) continue;
                ally.ReceiveAlert(_lastKnownPlayerPosition);
            }

            if (canCallReinforcements)
                StartCoroutine(CallReinforcements());
        }

        public void ReceiveAlert(Vector3 alertPosition)
        {
            _lastKnownPlayerPosition = alertPosition;
            if (_currentState is AIState.Patrol or AIState.Idle)
                EnterState(AIState.Alert);
        }

        private IEnumerator CallReinforcements()
        {
            yield return new WaitForSeconds(reinforcementCallDelay);
            // Trigger spawn system
            GetComponentInParent<SpawnSystem>()?.RequestReinforcements(transform.position);
        }

        private void FindNearbyAllies()
        {
            var colliders = Physics.OverlapSphere(transform.position, communicationRange);
            foreach (var c in colliders)
            {
                var ally = c.GetComponent<EnemyAIController>();
                if (ally != null && ally != this)
                    _nearbyAllies.Add(ally);
            }
        }

        private void FaceTarget(Vector3 target)
        {
            Vector3 dir = (target - transform.position);
            dir.y = 0;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
        }

        private void LookAround()
        {
            // Trigger look-around animation
            animator?.SetTrigger("LookAround");
        }

        private void EnterState(AIState newState)
        {
            _currentState = newState;
            _stateEnterTime = Time.time;

            switch (newState)
            {
                case AIState.Patrol:
                    _agent.isStopped = false;
                    _searchTimer = 0;
                    break;
                case AIState.Combat:
                    _agent.isStopped = false;
                    _agent.stoppingDistance = combatStopDistance;
                    break;
                case AIState.Search:
                    _searchTimer = 0;
                    break;
            }
        }

        private void UpdateAnimator()
        {
            float speed = _agent.velocity.magnitude;
            animator?.SetFloat(AnimSpeed, speed);
            animator?.SetBool(AnimInCombat, _currentState == AIState.Combat);
        }

        public void TakeDamage(float damage, Vector3 sourcePosition)
        {
            if (!IsAlive) return;

            _currentHealth -= damage;
            animator?.SetTrigger("Hit");

            // React to being hit
            _lastKnownPlayerPosition = sourcePosition;
            if (_currentState is AIState.Patrol or AIState.Idle or AIState.Investigate)
            {
                _suspicionLevel = 100;
                EnterState(AIState.Alert);
            }

            if (_currentHealth <= 0)
                Die();
        }

        private void Die()
        {
            _currentState = AIState.Dead;
            _agent.isStopped = true;
            _agent.enabled = false;
            animator?.SetTrigger(AnimDead);

            GetComponent<Collider>().enabled = false;

            OnDeath?.Invoke(this);
            GameManager.Instance?.analyticsService?.TrackEvent("enemy_defeated", enemyId);

            Destroy(gameObject, 10f);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, visionRange);
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, hearingRange);

            Vector3 fwd = transform.forward;
            Quaternion leftRot = Quaternion.AngleAxis(-visionAngle, Vector3.up);
            Quaternion rightRot = Quaternion.AngleAxis(visionAngle, Vector3.up);
            Gizmos.color = Color.green;
            Gizmos.DrawRay(transform.position, leftRot * fwd * visionRange);
            Gizmos.DrawRay(transform.position, rightRot * fwd * visionRange);
        }
    }
}
