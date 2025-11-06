using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

namespace FPRunner
{
	public class ServerStarter : NetworkBehaviour
    {
        [SerializeField]
        private UnityEvent ServerStarted;
        [SerializeField]
        private UnityEvent ServerStopped;

        public void StartServer()
        {
            if (!NetworkManager.Singleton.IsHost)
            {
                NetworkManager.Singleton.OnServerStarted += OnServerStarted;
                NetworkManager.Singleton.StartHost();
            }
            else
                ServerStarted.Invoke();
        }
        public void StopServer()
        {
            if (NetworkManager.Singleton.IsHost)
            {
                NetworkManager.Singleton.OnServerStopped += OnServerStopped;
                NetworkManager.Singleton.Shutdown();
            }
            else
                ServerStopped.Invoke();
        }

        public void OnServerStarted()
        {
            Debug.Log("Server Started");

            ServerStarted.Invoke();

            NetworkManager.Singleton.OnServerStarted -= OnServerStarted;
        }
        public void OnServerStopped(bool _)
        {
            Debug.Log("Server Stopped");

            ServerStopped.Invoke();

            NetworkManager.Singleton.OnServerStopped -= OnServerStopped;
        }
    }
}