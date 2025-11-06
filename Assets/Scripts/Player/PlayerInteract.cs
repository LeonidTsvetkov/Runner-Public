using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FPRunner
{
	public class PlayerInteract : NetworkBehaviour
	{
        [SerializeField]
        private Transform _interactorOrigin;
		[SerializeField]
		private float _interactionDistance = 2f;
        [SerializeField]
        private float _interactionRadius = 1f;
        [SerializeField]
        private LayerMask _interactionMask;

		private RaycastHit _rayHit;

        private bool _initialized;

        private InputAction _interactAction;

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
                enabled = false;
        }

        private void OnEnable()
        {
            if (_initialized)
            {
                if (_interactAction != null)
                    _interactAction.performed += OnInteract;
            }
        }
        private void OnDisable()
        {
            if (_interactAction != null)
                _interactAction.performed -= OnInteract;
        }

        private void Start()
        {
            _initialized = true;
        }

        public void Initialize(InputSystem_Actions playerInputActions)
        {
            _interactAction = playerInputActions.FindAction("Interact");

            _interactAction.performed += OnInteract;
        }

        private void OnInteract(InputAction.CallbackContext obj)
        {
            if (Physics.SphereCast(_interactorOrigin.position, _interactionRadius, _interactorOrigin.forward, out _rayHit, _interactionDistance, _interactionMask))
            {
                if (_rayHit.collider.TryGetComponent(out IInteractable interactable))
                {
                    interactable.OnInteract(gameObject);
                }
            }
        }
    } 
}