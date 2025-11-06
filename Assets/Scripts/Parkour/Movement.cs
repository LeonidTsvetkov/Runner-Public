using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public abstract class Movement : NetworkBehaviour
	{
        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
                enabled = false;
        }

        public abstract void Move(Vector3 moveDelta);
    }
}