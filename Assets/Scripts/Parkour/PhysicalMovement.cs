using System;
using System.Collections;
using UnityEngine;

namespace FPRunner
{
    public class PhysicalMovement : Movement, IRespawnHandler
    {
        public event Action Airborne;
        public event Action<GameObject, float> Landed;

        [SerializeField]
        private CharacterController _characterController;
        [SerializeField]
        private LayerMask _groundMask;
        [SerializeField]
        private float _groundRaycastDistance = 0.02f;
        [SerializeField]
        private float _gravityModifier = 10f;
        [SerializeField]
        private float _airSmoothing = 0.2f;
        //[SerializeField]
        //private float _landingSpeedMultiplier = 0.5f;

        public Vector3 gravityForce;

        private Vector3 _actualVelocity;
        private Vector3 _lastPosition;
        private Vector3 _currentVelocity;
        private Vector3 _targetVelocity;
        private Vector3 _refVelocity;

        private RaycastHit _groundHit;

        private bool _lastGrounded;
        private float _lastGroundedTime;

        private Vector3 _colliderUpperExtent;
        private Vector3 _colliderLowerExtent;

        private Modifier _airSmoothingModifier;
        //private Modifier _afterLandingSpeedModifier;

        //private Coroutine _SpeedModAfterLanding;
        private Coroutine _AirSmoothingSmoothLerp;

        public bool Grounded { get; private set; }
        public float LastGroundedTime => _lastGroundedTime;

        public Vector3 CurrentVelocity => _currentVelocity;
        public Vector3 ActualVelocity => _actualVelocity;

        public CharacterController CharacterController => _characterController;

        public Modifiers SpeedModifiers { get; private set; } = new Modifiers();
        public Modifiers SmoothingModifiers { get; private set; } = new Modifiers();
        public Modifiers GravityModifiers { get; private set; } = new Modifiers();

        private void Awake()
        {
            RecalculateColliderExtents();

            //_afterLandingSpeedModifier = new Modifier(ModifierType.Multiply, _landingSpeedMultiplier);
        }
        private void OnEnable()
        {
            if (IsOwner && IsSpawned)
                _actualVelocity = _targetVelocity = _currentVelocity = gravityForce = Vector3.zero;
        }
        private void OnDisable()
        {
            if (IsOwner && IsSpawned)
                _actualVelocity = _targetVelocity = _currentVelocity = gravityForce = Vector3.zero;
        }

        public void RecalculateColliderExtents()
        {
            _colliderUpperExtent = Vector3.up * (_characterController.radius + _characterController.skinWidth);
            _colliderLowerExtent = Vector3.up * (_characterController.height - _characterController.radius + _characterController.skinWidth);
        }

        public override void Move(Vector3 moveDelta)
        {
            _targetVelocity += moveDelta;
        }

        public void SetVelocity(Vector3 velocity)
        {
            _targetVelocity = velocity;
            _currentVelocity = velocity;
        }

        //public void AlignMovementVectors()
        //{
        //    _currentVelocity = _targetVelocity;
        //}

        public void TeleportTo(Vector3 position)
        {
            _characterController.enabled = false;
            transform.position = position;
            _characterController.enabled = true;
        }

        public bool Cast(Vector3 direction, float distance, LayerMask layerMask)
        {
            return Physics.CapsuleCast(
                transform.position + _colliderUpperExtent,
                transform.position + _colliderLowerExtent,
                _characterController.radius - _characterController.skinWidth,
                direction,
                out _groundHit,
                _characterController.skinWidth + distance,
                layerMask,
                QueryTriggerInteraction.Ignore
                );
        }

        public void ResetLastGroundedTime()
        {
            _lastGroundedTime = 0f;
        }

        private void FixedUpdate()
        {
            _currentVelocity = Vector3.SmoothDamp(_currentVelocity, _targetVelocity, ref _refVelocity, SmoothingModifiers.CurrentModifier);

            if (_groundHit.collider != null && _currentVelocity.y == 0f)
            {
                _currentVelocity = Vector3.ProjectOnPlane(_currentVelocity, _groundHit.normal);
            }

            _characterController.Move(new Vector3(_currentVelocity.x * SpeedModifiers.CurrentModifier,
                                                  _currentVelocity.y,
                                                  _currentVelocity.z * SpeedModifiers.CurrentModifier));

            Grounded = Cast(Vector3.down, _groundRaycastDistance, _groundMask);

            if (!_lastGrounded && Grounded)
            {
                if (_AirSmoothingSmoothLerp != null)
                    StopCoroutine(_AirSmoothingSmoothLerp);

                if (_airSmoothingModifier != null)
                {
                    SmoothingModifiers.RemoveModifier(_airSmoothingModifier);
                    _airSmoothingModifier = null;
                }

                /*if (_lastGroundedTime >= 0.5f)
                {
                    if (_SpeedModAfterLanding != null)
                        StopCoroutine(_SpeedModAfterLanding);

                    SpeedModifiers.AddModifier(_afterLandingSpeedModifier);

                    _SpeedModAfterLanding = StartCoroutine(SpeedModAfterLandingLoop());
                }*/

                float timeInAir = _lastGroundedTime;

                _lastGroundedTime = 0f;

                Landed?.Invoke(_groundHit.transform.gameObject, timeInAir);
            }
            else if (_lastGrounded && !Grounded)
            {
                if (_airSmoothingModifier == null)
                {
                    _airSmoothingModifier = new Modifier(ModifierType.Set, SmoothingModifiers.CurrentModifier);
                    SmoothingModifiers.AddModifier(_airSmoothingModifier);

                    if (_AirSmoothingSmoothLerp != null)
                        StopCoroutine(_AirSmoothingSmoothLerp);

                    _AirSmoothingSmoothLerp = StartCoroutine(AirSmoothingSmoothLerp(SmoothingModifiers.CurrentModifier));
                }

                Airborne?.Invoke();
            }

            if (!Grounded)
                _lastGroundedTime += Time.deltaTime;

            if (Grounded && gravityForce.y < 0f)
                gravityForce.y = 0f;

            gravityForce += Time.deltaTime * _gravityModifier * GravityModifiers.CurrentModifier * Physics.gravity;

            _characterController.Move(Time.deltaTime * gravityForce);

            _targetVelocity = Vector3.zero;
            _lastGrounded = Grounded;

            _actualVelocity = (transform.position - _lastPosition) / Time.deltaTime;
            _lastPosition = transform.position;
        }

        public void OnRespawn(Transform respawnPoint)
        {
            TeleportTo(respawnPoint.position);
            SetVelocity(Vector3.zero);
        }

        private IEnumerator AirSmoothingSmoothLerp(float startingModifierValue)
        {
            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime * 3f;

                SmoothingModifiers.SetModifierValue(_airSmoothingModifier, Mathf.Lerp(startingModifierValue, _airSmoothing, t));

                yield return null;
            }

            _AirSmoothingSmoothLerp = null;
        }

        /*private IEnumerator SpeedModAfterLandingLoop()
        {
            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime * 5f;

                SpeedModifiers.SetModifierValue(_afterLandingSpeedModifier, Mathf.Lerp(_landingSpeedMultiplier, 1f, t));

                yield return null;
            }

            SpeedModifiers.RemoveModifier(_afterLandingSpeedModifier);

            _SpeedModAfterLanding = null;
        }*/
    }
}