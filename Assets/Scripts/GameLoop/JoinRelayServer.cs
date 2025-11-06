using Unity.Services.Relay;
using UnityEngine;

namespace FPRunner
{
	public class JoinRelayServer : MonoBehaviour
	{
		private async void JoinRelay(string joinCode)
		{
			await RelayService.Instance.JoinAllocationAsync(joinCode);
		}
	}
}