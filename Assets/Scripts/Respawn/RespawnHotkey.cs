using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public class RespawnHotkey : NetworkBehaviour
	{
        private RespawnableObject _respawnableObject;

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
            {
                enabled = false;
                return;
            }

            _respawnableObject = GetComponent<RespawnableObject>();
        }

        private void Update()
        {
            if (Input.GetKeyUp(KeyCode.R))
            {
                _respawnableObject.Respawn();
            }
        }
    } 
}