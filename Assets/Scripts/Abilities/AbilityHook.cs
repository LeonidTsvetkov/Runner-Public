using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
    public class AbilityHook : AbilityBase
    {
        [SerializeField]
        private float _maxDistance = 20f;
        [SerializeField]
        private LayerMask _layerMask;

        private GrapplingHookVisual _visuals;
        private RaycastHit _rayHit;
        private Transform _caster;
        private Transform _target;
        private ulong _casterId;
        private NetworkObject _targetNetworkObj;

        private Coroutine _PullLoop;

        private void Awake()
        {
            _visuals = GetComponent<GrapplingHookVisual>();
        }

        protected override bool CanUse(NetworkObject caster)
        {
            return true;
        }

        /*protected override async Task HandleLogic()
        {
            Transform cameraTransform = Caster.GetComponent<PlayerCamera>().Camera.transform;

            if (Physics.SphereCast(cameraTransform.position,
                                   1f,
                                   cameraTransform.forward,
                                   out _rayHit,
                                   _hookDistance,
                                   LayerMask.GetMask("Player")))
            {
                _isActive = true;

                _target = _rayHit.transform;

                FireHookRpc(_target.GetComponent<NetworkObject>().NetworkObjectId);
                _visuals.FireHook(Caster.transform, _target);

                _visuals.Done += OnVisualsDone;

                await WaitUntilCondition(() => !_isActive);
            }

            Debug.Log("Done");
        }

        protected override void HandleVisuals()
        {
            if (Caster != null && Caster.gameObject == gameObject && _target != null)
            {
                _visuals.FireHook(Caster.transform, _target);
                _visuals.Done += OnVisualsDone;
            }
        }

        [Rpc(SendTo.NotMe)]
        private void FireHookRpc(ulong targetId)
        {
            Transform target = NetworkManager.Singleton.SpawnManager.SpawnedObjects[targetId].transform;

            if (target != null)
            {
                _visuals.FireHook(Caster.transform, target);
            }
        }

        private void OnVisualsDone()
        {
            _isActive = false;

            _visuals.Done -= OnVisualsDone;
        }

        private async Task WaitUntilCondition(Func<bool> condition)
        {
            while (!condition())
            {
                await Task.Delay(250);
            }
        }
        */

        protected override void OnActivate(NetworkObject caster)
        {
            PlayerCamera casterCameraObject = caster.GetComponent<PlayerCamera>();

            _casterId = caster.NetworkObjectId;

            if (Physics.SphereCast(casterCameraObject.Camera.transform.position,
                                   1.5f,
                                   casterCameraObject.Camera.transform.forward,
                                   out _rayHit,
                                   _maxDistance,
                                   _layerMask,
                                   QueryTriggerInteraction.Ignore))
            {
                _target = _rayHit.transform;

                if (_rayHit.collider.CompareTag("Player"))
                {
                    _targetNetworkObj = _target.GetComponent<NetworkObject>();

                    FireHookRpc(_casterId, _targetNetworkObj.NetworkObjectId);
                    _visuals.FireHook(caster.transform, _target);

                    _visuals.RetractStart += OnRetractStart;
                    _visuals.Done += OnVisualsDone;
                }
                else
                {
                    FireHookRpc(_casterId, _rayHit.point.x, _rayHit.point.y, _rayHit.point.z);
                    _visuals.FireHook(caster.transform, _rayHit.point);

                    _visuals.Done += OnVisualsDone;
                }
            }
            else
            {
                Vector3 point = casterCameraObject.Camera.transform.position + casterCameraObject.Camera.transform.forward * _maxDistance;

                FireHookRpc(_casterId, point.x, point.y, point.z);
                _visuals.FireHook(caster.transform, point);
                
                _visuals.Done += OnVisualsDone;
            }
        }

        [Rpc(SendTo.NotMe)]
        private void FireHookRpc(ulong casterId, ulong targetId)
        {
            _caster = NetworkManager.Singleton.SpawnManager.SpawnedObjects[casterId].transform;
            _target = NetworkManager.Singleton.SpawnManager.SpawnedObjects[targetId].transform;

            if (_target != null)
            {
                _visuals.FireHook(_caster, _target);
            }
        }
        [Rpc(SendTo.NotMe)]
        private void FireHookRpc(ulong casterId, float x, float y, float z)
        {
            _caster = NetworkManager.Singleton.SpawnManager.SpawnedObjects[casterId].transform;

            _visuals.FireHook(_caster, new Vector3(x, y, z));
        }

        private void OnRetractStart(float retractionTime)
        {
            StartPullRpc(_targetNetworkObj.NetworkObjectId, _casterId, retractionTime, RpcTarget.Single(_targetNetworkObj.OwnerClientId, RpcTargetUse.Temp));

            _visuals.RetractStart -= OnRetractStart;
        }

        private void OnVisualsDone()
        {
            OnAbilityCompleted?.Invoke(this, IndexInPool);

            //StopPullRpc(RpcTarget.Single(_targetNetworkObj.OwnerClientId, RpcTargetUse.Temp));

            _visuals.RetractStart -= OnRetractStart;
            _visuals.Done -= OnVisualsDone;
        }

        private void StartPull(Transform target, Transform pullTowards, float retractionTime)
        {
            if (_PullLoop != null)
                StopCoroutine(_PullLoop);

            _PullLoop = StartCoroutine(PullLoop(
                target.GetComponent<PhysicalMovement>(),
                pullTowards,
                retractionTime));
        }

        //private void StopPull()
        //{
        //    if (_PullLoop != null)
        //    {
        //        StopCoroutine(_PullLoop);
        //        _PullLoop = null;
        //    }
        //}

        [Rpc(SendTo.SpecifiedInParams)]
        private void StartPullRpc(ulong targetId, ulong casterId, float retractionTime, RpcParams rpcParams = default)
        {
            StartPull(NetworkManager.Singleton.SpawnManager.SpawnedObjects[targetId].transform,
                NetworkManager.Singleton.SpawnManager.SpawnedObjects[casterId].transform,
                retractionTime);
        }

        //[Rpc(SendTo.SpecifiedInParams)]
        //private void StopPullRpc(RpcParams rpcParams = default)
        //{
        //    StopPull();
        //}

        private IEnumerator PullLoop(PhysicalMovement movement, Transform pullTowards, float duration)
        {
            Vector3 startPos = movement.transform.position;
            float elapsedTime = 0f;
            float t;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;

                t = Mathf.Clamp01(elapsedTime / duration);

                movement.TeleportTo(Vector3.Lerp(startPos, pullTowards.position, t));

                yield return null;
            }

            _PullLoop = null;
        }
    }
}