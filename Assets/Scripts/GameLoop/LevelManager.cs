using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
    public class LevelManager : NetworkSingletonNonPersistent<LevelManager>
    {
        public event Action AllClientsLoaded;
        public event Action AllPlayersReady;
        public event Action<ulong> ClientLoaded;
        public event Action<ulong> PlayerReady;
        public event Action<ulong> FinishedRace;

        public event Action<LevelState> LevelStateChanged;

        private readonly HashSet<ulong> _readyClients = new HashSet<ulong>();
        private readonly HashSet<ulong> _readyPlayers = new HashSet<ulong>();

        private LevelState _currentState = LevelState.Loading;

        public LevelState CurrentState => _currentState;

        public bool allClientsLoaded => _readyClients.Count >= NetworkManager.Singleton.ConnectedClients.Count;
        public bool allPlayersReady => _readyClients.Count >= NetworkManager.Singleton.ConnectedClients.Count;

        public void NotifyClientLoaded(ulong clientId)
        {
            if (!_readyClients.Contains(clientId))
            {
                _readyClients.Add(clientId);

                ClientLoaded?.Invoke(clientId);

                Debug.Log("Ready: " + _readyClients.Count + ", Total: " + NetworkManager.Singleton.ConnectedClients.Count);

                if (_readyClients.Count >= NetworkManager.Singleton.ConnectedClients.Count)
                {
                    AllClientsLoaded?.Invoke();
                }
            }

            //Debug.Log("Client with ID: " + clientId + " is loaded");
        }
        public void NotifyPlayerReady(ulong clientId)
        {
            if (!_readyPlayers.Contains(clientId))
            {
                _readyPlayers.Add(clientId);

                PlayerReady?.Invoke(clientId);

                if (_readyPlayers.Count >= NetworkManager.Singleton.ConnectedClients.Count)
                {
                    SetLevelStateRpc(LevelState.NotStarted);

                    AllPlayersReady?.Invoke();
                }
            }

            //Debug.Log("Player with ID: " + clientId + " is ready");
        }
        public void NotifyClientFinishedRace(ulong clientId)
        {
            FinishedRace?.Invoke(clientId);
        }

        [Rpc(SendTo.Everyone)]
        public void SetLevelStateRpc(LevelState state)
        {
            if (_currentState != state)
            {
                _currentState = state;

                LevelStateChanged?.Invoke(state);
            }
        }
    } 
}