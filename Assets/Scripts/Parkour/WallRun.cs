using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FPRunner
{
	public class WallRun : NetworkBehaviour
	{
        public event Action Started;
        public event Action Stopped;

        [SerializeField]
        private Transform _orientation;

        [SerializeField]
        private float _wallJumpUpwardsMult = 1f;
        [SerializeField]
        private float _wallJumpForwardMult = 1f;
        [SerializeField]
        private float _wallJumpSideMult = 1f;
        [SerializeField]
        private float _speedMultiplier = 1f;
        [SerializeField]
        private float _smoothingMultiplier = 1f;
        [SerializeField]
        private float _gravityMultiplier = 0.1f;
        [SerializeField]
        private float _sensitivityMultiplier = 1f;
        [Space]
        [SerializeField]
        private LayerMask _wallMask;
        [SerializeField]
        private float _wallDistance = 1f;
        [SerializeField]
        private float _minJumpHeight = 2f;

        [Header("Camera")]
        [SerializeField]
        private PlayerCamera _playerCamera;
        [SerializeField]
        private float _fovChange = 5f;
        [SerializeField]
        private float _fovTime = 0.5f;
        [SerializeField]
        private float _camTilt = 5f;
        [SerializeField]
        private float _camTiltTime = 0.5f;

        private InputSystem_Actions _playerInputActions;
        private InputAction _moveAction;
        private PhysicalMovement _movement;
        private Jumping _jumping;

        private bool _canWallRun = true;
        private bool _isWallRunning;
        private bool _wallLeft;
        private bool _wallRight;

        private Vector3 _wallRunDirection;
        private Vector3 _wallRunDirectionLast;
        private Vector3 _jumpForce;

        private Collider _collider;
        private RaycastHit _wallHit;

        private Modifier _speedModifier;
        private Modifier _smoothingModifier;
        private Modifier _gravityModifier;
        private Modifier _sensitivityModifier;

        private Coroutine _WallRunCooldown;

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
                enabled = false;
        }

        private void OnDisable()
        {
            if (IsOwner)
            {
                if (_isWallRunning)
                {
                    StopWallRun();
                    OnLanded(null, 0f);
                }
            }
        }

        public void Initialize(Jumping jumping, PhysicalMovement movement, Collider collider, InputSystem_Actions playerInputActions)
        {
            _movement = movement;
            _jumping = jumping;
            _collider = collider;

            _playerInputActions = playerInputActions;
            _moveAction = _playerInputActions.FindAction("Move");
        }

        bool CanWallRun()
        {
            return !Physics.Raycast(
                _collider.bounds.center,
                Vector3.down,
                _collider.bounds.extents.y
                    + _minJumpHeight,
                    ~(1 << LayerMask.NameToLayer("WallRun")),
                    QueryTriggerInteraction.Ignore);
        }

        void CheckWall()
        {
            _wallLeft = Physics.BoxCast(_collider.bounds.center,
                                        _collider.bounds.extents * 0.7f,
                                        -_orientation.right,
                                        out _wallHit,
                                        Quaternion.identity,
                                        _wallDistance,
                                        _wallMask);

            if (!_wallLeft)
            {
                _wallRight = Physics.BoxCast(_collider.bounds.center,
                                             _collider.bounds.extents * 0.7f,
                                             _orientation.right,
                                             out _wallHit,
                                             Quaternion.identity,
                                             _wallDistance,
                                             _wallMask);
            }

            if (_isWallRunning && (_wallLeft || _wallRight))
            {
                _wallRunDirection = transform.position - _wallRunDirectionLast;
                _wallRunDirection = new Vector3(_wallRunDirection.x, 0f, _wallRunDirection.z).normalized;

                Vector2 inputMove = _moveAction.ReadValue<Vector2>();

                _jumpForce = 
                    (_wallJumpSideMult * _wallHit.normal)
                    + (_wallJumpUpwardsMult * Vector3.up);

                if (inputMove.y > 0f)
                {
                    Vector3 wallTangent = -Vector3.Cross(new Vector3(Mathf.Abs(_wallHit.normal.x),
                                                              Mathf.Abs(_wallHit.normal.y),
                                                              Mathf.Abs(_wallHit.normal.z)), Vector3.up);

                    if (Vector3.Dot(wallTangent, _orientation.forward) < 0)
                        wallTangent = -wallTangent;

                    _jumpForce += wallTangent * _wallJumpForwardMult;
                }
            }
        }

        private void StartWallRun()
        {
            _movement.ResetLastGroundedTime();

            if (_isWallRunning || !_canWallRun)
                return;

            _isWallRunning = true;

            _wallRunDirection = _wallRunDirectionLast = transform.position;

            OnLanded(_wallHit.transform.gameObject, 0f);

            _jumping.JumpOverride.AddListener(Jump);

            if (_movement.gravityForce.y < 0f)
                _movement.gravityForce.y = 0f;

            if (_speedModifier == null)
            {
                _speedModifier = new Modifier(ModifierType.Multiply, _speedMultiplier);
                _movement.SpeedModifiers.AddModifier(_speedModifier);
            }
            if (_smoothingModifier == null)
            {
                _smoothingModifier = new Modifier(ModifierType.Set, _smoothingMultiplier);
                _movement.SmoothingModifiers.AddModifier(_smoothingModifier);
            }
            if (_sensitivityModifier == null)
            {
                _sensitivityModifier = new Modifier(ModifierType.Multiply, _sensitivityMultiplier);
                _playerCamera.SensitivityModifiers.AddModifier(_sensitivityModifier);
            }

            _movement.Landed += OnLanded;

            StartCoroutine(ModifyGravityOnDownfall());

            _jumping.SetJumpCount(0);

            _playerCamera.SetTilt(_wallLeft ? -_camTilt : _camTilt, _camTiltTime);
            _playerCamera.SetFov(_playerCamera.DefaultFov + _fovChange, _fovTime);

            Started?.Invoke();
        }

        private void StopWallRun()
        {
            if (!_isWallRunning)
                return;

            _isWallRunning = false;

            _jumping.SetJumpCount(1);
            _jumping.JumpOverride.RemoveListener(Jump);
            
            if (_movement.gravityForce.y < 0f)
                _movement.gravityForce.y = 0f;

            if (_gravityModifier != null)
            {
                _movement.GravityModifiers.RemoveModifier(_gravityModifier);
                _gravityModifier = null;
            }
            if (_speedModifier != null)
            {
                _movement.SpeedModifiers.RemoveModifier(_speedModifier);
                _speedModifier = null;
            }
            if (_sensitivityModifier != null)
            {
                _playerCamera.SensitivityModifiers.RemoveModifier(_sensitivityModifier);
                _sensitivityModifier = null;
            }

            _playerCamera.SetTilt(0f, _camTiltTime);
            _playerCamera.SetFov(_playerCamera.DefaultFov, _fovTime);

            Stopped?.Invoke();
        }

        private void Jump(Vector3 force)
        {
            _movement.SetVelocity(new Vector3(_jumpForce.x, 0f, _jumpForce.z));
            _jumping.ForcedJump(new Vector3(0f, _jumpForce.y, 0f));

            _WallRunCooldown ??= StartCoroutine(WallRunCooldown());
        }

        private void OnLanded(GameObject gameObject, float timeInAir)
        {
            if (_smoothingModifier != null)
            {
                _movement.SmoothingModifiers.RemoveModifier(_smoothingModifier);
                _smoothingModifier = null;
            }

            if (_WallRunCooldown != null)
            {
                StopCoroutine(_WallRunCooldown);
                _WallRunCooldown = null;
                _canWallRun = true;
            }

            _movement.Landed -= OnLanded;
        }

        private IEnumerator WallRunCooldown()
        {
            StopWallRun();

            _canWallRun = false;

            while (_wallLeft || _wallRight)
                yield return null;

            _canWallRun = true;

            _WallRunCooldown = null;
        }

        private IEnumerator ModifyGravityOnDownfall()
        {
            while (_isWallRunning)
            {
                if (_movement.gravityForce.y < 0f)
                {
                    _movement.gravityForce.y = 0f;
                    _gravityModifier = new Modifier(ModifierType.Set, _gravityMultiplier);
                    _movement.GravityModifiers.AddModifier(_gravityModifier);

                    break;
                }

                yield return null;
            }
        }

        private void FixedUpdate()
        {
            CheckWall();

            if (CanWallRun())
            {
                if (_wallLeft || _wallRight)
                {
                    StartWallRun();
                }
                else
                {
                    StopWallRun();
                }
            }
            else
            {
                StopWallRun();
            }
        }
    }
}