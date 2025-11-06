using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FPRunner
{
    public class GrapplingHook : NetworkBehaviour, IRespawnHandler
    {
        [SerializeField]
        private Transform _caster;
        [SerializeField]
        private PlayerCamera _playerCamera;
        [SerializeField]
        private float _pullSpeed = 50f;
        [SerializeField]
        private float _maxDistance = 20f;
        //[SerializeField]
        //private float _gravityMultiplier = 1f;
        [SerializeField]
        private float _smoothingMultiplier = 1f;
        [SerializeField]
        private LayerMask _layerMask;

        private InputSystem_Actions _input;
        private GrapplingHookVisual _visuals;
        private PhysicalMovement _movement;

        private Transform _target;
        private RaycastHit _rayHit;

        //private Modifier _gravityModifier;
        private Modifier _smoothingModifier;

        private Coroutine _PullLoop;

        private bool _initialized;
        private bool _isFired;
        private bool _isPulling;

        //private readonly Dictionary<ulong, GrapplingHookVisual> _clientHookDictionary = new Dictionary<ulong, GrapplingHookVisual>();

        public override void OnNetworkSpawn()
        {
            _visuals = GetComponent<GrapplingHookVisual>();
            _visuals.Initialize(_pullSpeed);
            _movement = GetComponentInParent<PhysicalMovement>();

            //_gravityModifier = new Modifier(ModifierType.Set, _gravityMultiplier);
            _smoothingModifier = new Modifier(ModifierType.Set, _smoothingMultiplier);

            if (!IsOwner)
            {
                enabled = false;
                return;
            }

            //LevelManager.Instance.LevelStateChanged += OnLevelStateChanged;
        }

        public void Initialize(InputSystem_Actions inputActions, float moveSpeed)
        {
            _input = inputActions;
            
            _input.FindAction("Hook").performed += OnInputHook;

            _initialized = true;
        }

        private void OnEnable()
        {
            if (_initialized)
            {
                if (_input != null)
                {
                    _input.FindAction("Hook").performed += OnInputHook;
                }
            }
        }

        private void OnDisable()
        {
            if (_initialized)
            {
                if (_input != null)
                {
                    _input.FindAction("Hook").performed -= OnInputHook;
                }
            }

            //LevelManager.Instance.LevelStateChanged -= OnLevelStateChanged;
        }

        private void OnInputHook(InputAction.CallbackContext context)
        {
            if (!_isFired)
            {
                _isFired = true;
                FireHook();
            }
            else
            {
                if (_isPulling)
                {
                    if (_target != null)
                    {
                        StopPull();
                        StopHookRpc();
                    }
                }
                else if (_target == null)
                {
                    _visuals.StartRetracting();
                    StartRetractingRpc();
                }
            }
        }

        private void FireHook()
        {
            if (Physics.SphereCast(_playerCamera.Camera.transform.position,
                                   1f,
                                   _playerCamera.Camera.transform.forward,
                                   out _rayHit,
                                   _maxDistance,
                                   _layerMask,
                                   QueryTriggerInteraction.Collide))
            {
                _target = _rayHit.transform;

                if (_rayHit.collider.CompareTag("Grapple"))
                {
                    FireHookRpc(NetworkObjectId, _target.position.x, _target.position.y, _target.position.z);
                    _visuals.FireHook(_caster, _target.position);

                    _visuals.RetractStart += OnRetractStart;
                }
                else
                {
                    FireHookRpc(NetworkObjectId, _rayHit.point.x, _rayHit.point.y, _rayHit.point.z);
                    _visuals.FireHook(_caster, _rayHit.point);
                }
            }
            else
            {
                _target = null;

                Vector3 point = _playerCamera.Camera.transform.position + _playerCamera.Camera.transform.forward * _maxDistance;

                FireHookRpc(NetworkObjectId, point.x, point.y, point.z);
                _visuals.FireHook(_caster, point);
            }

            _visuals.Done += OnVisualsDone;
        }

        [Rpc(SendTo.NotMe)]
        private void FireHookRpc(ulong casterId, float x, float y, float z)
        {
            _visuals.FireHook(
                    NetworkManager.Singleton.SpawnManager.SpawnedObjects[casterId].transform,
                    new Vector3(x, y, z));
        }

        [Rpc(SendTo.NotMe)]
        private void StartRetractingRpc()
        {
            _visuals.StartRetracting();
        }

        [Rpc(SendTo.NotMe)]
        private void StopHookRpc()
        {
            _visuals.StopHook();
        }

        private void OnRetractStart(float retractionTime)
        {
            _isPulling = true;

            if (_target != null)
            {
                StartPull(_target, retractionTime);

                _visuals.RetractStart -= OnRetractStart;
            }
        }

        private void OnVisualsDone()
        {
            _isFired = false;
            _isPulling = false;

            _visuals.Done -= OnVisualsDone;
        }

        private void StartPull(Transform pullTowards, float retractionTime)
        {
            if (_PullLoop != null)
                StopCoroutine(_PullLoop);

            _PullLoop = StartCoroutine(PullLoop(
                pullTowards,
                retractionTime));
        }

        private void StopPull()
        {
            if (_PullLoop != null)
            {
                StopCoroutine(_PullLoop);
                _PullLoop = null;
            }

            _visuals.StopHook();

            if (!_movement.Grounded)
            {
                _movement.Landed += OnLanded;
            }
            else
            {
                //_movement.GravityModifiers.RemoveModifier(_gravityModifier);
                _movement.SmoothingModifiers.RemoveModifier(_smoothingModifier);
            }

            _isFired = false;
            _isPulling = false;
        }

        private IEnumerator PullLoop(Transform pullTowards, float duration)
        {
            float elapsedTime = 0f;
            duration *= 1.35f;

            //_movement.GravityModifiers.AddModifier(_gravityModifier);
            _movement.SmoothingModifiers.AddModifier(_smoothingModifier);

            while (Vector3.Distance(_movement.transform.position, pullTowards.position) > 2f && elapsedTime < duration)
            {
                yield return new WaitForFixedUpdate();

                elapsedTime += Time.fixedDeltaTime;

                Vector3 force = Time.fixedDeltaTime * _pullSpeed * (pullTowards.position - _movement.transform.position).normalized;

                _movement.Move(force);

                _movement.gravityForce.y = force.y;

                //_movement.SetVelocity(force);
            }

            if (!_movement.Grounded)
            {
                _movement.Landed += OnLanded;
            }
            else
            {
                //_movement.GravityModifiers.RemoveModifier(_gravityModifier);
                _movement.SmoothingModifiers.RemoveModifier(_smoothingModifier);
            }

            _PullLoop = null;
        }

        private void OnLanded(GameObject _1, float _2)
        {
            //_movement.GravityModifiers.RemoveModifier(_gravityModifier);
            _movement.SmoothingModifiers.RemoveModifier(_smoothingModifier);

            _movement.Landed -= OnLanded;
        }

        public void OnRespawn(Transform respawnPoint)
        {
            StopPull();
        }

        /*private void OnLevelStateChanged(LevelState state)
        {
            if (state == LevelState.Started)
            {
                for (int i = 0; i < NetworkManager.Singleton.SpawnManager.PlayerObjects.Count; i++)
                {
                    NetworkObject player = NetworkManager.Singleton.SpawnManager.PlayerObjects[i];

                    if (!player.IsOwner)
                    {
                        GrapplingHookVisual visuals = player.GetComponentInChildren<GrapplingHookVisual>();

                        visuals.Initialize(_moveSpeed);

                        //Debug.Log(player.OwnerClientId);

                        _clientHookDictionary.Add(
                            player.OwnerClientId,
                            visuals
                            );
                    }
                }

                Debug.Log(_clientHookDictionary.Count);

                LevelManager.Instance.LevelStateChanged -= OnLevelStateChanged;
            }
        }*/
    } 
}