using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public class PlayerRespawn : NetworkBehaviour
	{
        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
                enabled = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out RespawnableObject obj) && obj.IsOwner)
            {
                obj.Respawn();
            }
        }
    } 
}