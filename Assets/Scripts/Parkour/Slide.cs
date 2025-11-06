using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FPRunner
{
	public class Slide : NetworkBehaviour
	{
        public event Action Started;
        public event Action Stopped;

        [SerializeField]
        private PhysicalMovement _movement;

        [Header("Slide")]
        [SerializeField]
        private float _minSpeed = 5f;
        [SerializeField]
        private float _maxSlideTime = 2f;
        [SerializeField]
        private float _speedBoostFadeTime = 1f;
        [SerializeField]
        private float _slideCooldown = 0.5f;
        [SerializeField]
        [Min(0.5f)]
        private float _colliderHeightMultiplier = 0.5f;
        [SerializeField]
        private float _speedMultiplierMax = 1f;
        [SerializeField]
        private float _speedMultiplierMin = 1f;
        [SerializeField]
        private float _smoothingMultiplier = 1f;
        [SerializeField]
        private float _sensitivityMultiplier = 1f;
        [SerializeField]
        private LayerMask _standUpLayerMask;

        [Header("Camera")]
        [SerializeField]
        private PlayerCamera _playerCamera;
        //[SerializeField]
        //private float _camTranslateSpeed = 3f;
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

        private float _colliderDefaultHeight;
        private float _colliderDefaultRadius;
        private Vector3 _colliderDefaultCenter;
        private Vector3 _camDefaultPosition;
        private bool _isSliding;
        private float _currentSlideTime;
        private float _slideCooldownTimer;

        private Vector3 _moveVector;

        private Modifier _speedModifier;
        private Modifier _smoothingModifier;
        private Modifier _sensitivityModifier;

        private Coroutine _DoSlideLoop;
        private Coroutine _CooldownLoop;
        private Coroutine _SlideBuffer;
        private Coroutine _BoostFadeLoop;

        public bool IsSliding => _isSliding;

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
                enabled = false;
        }

        private void Start()
        {
            _colliderDefaultHeight = _movement.CharacterController.height;
            _colliderDefaultRadius = _movement.CharacterController.radius;
            _colliderDefaultCenter = _movement.CharacterController.center;
            _camDefaultPosition = _playerCamera.Camera.transform.localPosition;
        }
        private void OnDisable()
        {
            if (IsOwner)
                StopSlide();
        }

        public void Initialize(InputSystem_Actions playerInputActions)
        {
            _playerInputActions = playerInputActions;
            _moveAction = _playerInputActions.FindAction("Move");
        }

        public bool CanSlide()
        {
            return !_isSliding
                && _movement.ActualVelocity.magnitude >= _minSpeed
                && _movement.Grounded
                && _movement.gravityForce.y <= 0f
                && _moveAction.ReadValue<Vector2>().y >= 0.5f
                && _slideCooldownTimer <= 0f;
        }

        public bool StartSlide()
        {
            _moveVector = _playerCamera.Orientation.InverseTransformVector(_movement.ActualVelocity);

            if (!CanSlide())
            {
                if (_slideCooldownTimer <= 0f)
                {
                    if (_SlideBuffer != null)
                        StopCoroutine(_SlideBuffer);

                    _SlideBuffer = StartCoroutine(SlideBuffer());
                }

                return false;
            }

            //Debug.Log("Start");

            _isSliding = true;

            if (_speedModifier != null)
            {
                _movement.SpeedModifiers.RemoveModifier(_speedModifier);
                _movement.SmoothingModifiers.RemoveModifier(_smoothingModifier);
                _playerCamera.SensitivityModifiers.RemoveModifier(_sensitivityModifier);
            }

            _speedModifier = new Modifier(ModifierType.Multiply, _speedMultiplierMax);
            _movement.SpeedModifiers.AddModifier(_speedModifier);

            if (_BoostFadeLoop != null)
                StopCoroutine(_BoostFadeLoop);
            _BoostFadeLoop = StartCoroutine(BoostFadeLoop(_movement.SpeedModifiers, _speedModifier, _speedMultiplierMax, _speedMultiplierMin));

            _smoothingModifier = new Modifier(ModifierType.Set, _smoothingMultiplier);
            _movement.SmoothingModifiers.AddModifier(_smoothingModifier);

            _sensitivityModifier = new Modifier(ModifierType.Multiply, _sensitivityMultiplier);
            _playerCamera.SensitivityModifiers.AddModifier(_sensitivityModifier);

            _movement.CharacterController.height = _colliderDefaultHeight * _colliderHeightMultiplier;
            _movement.CharacterController.radius = _colliderDefaultRadius * _colliderHeightMultiplier;
            _movement.CharacterController.center = _colliderDefaultCenter * _colliderHeightMultiplier;
            //_movement.TeleportTo(transform.TransformPoint(Vector3.up * ((_movement.CharacterController.height - _colliderDefaultHeight) * 0.5f)));
            _movement.RecalculateColliderExtents();

            if (_DoSlideLoop != null)
                StopCoroutine(_DoSlideLoop);

            _DoSlideLoop = StartCoroutine(SlideLoop());

            _playerCamera.SetOffset(new Vector3(
                _camDefaultPosition.x,
                _camDefaultPosition.y + (_movement.CharacterController.height - _colliderDefaultHeight),
                _camDefaultPosition.z));

            _playerCamera.SetTilt(_moveVector.x < 0 ? _camTilt : -_camTilt, _camTiltTime);
            _playerCamera.SetFov(_playerCamera.DefaultFov + _fovChange, _fovTime);

            Started?.Invoke();

            return true;
        }

        public bool StopSlide()
        {
            if (!_isSliding || !CanStandUp())
                return false;

            //Debug.Log("Stop");

            _isSliding = false;

            if (_speedModifier != null)
            {
                _movement.SpeedModifiers.RemoveModifier(_speedModifier);
                _movement.SmoothingModifiers.RemoveModifier(_smoothingModifier);
                _playerCamera.SensitivityModifiers.RemoveModifier(_sensitivityModifier);
                _speedModifier = null;
                _smoothingModifier = null;
                _sensitivityModifier = null;
            }

            _movement.CharacterController.height = _colliderDefaultHeight;
            _movement.CharacterController.radius = _colliderDefaultRadius;
            _movement.CharacterController.center = _colliderDefaultCenter;
            //_movement.TeleportTo(transform.TransformPoint(Vector3.up * ((_movement.CharacterController.height - _colliderDefaultHeight) * 0.5f)));
            _movement.RecalculateColliderExtents();

            if (_DoSlideLoop != null)
            {
                StopCoroutine(_DoSlideLoop);
                _DoSlideLoop = null;
            }

            if (_BoostFadeLoop != null)
            {
                StopCoroutine(_BoostFadeLoop);
                _BoostFadeLoop = null;
            }

            if (_CooldownLoop != null)
                StopCoroutine(_CooldownLoop);

            _CooldownLoop = StartCoroutine(CooldownLoop());

            _playerCamera.SetOffset(_camDefaultPosition);

            _playerCamera.SetTilt(0f, _camTiltTime);
            _playerCamera.SetFov(_playerCamera.DefaultFov, _fovTime);

            Stopped?.Invoke();

            return true;
        }

        public bool CanStandUp()
        {
            return !_movement.Cast(Vector3.up, _colliderDefaultHeight - _movement.CharacterController.height, _standUpLayerMask);
        }

        private IEnumerator BoostFadeLoop(Modifiers attribute, Modifier modifier, float startValue, float endValue)
        {
            yield return null;

            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime * _speedBoostFadeTime;

                attribute.SetModifierValue(modifier, Mathf.Lerp(startValue, endValue, t));

                yield return null;
            }

            _BoostFadeLoop = null;
        }

        private IEnumerator SlideLoop()
        {
            _currentSlideTime = 0f;

            while (_isSliding && _currentSlideTime < _maxSlideTime && _movement.ActualVelocity.magnitude >= _minSpeed && _movement.gravityForce.y <= 0f || !CanStandUp())
            {
                _currentSlideTime += Time.deltaTime;

                yield return null;
            }

            StopSlide();

            _DoSlideLoop = null;
        }

        private IEnumerator CooldownLoop()
        {
            _slideCooldownTimer = _slideCooldown;

            while (_slideCooldownTimer > 0f)
            {
                _slideCooldownTimer -= Time.deltaTime;

                yield return null;
            }
        }

        private IEnumerator SlideBuffer()
        {
            float timer = 0.1f;

            while (timer > 0f)
            {
                timer -= Time.deltaTime;

                if (_movement.Grounded)
                {
                    if (CanSlide())
                    {
                        StartSlide();
                        break;
                    }
                }

                yield return null;
            }

            _SlideBuffer = null;
        }
    } 
}