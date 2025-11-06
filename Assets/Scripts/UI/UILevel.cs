using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

namespace FPRunner.UI
{
	public class UILevel : MonoBehaviour
	{
		[SerializeField]
		private Image _image;

		private string _sceneName;

		public void Initialize(string sceneName)
		{
            _sceneName = sceneName;
        }

		public void OnPressed()
		{
			SceneLoader.Instance.SetScene(_sceneName);
			SceneLoader.Instance.LoadScene("LobbyScene");
		}
    } 
}