using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

namespace FPRunner
{
	public class PlayerController : NetworkBehaviour, IRespawnHandler
	{
        [SerializeField]
        private MonoBehaviour[] _enableOnRaceStart;
        [SerializeField]
        private MonoBehaviour[] _disableOnRaceEnd;

        [Header("Movement")]
        [SerializeField]
        private float _moveSpeed = 1f;
        [SerializeField]
        private float _moveSmoothing = 0.06f;

        [Header("Speed Boost")]
        [SerializeField]
        private float _speedBoostMultiplier = 1.25f;
        [SerializeField]
        private float _speedBoostRunTime = 3f;
        [SerializeField]
        private float _speedThreshold = 10f;

        [Header("Jumping")]
        [SerializeField]
        private int _maxJumps = 1;
		[SerializeField]
		private float _jumpForce = 1f;

        //[Header("Audio")]
        //[SerializeField]
        //private AudioSource _footstepAudio;

        private InputSystem_Actions _playerInputActions;
        private InputAction _moveAction;
        private InputAction _lookAction;

        private RunningSpeedBoost _speedBoost;

        public PhysicalMovement PhysicalMovement {  get; private set; }
		public PlayerInputMovement PlayerInputMovement {  get; private set; }
        public PlayerInteract PlayerInteract { get; private set; }
        public PlayerCamera PlayerCamera { get; private set; }
		public PhysicalJumping Jumping { get; private set; }
        public WallRun WallRun { get; private set; }
        public Slide Slide { get; private set; }
        public AbilityController AbilityController { get; private set; }
        public GrapplingHook GrapplingHook { get; private set; }

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
            {
                enabled = false;
                return;
            }

            _playerInputActions = new InputSystem_Actions();
            _playerInputActions.Enable();
            _moveAction = _playerInputActions.asset.FindAction("Move");
            _lookAction = _playerInputActions.asset.FindAction("Look");

            _playerInputActions.asset.FindAction("Jump").performed += OnJump;
            _playerInputActions.asset.FindAction("Crouch").performed += OnCrouch;
            _playerInputActions.asset.FindAction("Ability").performed += OnUseAbility;

            PhysicalMovement = GetComponent<PhysicalMovement>();
            PlayerCamera = GetComponent<PlayerCamera>();
            PlayerInteract = GetComponent<PlayerInteract>();
            PlayerCamera.Initialize(transform);
            PlayerInteract.Initialize(_playerInputActions);
            Jumping = GetComponent<PhysicalJumping>();
            WallRun = GetComponent<WallRun>();
            Slide = GetComponent<Slide>();
            Slide.Initialize(_playerInputActions);
            WallRun.Initialize(Jumping, PhysicalMovement, GetComponent<Collider>(), _playerInputActions);
            PlayerInputMovement = new PlayerInputMovement(PhysicalMovement);
            AbilityController = GetComponent<AbilityController>();
            GrapplingHook = GetComponentInChildren<GrapplingHook>();
            GrapplingHook.Initialize(_playerInputActions, _moveSpeed);

            if (_moveSmoothing > 0f)
                PhysicalMovement.SmoothingModifiers.AddModifier(ModifierType.Set, _moveSmoothing);

            _speedBoost = new RunningSpeedBoost(PhysicalMovement, _speedBoostMultiplier, _speedBoostRunTime, _speedThreshold);

            //_ = new FootstepSFX(PhysicalMovement, _footstepAudio, 0.3f, 5f);

            Jumping.AddExtraJump(_maxJumps);

            for (int i = 0; i < _enableOnRaceStart.Length; i++)
            {
                _enableOnRaceStart[i].enabled = false;
            }

            LevelManager.Instance.LevelStateChanged += OnLevelStateChanged;
            LevelManager.Instance.FinishedRace += OnFinishedRace;
        }
        protected override void OnNetworkPostSpawn()
        {
            NotifyServerReadyRpc(NetworkManager.Singleton.LocalClientId);
        }
        private void OnDisable()
        {
            if (_playerInputActions != null)
            {
                _playerInputActions.asset.FindAction("Jump").performed -= OnJump;
                _playerInputActions.asset.FindAction("Crouch").performed -= OnCrouch;
                _playerInputActions.asset.FindAction("Ability").performed -= OnUseAbility;

                _playerInputActions.Disable();
            }

            LevelManager.Instance.LevelStateChanged -= OnLevelStateChanged;
            LevelManager.Instance.FinishedRace -= OnFinishedRace;
        }

        [Rpc(SendTo.Server)]
        private void NotifyServerReadyRpc(ulong id)
        {
            LevelManager.Instance.NotifyPlayerReady(id);
        }

        private void FixedUpdate()
        {
            Vector3 input = _moveAction.ReadValue<Vector2>();

            input = new Vector3(input.x, 0f, input.y);

            PlayerInputMovement.Move(_moveSpeed * Time.deltaTime * PlayerCamera.Orientation.TransformDirection(input));
        }
        private void Update()
        {
            PlayerCamera.RotateXY(_lookAction.ReadValue<Vector2>() * 0.01f);
        }
        private void OnJump(InputAction.CallbackContext _)
        {
            if (Slide.IsSliding)
            {
                if (Slide.CanStandUp())
                {
                    Slide.StopSlide();
                    Jumping.Jump(Vector3.up * _jumpForce);
                }
            }
            else
                Jumping.Jump(Vector3.up * _jumpForce);
        }
        private void OnCrouch(InputAction.CallbackContext _)
        {
            if (!Slide.IsSliding)
                Slide.StartSlide();
            else
                Slide.StopSlide();
        }
        private void OnUseAbility(InputAction.CallbackContext _)
        {
            AbilityController.UseActiveAbility();
        }
        public void OnRespawn(Transform respawnPoint)
        {
            _speedBoost.ResetBoost();
            Jumping.StopJump();
            Slide.StopSlide();
        }
        private void OnLevelStateChanged(LevelState state)
        {
            if (state == LevelState.Started)
            {
                for (int i = 0; i < _enableOnRaceStart.Length; i++)
                {
                    _enableOnRaceStart[i].enabled = true;
                }
            }
        }
        private void OnFinishedRace(ulong id)
        {
            if (id == NetworkManager.Singleton.LocalClientId)
            {
                for (int i = 0; i < _disableOnRaceEnd.Length; i++)
                {
                    _disableOnRaceEnd[i].enabled = false;
                }
            }
        }
    } 
}