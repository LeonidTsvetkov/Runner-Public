using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner.Deprecated
{
    public class PlayerMovement : NetworkBehaviour
    {
        public event Action Landed;
        public event Action Jumped;

        [SerializeField]
        private Transform _orientation;
        [SerializeField]
        private LayerMask _groundMask;
        [SerializeField]
        private float _groundRaycastDistance = 0.01f;
        [SerializeField]
        private float _moveSpeed = 1f;
        [SerializeField]
        private float _moveSmoothing = 0.05f;
        [SerializeField]
        private float _forceFadingMultiplier = 10f;
        [SerializeField]
        private float _gravityMultiplier = 1f;
        [Header("Jumping")]
        [SerializeField]
        private float _jumpForce = 10f;
        [SerializeField]
        private float _jumpSpeedBoost = 1.5f;
        [SerializeField]
        private float _airMoveSmoothing = 1f;
        [SerializeField]
        private int _maxJumps = 1;
        [SerializeField]
        private float _timeToJumpOffGround = 0.1f;

        public bool useGravity = true;

        public CharacterController CharacterController { get; private set; }

        private Vector3 _currentVelocity;
        private Vector3 _jumpVelocity;
        private Vector3 _jumpDirection;
        private Vector3 _targetVelocity;
        private Vector3 _addedForce;
        private Vector3 _refVelocity;
        private bool _willJump;
        private int _jumpsMade;
        private bool _lastGrounded = true;
        private float _timeSinceLastGrounded;
        private Modifier _jumpSpeedModifier;
        private Modifier _jumpSmoothingModifier;

        private Coroutine DoForceFade;

        public PlayerController PlayerController { get; private set; }
        public bool Grounded { get; private set; }

        public Modifiers SpeedModifiers { get; private set; } = new Modifiers();
        public Modifiers MoveSmoothingModifiers { get; private set; } = new Modifiers();
        public Modifiers GravityModifiers { get; private set; } = new Modifiers();
        public Modifiers JumpForceModifiers { get; private set; } = new Modifiers();

        public Vector3 CurrentVelocity => _currentVelocity;
        public Vector3 TargetVelocity => _targetVelocity;
        public Vector3 JumpVelocity => _jumpVelocity;

        private void Awake()
        {
            PlayerController = GetComponent<PlayerController>();

            CharacterController = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            PlayerController.RespawnableObject.Respawned += OnRespawned;
        }
        private void OnDisable()
        {
            PlayerController.RespawnableObject.Respawned -= OnRespawned;
        }

        private void Start()
        {
            if (!IsOwner)
                Destroy(this);
        }

        private void FixedUpdate()
        {
            Grounded = IsGrounded();
        }

        private void Update()
        {
            if (Grounded && !_lastGrounded)
            {
                Landed?.Invoke();
                //Debug.Log("Landed");
            }

            _lastGrounded = Grounded;

            if (Grounded && _jumpVelocity.y < 0f)
            {
                _jumpVelocity.y = 0f;
            }

            _currentVelocity = Vector3.SmoothDamp(
                _currentVelocity, 
                _targetVelocity, 
                ref _refVelocity, 
                _moveSmoothing * MoveSmoothingModifiers.CurrentModifier);

            if (useGravity)
            {
                _jumpVelocity.y += _gravityMultiplier
                    * GravityModifiers.CurrentModifier
                    * Time.deltaTime
                    * Physics.gravity.y;
            }

            if (Grounded)
            {
                _timeSinceLastGrounded = 0f;

                if (_jumpSpeedModifier != null)
                {
                    SpeedModifiers.RemoveModifier(_jumpSpeedModifier);
                    _jumpSpeedModifier = null;
                }
                if (_jumpSmoothingModifier != null)
                {
                    MoveSmoothingModifiers.RemoveModifier(_jumpSmoothingModifier);
                    _jumpSmoothingModifier = null;
                }

                _jumpsMade = 0;
            }
            else
                _timeSinceLastGrounded += Time.deltaTime;

            if (_willJump && _jumpsMade < _maxJumps)
            {
                if (_timeSinceLastGrounded < _timeToJumpOffGround || _jumpsMade > 0)
                {
                    _currentVelocity += _jumpDirection;
                    _jumpDirection = Vector3.zero;

                    _jumpVelocity.y = _jumpForce * JumpForceModifiers.CurrentModifier;

                    if (_jumpSpeedModifier == null)
                    {
                        _jumpSpeedModifier = new Modifier(ModifierType.Multiply, _jumpSpeedBoost);
                        SpeedModifiers.AddModifier(_jumpSpeedModifier);
                        _jumpSmoothingModifier = new Modifier(ModifierType.Set, _airMoveSmoothing);
                        MoveSmoothingModifiers.AddModifier(_jumpSmoothingModifier);
                    }

                    if (_timeSinceLastGrounded < _timeToJumpOffGround || _jumpsMade > 0)
                        _jumpsMade++;
                    else
                        _jumpsMade += 2;
                }

                Jumped?.Invoke();

                _willJump = false;
            }

            CharacterController.Move(
                ((_moveSpeed * _currentVelocity) + _addedForce + _jumpVelocity) * Time.deltaTime);

            _targetVelocity = Vector3.zero;
        }

        public bool IsGrounded()
        {
            Vector3 p1 = transform.position
                + (Vector3.up * (CharacterController.radius + CharacterController.skinWidth));
            Vector3 p2 = transform.position
                + (Vector3.up * (CharacterController.height - CharacterController.radius + CharacterController.skinWidth));

            //Debug.Log(Physics.CapsuleCast(
            //    p1,
            //    p2,
            //    CharacterController.radius - CharacterController.skinWidth,
            //    Vector3.down,
            //    CharacterController.skinWidth + _groundRaycastDistance,
            //    _groundMask,
            //    QueryTriggerInteraction.Ignore
            //    ));

            return Physics.CapsuleCast(
                p1,
                p2,
                CharacterController.radius - CharacterController.skinWidth,
                Vector3.down,
                CharacterController.skinWidth + _groundRaycastDistance,
                _groundMask,
                QueryTriggerInteraction.Ignore
                );
        }

        public void Move(Vector3 vector, bool localSpace = false)
        {
            if (localSpace)
                _targetVelocity += _orientation.TransformDirection(vector) * SpeedModifiers.CurrentModifier;
            else
                _targetVelocity += vector * SpeedModifiers.CurrentModifier;
        }

        public void SetMovementY(float value)
        {
            _currentVelocity.y = value;
            _jumpVelocity.y = value;
        }

        public void Jump()
        {
            _willJump = true;

            StartCoroutine(JumpBuffer());
        }

        public void SetJumpCount(int value)
        {
            _jumpsMade = value;
        }

        public void ResetLastGroundedTime()
        {
            _timeSinceLastGrounded = 0f;
        }

        public void SetJumpDirection(Vector3 direction)
        {
            _jumpDirection = direction;
        }
        public void ResetJumpDirection()
        {
            _jumpDirection = Vector3.zero;
        }

        private IEnumerator JumpBuffer()
        {
            yield return new WaitForSeconds(0.1f);

            _willJump = false;
        }

        public void AddForce(Vector3 force)
        {
            _addedForce += force;

            if (DoForceFade == null)
                StartCoroutine(ForceFade());
        }

        private IEnumerator ForceFade()
        {
            while (_addedForce.sqrMagnitude > 0.5f)
            {
                _addedForce = Vector3.Lerp(_addedForce, Vector3.zero, Time.deltaTime * _forceFadingMultiplier);
                yield return null;
            }

            _addedForce = Vector3.zero;
            DoForceFade = null;
        }

        private void OnRespawned(Transform obj)
        {
            _currentVelocity = Vector3.zero;
            _jumpVelocity = Vector3.zero;
            _addedForce = Vector3.zero;

            CharacterController.enabled = false;
            transform.position = obj.position;
            CharacterController.enabled = true;
        }
    }
}