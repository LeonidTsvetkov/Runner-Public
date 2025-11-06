using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public class RespawnableObject : NetworkBehaviour
	{
		public event Action<Transform> Respawned;

		protected Transform initialRespawn;
		protected Transform currentRespawnPoint;

		private bool _initialized;

		private readonly List<IRespawnHandler> _respawnHandlers = new List<IRespawnHandler>();

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
			{
                enabled = false;
				return;
			}

            IRespawnHandler[] respawnHandlers = GetComponentsInChildren<IRespawnHandler>();

			SetRespawnPoint(FindFirstObjectByType<InitialRespawn>().transform);

            for (int i = 0; i < respawnHandlers.Length; i++)
                AddRespawnHandler(respawnHandlers[i]);

            _initialized = true;
        }

		private void Start()
		{
			StartCoroutine(RespawnOnInitialized());
        }

        public void AddRespawnHandler(IRespawnHandler handler)
		{
			_respawnHandlers.Add(handler);
		}
		public void RemoveRespawnHandler(IRespawnHandler handler)
		{
			_respawnHandlers.Remove(handler);
		}

        public void SetRespawnPoint(Transform point)
		{
            currentRespawnPoint = point;
        }
		public void ResetRespawnPoint()
		{
			currentRespawnPoint = initialRespawn;
		}

		public void Respawn()
		{
			for (int i = 0; i < _respawnHandlers.Count; i++)
			{
				_respawnHandlers[i].OnRespawn(currentRespawnPoint);
			}

			Respawned?.Invoke(currentRespawnPoint);
        }

		private IEnumerator RespawnOnInitialized()
		{
			while (!_initialized)
			{
				yield return null;
			}

			Respawn();
		}
	} 
}