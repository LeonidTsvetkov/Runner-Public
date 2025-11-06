using System.Collections;
using UnityEngine;

namespace FPRunner.Deprecated
{
	public class WallRun : MonoBehaviour
	{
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
        [Space]
        [SerializeField]
        private LayerMask _wallMask;
        [SerializeField]
        private float _wallDistance = 1f;
        [SerializeField]
        private float _minJumpHeight = 2f;

        [Header("Camera")]
        [SerializeField]
        private Camera _camera;
        [SerializeField]
        private float _wallRunFovChange = 5f;
        [SerializeField]
        private float _wallRunFovTime = 0.5f;
        [SerializeField]
        private float _camTilt = 5f;
        [SerializeField]
        private float _camTiltTime = 0.5f;

        private PlayerMovement _playerMovement;

        public bool isWallRunning = false;

        private bool _canStickToWalls = true;

        private bool _wallLeft;
        private bool _wallRight;

        private float _defaultFov;

        private Collider _collider;

        private RaycastHit _wallHit;

        private Modifier _speedModifier;
        private Modifier _smoothingModifier;
        private Modifier _gravityModifier;
        private Modifier _jumpModifier;

        private Coroutine DoCameraLerp;
        private Coroutine DoStickToWallCooldown;

        public float Tilt { get; private set; }

        private void Awake()
        {
            _playerMovement = GetComponent<PlayerMovement>();
        }

        private void OnEnable()
        {
            _playerMovement.Jumped += OnJumped;
        }
        private void OnDisable()
        {
            _playerMovement.Jumped -= OnJumped;
        }

        void Start()
        {
            _collider = GetComponent<Collider>();

            _defaultFov = _camera.fieldOfView;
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

            if (isWallRunning && (_wallLeft || _wallRight))
            {
                //if (_playerMovement.CurrentVelocity.y > 0.25f)
                //    _playerMovement.SetMovementY(0.25f);

                float anglePercentage = Mathf.Clamp01(Vector3.Angle(_orientation.forward, _wallHit.normal) / 90f);

                _playerMovement.SetJumpDirection(Vector3.Lerp(_wallJumpForwardMult * _orientation.forward, _wallJumpSideMult
                    * _wallHit.normal, anglePercentage));
            }
            else
                _playerMovement.ResetJumpDirection();
        }

        void StartWallRun()
        {
            _playerMovement.ResetLastGroundedTime();

            if (isWallRunning)
                return;

            isWallRunning = true;

            if (_playerMovement.CurrentVelocity.y < 0f)
                _playerMovement.SetMovementY(0f);

            StartCoroutine(ModifyGravityOnDownfall());

            _playerMovement.SetJumpCount(0);
            
            //Debug.Log(_wallHit.normal);

            //Debug.Log("Start wall run");

            _speedModifier = new Modifier(ModifierType.Multiply, _speedMultiplier);
            _jumpModifier = new Modifier(ModifierType.Set, _wallJumpUpwardsMult);

            _playerMovement.SpeedModifiers.AddModifier(_speedModifier);
            _playerMovement.JumpForceModifiers.AddModifier(_jumpModifier);

            if (DoCameraLerp != null)
                StopCoroutine(DoCameraLerp);

            float tilt;

            if (_wallLeft)
            {
                tilt = -_camTilt;
            }
            else
            {
                tilt = _camTilt;
            }

            DoCameraLerp = StartCoroutine(LerpCamera(_defaultFov + _wallRunFovChange, tilt));
        }

        void StopWallRun()
        {
            if (!isWallRunning)
                return;

            isWallRunning = false;

            //Debug.Log("Stop wall run");

            if (_smoothingModifier == null)
            {
                _smoothingModifier = new Modifier(ModifierType.Set, _smoothingMultiplier);
                _playerMovement.MoveSmoothingModifiers.AddModifier(_smoothingModifier);
                _playerMovement.Landed += OnLanded;
            }

            _playerMovement.SetJumpCount(1);

            if (_gravityModifier != null)
            {
                _playerMovement.GravityModifiers.RemoveModifier(_gravityModifier);
                _gravityModifier = null;
            }
            if (_jumpModifier != null)
            {
                _playerMovement.JumpForceModifiers.RemoveModifier(_jumpModifier);
                _jumpModifier = null;
            }
            if (_speedModifier != null)
            {
                _playerMovement.SpeedModifiers.RemoveModifier(_speedModifier);
                _speedModifier = null;
            }

            _playerMovement.ResetJumpDirection();

            if (DoCameraLerp != null)
                StopCoroutine(DoCameraLerp);

            DoCameraLerp = StartCoroutine(LerpCamera(_defaultFov, 0f));
        }

        private void StickToWall()
        {
            if (_canStickToWalls)
            {
                _playerMovement.Move(-_wallHit.normal * 3f);
            }
        }

        private void OnJumped()
        {
            if (isWallRunning && DoStickToWallCooldown == null)
                DoStickToWallCooldown = StartCoroutine(StickToWallCooldown());
        }

        private void OnLanded()
        {
            if (_smoothingModifier != null)
            {
                _playerMovement.MoveSmoothingModifiers.RemoveModifier(_smoothingModifier);
                _smoothingModifier = null;
            }

            _playerMovement.Landed -= OnLanded;
        }

        private IEnumerator ModifyGravityOnDownfall()
        {
            while (isWallRunning)
            {
                if (_playerMovement.JumpVelocity.y < 0f)
                {
                    _playerMovement.SetMovementY(0f);
                    _gravityModifier = new Modifier(ModifierType.Set, _gravityMultiplier);
                    _playerMovement.GravityModifiers.AddModifier(_gravityModifier);

                    break;
                }

                yield return null;
            }
        }
        private IEnumerator StickToWallCooldown()
        {
            _canStickToWalls = false;

            yield return new WaitUntil(() => !isWallRunning);

            _canStickToWalls = true;

            DoStickToWallCooldown = null;
        }

        private IEnumerator LerpCamera(float fovTo, float tiltTo)
        {
            float tFov = 0f;
            float tTilt = 0f;

            while (tFov < 1f && tTilt < 1f)
            {
                _camera.fieldOfView = Mathf.Lerp(_camera.fieldOfView, fovTo, tFov);
                Tilt = Mathf.Lerp(Tilt, tiltTo, tTilt);

                tFov += Time.deltaTime * _wallRunFovTime;
                tTilt += Time.deltaTime * _camTiltTime;

                yield return null;
            }
        }

        void Update()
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

            if (isWallRunning)
            {
                StickToWall();
            }
        }
    } 
}