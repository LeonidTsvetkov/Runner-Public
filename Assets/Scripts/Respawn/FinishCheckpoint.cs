using FPRunner.UI;
using Unity.Netcode;
using UnityEngine;

namespace FPRunner
{
	public class FinishCheckpoint : RespawnCheckpoint
	{
        protected override bool DisableOnActivation => false;

        protected override void OnActivated(RespawnableObject respawnable)
        {
            UIManager.Instance.FadeOutBlack(1f);

            LevelManager.Instance.NotifyClientFinishedRace(NetworkManager.Singleton.LocalClientId);

            NotifyServerRpc(NetworkManager.Singleton.LocalClientId);
        }

        [Rpc(SendTo.Server)]
        private void NotifyServerRpc(ulong id)
        {
            LevelManager.Instance.NotifyClientFinishedRace(id);
        }
    } 
}