using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FPRunner.Deprecated
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerController : NetworkBehaviour
    {
        public PlayerInput PlayerInput {get; private set; }
        public RespawnableObject RespawnableObject { get; private set; }

        private PlayerMovement _playerMovement;
        private PlayerCamera _playerCamera;

        private const float _jumpCooldown = 0.25f;
        private float _jumpCooldownTimer;

        private void Awake()
        {
            PlayerInput = GetComponent<PlayerInput>();
            RespawnableObject = GetComponent<RespawnableObject>();

            _playerMovement = GetComponent<PlayerMovement>();
            _playerCamera = GetComponent<PlayerCamera>();
        }
        private void Start()
        {
            if (!IsOwner)
            {
                Destroy(this);
                return;
            }
        }
        private void OnEnable()
        {
            PlayerInput.actions["Look"].performed += OnLook;
            PlayerInput.actions["Jump"].performed += OnJump;
            PlayerInput.actions["Crouch"].performed += OnCrouch;
            PlayerInput.actions["Interact"].performed += OnInteract;
            PlayerInput.actions["Ability"].performed += OnAbility;
            PlayerInput.actions["Pause"].performed += OnPause;
        }
        private void OnDisable()
        {
            PlayerInput.actions["Look"].performed -= OnLook;
            PlayerInput.actions["Jump"].performed -= OnJump;
            PlayerInput.actions["Crouch"].performed -= OnCrouch;
            PlayerInput.actions["Interact"].performed -= OnInteract;
            PlayerInput.actions["Ability"].performed -= OnAbility;
            PlayerInput.actions["Pause"].performed -= OnPause;
        }

        private void Update()
        {
            _playerMovement.Move(new Vector3(PlayerInput.actions["Move"].ReadValue<Vector2>().x,
                                                                          0f,
                                                                          PlayerInput.actions["Move"].ReadValue<Vector2>().y),
                                                                          true);
        }
        private void OnLook(InputAction.CallbackContext obj)
        {
            _playerCamera.Rotate(obj.ReadValue<Vector2>() * 0.01f);
        }
        private void OnJump(InputAction.CallbackContext obj)
        {
            if (_jumpCooldownTimer <= 0f)
            {
                _playerMovement.Jump();

                _jumpCooldownTimer = _jumpCooldown;

                StartCoroutine(JumpCooldown());
            }
        }
        private IEnumerator JumpCooldown()
        {
            while (_jumpCooldownTimer > 0f)
            {
                _jumpCooldownTimer -= Time.deltaTime;
                yield return null;
            }
        }
        private void OnCrouch(InputAction.CallbackContext obj)
        {

        }
        private void OnInteract(InputAction.CallbackContext obj)
        {

        }
        private void OnAbility(InputAction.CallbackContext obj)
        {

        }
        private void OnPause(InputAction.CallbackContext obj)
        {
            if (!Cursor.visible)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }
        }
    }
}