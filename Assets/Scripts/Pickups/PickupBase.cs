using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public class PickupBase : NetworkBehaviour
	{
        public event Action<GameObject> Taken;
        public event Action Respawned;

        [SerializeField]
        private bool _isLocal;

        [Space]

        [SerializeField]
        protected GameObject pickupGFX;
        [SerializeField]
        protected bool canRespawn = true;
        [SerializeField]
        protected float respawnTime = 3f;

        protected bool isActive = true;

        private Collider _collider;

        private Coroutine _RespawnLoop;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
            _collider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!(other.TryGetComponent(out NetworkObject networkObject) && networkObject.IsOwner))
                return;

            if (isActive)
            {
                OnPickup(other.gameObject);

                Taken?.Invoke(other.gameObject);

                TogglePickup(false);

                if (!_isLocal)
                {
                    TogglePickupRpc(false);
                }
            }
        }

        protected virtual void OnPickup(GameObject whoPickedUp) { }

        private void TogglePickup(bool enabled)
        {
            pickupGFX.SetActive(enabled);
            _collider.enabled = enabled;
            isActive = enabled;

            if (!enabled)
            {
                if (canRespawn)
                {
                    if (_RespawnLoop != null)
                        StopCoroutine(_RespawnLoop);

                    _RespawnLoop = StartCoroutine(RespawnLoop());
                }
            }
            else
            {
                Respawned?.Invoke();
            }
        }

        [Rpc(SendTo.NotMe)]
        private void TogglePickupRpc(bool enabled)
        {
            TogglePickup(enabled);
        }

        private IEnumerator RespawnLoop()
        {
            float timer = respawnTime;

            while (timer > 0f)
            {
                timer -= Time.deltaTime;

                yield return null;
            }

            TogglePickup(true);

            if (!_isLocal)
            {
                TogglePickupRpc(true);
            }

            _RespawnLoop = null;
        }
    } 
}