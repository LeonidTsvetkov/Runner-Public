using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

namespace FPRunner
{
	public class MultiplayerButtonsUI : NetworkBehaviour
	{
        [SerializeField]
		private Button _hostButton;
		[SerializeField]
		private Button _clientButton;

        private void Start()
        {
			if (NetworkManager.Singleton.IsServer || NetworkManager.Singleton.IsClient)
			{
				Destroy(gameObject);
				return;
			}

			_hostButton.onClick.AddListener(() => {
				NetworkManager.Singleton.StartHost();
				Hide();
				});
            _clientButton.onClick.AddListener(() => {
                NetworkManager.Singleton.StartClient();
                Hide();
            });
        }

        private void Hide()
		{
			gameObject.SetActive(false);
		}
    } 
}