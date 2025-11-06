using System.Collections.Generic;
using Unity.Netcode;

namespace FPRunner
{
    public class RaceEnd : NetworkBehaviour
	{
        private readonly HashSet<ulong> _readyPlayers = new HashSet<ulong>();

        public override void OnNetworkSpawn()
        {
            if (!IsServer)
            {
                Destroy(this);
                return;
            }

            LevelManager.Instance.FinishedRace += OnFinishedRace;
        }
        private void OnDisable()
        {
            LevelManager.Instance.FinishedRace -= OnFinishedRace;
        }

        public void EndRace(LevelState levelState)
        {
            LevelManager.Instance.SetLevelStateRpc(levelState);

            //TEMP
            NetworkManager.Singleton.SceneManager.LoadScene("MainMenuScene", UnityEngine.SceneManagement.LoadSceneMode.Single);
        }

        private void OnFinishedRace(ulong id)
        {
            if (!_readyPlayers.Contains(id))
            {
                _readyPlayers.Add(id);

                if (_readyPlayers.Count == NetworkManager.Singleton.ConnectedClients.Count)
                {
                    EndRace(LevelState.Ended);
                }
            }
        }
    }
}