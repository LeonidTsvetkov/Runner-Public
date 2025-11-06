using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	[RequireComponent(typeof(Collider))]
	public class RespawnCheckpoint : NetworkBehaviour
	{
        private Collider _collider;

        protected virtual bool DisableOnActivation => true;

        private bool _activated;

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
            {
                enabled = false;
                return;
            }

            _collider = GetComponent<Collider>();
            _collider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_activated && other.CompareTag("Player") && other.TryGetComponent(out RespawnableObject respawnableObject) && respawnableObject.IsOwner)
            {
                respawnableObject.SetRespawnPoint(transform);

                OnActivated(respawnableObject);

                if (DisableOnActivation)
                    _activated = true;
            }
        }

        protected virtual void OnActivated(RespawnableObject respawnable) { }
    } 
}