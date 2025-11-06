using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public class PlayerSpawner : NetworkBehaviour
	{
        [SerializeField]
        private NetworkObject _playerPrefab;

        public override void OnNetworkSpawn()
        {
            if (!IsServer)
            {
                Destroy(this);
                return;
            }

            LevelManager.Instance.AllClientsLoaded += OnAllClientsConnected;
        }
        private void OnDisable()
        {
            LevelManager.Instance.AllClientsLoaded -= OnAllClientsConnected;
        }

        private void OnAllClientsConnected()
        {
            Debug.Log("All connected");

            for (int i = 0; i < NetworkManager.Singleton.ConnectedClientsIds.Count; i++)
            {
                NetworkObject playerObject = NetworkManager.Singleton.SpawnManager.InstantiateAndSpawn(_playerPrefab, NetworkManager.Singleton.ConnectedClientsIds[i], true, true);
                playerObject.name = "PLAYER " + NetworkManager.Singleton.ConnectedClientsIds[i];
            }
        }
    } 
}