using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FPRunner.Deprecated
{
    [RequireComponent(typeof(PlayerInput))]
	public class PlayerSlide : MonoBehaviour
	{
        [SerializeField]
        private float _minSlideTime = 0.5f;
        [SerializeField]
        private float _maxSlideTime = 2f;
        [SerializeField]
        private float _colliderHeightMultiplier = 0.5f;
        [SerializeField]
        private float _speedMultiplier = 1f;
        [SerializeField]
        private float _smoothingMultiplier = 1f;

        private PlayerInput _playerInput;
		private PlayerMovement _playerMovement;

        private float _colliderDefaultHeight;
        private bool _isSliding;
        private float _currentSlideTime;

        private Modifier _speedModifier;
        private Modifier _smoothingModifier;

        private Coroutine _DoSlideLoop;

        private void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();
            _playerMovement = GetComponent<PlayerMovement>();
        }
        private void Start()
        {
            _colliderDefaultHeight = _playerMovement.CharacterController.height;
        }
        private void OnEnable()
        {
            _playerInput.actions["Crouch"].performed += OnCrouch;
            _playerInput.actions["Jump"].performed += OnJump;
        }
        private void OnDisable()
        {
            _playerInput.actions["Crouch"].performed -= OnCrouch;
            _playerInput.actions["Jump"].performed -= OnJump;
        }

        private void OnCrouch(InputAction.CallbackContext obj)
        {
            if (!_isSliding)
            {
                StartSlide();
            }
            else
                StopSlide();
        }
        private void OnJump(InputAction.CallbackContext obj)
        {
            StopSlide();
        }

        private void StartSlide()
        {
            if (_isSliding)
                return;

            _isSliding = true;

            _speedModifier = new Modifier(ModifierType.Multiply, _speedMultiplier);
            _playerMovement.SpeedModifiers.AddModifier(_speedModifier);
            _smoothingModifier = new Modifier(ModifierType.Set, _smoothingMultiplier);
            _playerMovement.MoveSmoothingModifiers.AddModifier(_smoothingModifier);

            transform.Translate(Vector3.down * (_colliderDefaultHeight - _playerMovement.CharacterController.height), Space.World);
            _playerMovement.CharacterController.height = _colliderDefaultHeight * _colliderHeightMultiplier;

            _DoSlideLoop = StartCoroutine(SlideLoop());
        }

        private void StopSlide()
        {
            if (!_isSliding || _currentSlideTime < _minSlideTime)
                return;

            _isSliding = false;

            if (_speedModifier != null)
            {
                _playerMovement.SpeedModifiers.RemoveModifier(_speedModifier);
                _playerMovement.MoveSmoothingModifiers.RemoveModifier(_smoothingModifier);

                _speedModifier = null;
                _smoothingModifier = null;
            }

            transform.Translate(Vector3.up * (_colliderDefaultHeight - _playerMovement.CharacterController.height), Space.World);
            _playerMovement.CharacterController.height = _colliderDefaultHeight;

            if (_DoSlideLoop != null)
            {
                StopCoroutine(_DoSlideLoop);
                _DoSlideLoop = null;
            }
        }

        private IEnumerator SlideLoop()
        {
            _currentSlideTime = 0f;

            while (_isSliding && _currentSlideTime < _maxSlideTime)
            {
                if (_currentSlideTime < _maxSlideTime)
                {
                    _currentSlideTime += Time.deltaTime;
                }

                yield return null;
            }

            StopSlide();

            _DoSlideLoop = null;
        }
    } 
}