using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
    public class ClientLoadedNotifier : NetworkBehaviour
    {
        private void Start()
        {
            if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsClient)
                NotifyServerRpc(NetworkManager.LocalClientId);
            else
                StartCoroutine(WaitUntilServerStarts());
        }

        private IEnumerator WaitUntilServerStarts()
        {
            while (!(NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsClient))
            {
                yield return null;
            }

            NotifyServerRpc(NetworkManager.LocalClientId);
        }

        [Rpc(SendTo.Server)]
        private void NotifyServerRpc(ulong id)
        {
            LevelManager.Instance.NotifyClientLoaded(id);
        }
    } 
}