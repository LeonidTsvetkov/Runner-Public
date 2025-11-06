using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public class RaceStarter : NetworkBehaviour
	{
        [SerializeField]
        private float _countdownDelay = 2f;
        [SerializeField]
		private int _startCountdown = 3;

        private Coroutine _CountdownLoop;

        public override void OnNetworkSpawn()
        {
			if (!IsServer)
			{
				Destroy(this);
				return;
			}

            LevelManager.Instance.AllPlayersReady += OnAllPlayersReady;
        }
        private void OnDisable()
        {
            LevelManager.Instance.AllPlayersReady -= OnAllPlayersReady;
        }

        private void OnAllPlayersReady()
        {
            BeginCountdown();
        }

        public void BeginCountdown()
		{
            _CountdownLoop ??= StartCoroutine(CountdownLoop());
		}
		public void StopCountdown()
		{
			if (_CountdownLoop != null)
			{
				StopCoroutine(_CountdownLoop);
				_CountdownLoop = null;
			}
		}

		private IEnumerator CountdownLoop()
		{
			yield return new WaitForSeconds(_countdownDelay);

            float timer = _startCountdown;

			while (timer > 0f)
			{
				timer -= Time.deltaTime;

				yield return null;
			}

            LevelManager.Instance.SetLevelStateRpc(LevelState.Started);

			_CountdownLoop = null;
		}
	}
}