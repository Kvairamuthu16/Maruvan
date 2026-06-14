using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Maruvan.Core;
using Maruvan.Combat;
using Maruvan.Stealth;
using Maruvan.Shapeshifting;

namespace Maruvan.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerStats))]
    [RequireComponent(typeof(ShapeshiftingSystem))]
    [RequireComponent(typeof(CombatController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 4f;
        [SerializeField] private float runSpeed = 7f;
        [SerializeField] private float crouchSpeed = 2f;
        [SerializeField] private float jumpForce = 5f;
        [SerializeField] private float gravityMultiplier = 2.5f;
        [SerializeField] private float rotationSmoothTime = 0.12f;
        [SerializeField] private float slopeLimit = 45f;

        [Header("Parkour")]
        [SerializeField] private float parkourVaultHeight = 1.8f;
        [SerializeField] private float wallRunDuration = 1.5f;
        [SerializeField] private float ledgeGrabReach = 0.6f;
        [SerializeField] private LayerMask parkourLayers;

        [Header("Camera")]
        [SerializeField] private Transform cameraTarget;
        [SerializeField] private float cameraFOVDefault = 65f;
        [SerializeField] private float cameraFOVSprint = 72f;

        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private Transform groundCheck;
        [SerializeField] private LayerMask groundLayers;
        [SerializeField] private AudioSource footstepSource;

        private CharacterController _characterController;
        private PlayerStats _stats;
        private ShapeshiftingSystem _shapeshifting;
        private CombatController _combat;
        private StealthSystem _stealth;

        private Vector2 _moveInput;
        private Vector2 _lookInput;
        private Vector3 _velocity;
        private float _currentSpeed;
        private float _rotationVelocity;
        private float _verticalVelocity;
        private float _terminalVelocity = -53f;
        private float _wallRunTimer;

        private bool _isGrounded;
        private bool _isCrouching;
        private bool _isRunning;
        private bool _isWallRunning;
        private bool _isHanging;
        private bool _inputEnabled = true;
        private bool _combatEnabled = true;

        // Animator hash IDs
        private static readonly int AnimSpeed = Animator.StringToHash("Speed");
        private static readonly int AnimGrounded = Animator.StringToHash("Grounded");
        private static readonly int AnimCrouching = Animator.StringToHash("Crouching");
        private static readonly int AnimJump = Animator.StringToHash("Jump");
        private static readonly int AnimFreeFall = Animator.StringToHash("FreeFall");

        public event Action OnJumped;
        public event Action<Vector3> OnLanded;
        public bool IsGrounded => _isGrounded;
        public bool IsCrouching => _isCrouching;
        public bool IsRunning => _isRunning;
        public Vector3 Velocity => _characterController.velocity;

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            _stats = GetComponent<PlayerStats>();
            _shapeshifting = GetComponent<ShapeshiftingSystem>();
            _combat = GetComponent<CombatController>();
            _stealth = GetComponent<StealthSystem>();

            _currentSpeed = walkSpeed;
        }

        private void Update()
        {
            if (!_inputEnabled) return;

            CheckGrounded();
            ApplyGravity();
            HandleMovement();
            HandleParkour();
            UpdateAnimator();
        }

        private void CheckGrounded()
        {
            bool wasGrounded = _isGrounded;
            _isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayers, QueryTriggerInteraction.Ignore);

            if (!wasGrounded && _isGrounded)
                OnLanded?.Invoke(transform.position);
        }

        private void ApplyGravity()
        {
            if (_isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = -2f;

            if (_verticalVelocity > _terminalVelocity)
                _verticalVelocity += Physics.gravity.y * gravityMultiplier * Time.deltaTime;
        }

        private void HandleMovement()
        {
            if (_isHanging) return;

            float targetSpeed = _isCrouching ? crouchSpeed :
                               _isRunning ? runSpeed * _stats.SpeedMultiplier : walkSpeed;

            _currentSpeed = Mathf.Lerp(_currentSpeed, targetSpeed, Time.deltaTime * 10f);

            Vector3 inputDirection = new Vector3(_moveInput.x, 0f, _moveInput.y).normalized;

            if (inputDirection.magnitude >= 0.1f)
            {
                float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg +
                                    Camera.main.transform.eulerAngles.y;
                float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _rotationVelocity, rotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, angle, 0f);

                Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
                _characterController.Move(moveDirection.normalized * (_currentSpeed * Time.deltaTime));
            }

            _velocity.y = _verticalVelocity;
            _characterController.Move(_velocity * Time.deltaTime);
        }

        private void HandleParkour()
        {
            CheckWallRun();
            CheckLedgeGrab();
            CheckVaultOpportunity();
        }

        private void CheckWallRun()
        {
            if (!_isRunning || _isGrounded || _isHanging) return;

            RaycastHit hitLeft, hitRight;
            bool wallLeft = Physics.Raycast(transform.position, -transform.right, out hitLeft, 0.7f, parkourLayers);
            bool wallRight = Physics.Raycast(transform.position, transform.right, out hitRight, 0.7f, parkourLayers);

            if ((wallLeft || wallRight) && !_isWallRunning)
            {
                _isWallRunning = true;
                _wallRunTimer = wallRunDuration;
                _verticalVelocity = 0f;
                animator.SetBool("WallRunning", true);
            }

            if (_isWallRunning)
            {
                _wallRunTimer -= Time.deltaTime;
                if (_wallRunTimer <= 0f || _isGrounded || (!wallLeft && !wallRight))
                {
                    _isWallRunning = false;
                    animator.SetBool("WallRunning", false);
                }
                else
                {
                    _verticalVelocity = Mathf.Lerp(_verticalVelocity, 0f, Time.deltaTime * 3f);
                }
            }
        }

        private void CheckLedgeGrab()
        {
            if (_isGrounded || _isHanging || _verticalVelocity > 0) return;

            RaycastHit hit;
            Vector3 checkOrigin = transform.position + Vector3.up * 1.8f;

            if (Physics.Raycast(checkOrigin, transform.forward, out hit, ledgeGrabReach, parkourLayers))
            {
                if (hit.normal.y < 0.1f)
                {
                    RaycastHit topHit;
                    if (!Physics.Raycast(hit.point + Vector3.up * 0.5f, Vector3.down, out topHit, 0.6f, parkourLayers))
                    {
                        InitiateLedgeGrab(hit.point);
                    }
                }
            }
        }

        private void InitiateLedgeGrab(Vector3 ledgePoint)
        {
            _isHanging = true;
            _verticalVelocity = 0f;
            animator.SetBool("Hanging", true);
        }

        public void ReleaseLedgeGrab(bool climbUp)
        {
            _isHanging = false;
            animator.SetBool("Hanging", false);

            if (climbUp)
            {
                animator.SetTrigger("ClimbUp");
                StartCoroutine(DelayedEnableMovement(0.8f));
            }
        }

        private System.Collections.IEnumerator DelayedEnableMovement(float delay)
        {
            _inputEnabled = false;
            yield return new WaitForSeconds(delay);
            _inputEnabled = true;
        }

        private void CheckVaultOpportunity()
        {
            if (!_isRunning || !_isGrounded) return;

            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up * 0.5f, transform.forward, out hit, 1.2f, parkourLayers))
            {
                if (hit.collider.bounds.size.y <= parkourVaultHeight)
                    animator.SetTrigger("Vault");
            }
        }

        private void UpdateAnimator()
        {
            float speed = new Vector3(_characterController.velocity.x, 0, _characterController.velocity.z).magnitude;
            animator.SetFloat(AnimSpeed, speed, 0.1f, Time.deltaTime);
            animator.SetBool(AnimGrounded, _isGrounded);
            animator.SetBool(AnimCrouching, _isCrouching);
            animator.SetBool(AnimFreeFall, _verticalVelocity < -5f && !_isGrounded);
        }

        // Input System callbacks
        public void OnMove(InputValue value) => _moveInput = _inputEnabled ? value.Get<Vector2>() : Vector2.zero;
        public void OnLook(InputValue value) => _lookInput = value.Get<Vector2>();
        public void OnSprint(InputValue value) => _isRunning = value.isPressed;
        public void OnCrouch(InputValue value) => _isCrouching = !_isCrouching;

        public void OnJump(InputValue value)
        {
            if (!_inputEnabled) return;

            if (_isHanging) { ReleaseLedgeGrab(true); return; }

            if (_isGrounded)
            {
                _verticalVelocity = Mathf.Sqrt(jumpForce * -2f * Physics.gravity.y * gravityMultiplier);
                animator.SetTrigger(AnimJump);
                OnJumped?.Invoke();
            }
        }

        public void OnTransform(InputValue value)
        {
            if (!_inputEnabled || !value.isPressed) return;
            _shapeshifting?.OpenTransformWheel();
        }

        public void OnAttack(InputValue value)
        {
            if (!_inputEnabled || !_combatEnabled) return;
            if (value.isPressed) _combat?.InputLightAttack();
        }

        public void OnHeavyAttack(InputValue value)
        {
            if (!_inputEnabled || !_combatEnabled) return;
            if (value.isPressed) _combat?.InputHeavyAttack();
        }

        public void OnDodge(InputValue value)
        {
            if (!_inputEnabled) return;
            if (value.isPressed) _combat?.InputDodge();
        }

        public void OnParry(InputValue value)
        {
            if (!_inputEnabled || !_combatEnabled) return;
            if (value.isPressed) _combat?.InputParry();
        }

        public void OnSiddharSense(InputValue value) { }

        public void EnableInput(bool enabled) => _inputEnabled = enabled;
        public void EnableCombat(bool enabled) => _combatEnabled = enabled;
    }
}
