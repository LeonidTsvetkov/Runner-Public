using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FPRunner.UI
{
	public class SceneLoader : NetworkSingleton<SceneLoader>
	{
        [SerializeField]
        private string _sceneToLoad;

        public void SetScene(string sceneName)
        {
            if (NetworkManager.Singleton.IsServer)
                _sceneToLoad = sceneName;
        }

        public void LoadScene(string sceneName)
        {
            if (NetworkManager.Singleton.IsServer)
                NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
        public void LoadSceneAdditive(string sceneName)
        {
            if (NetworkManager.Singleton.IsServer)
                NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
        }
        public void LoadStoredScene()
		{
            if (NetworkManager.Singleton.IsServer)
                NetworkManager.Singleton.SceneManager.LoadScene(_sceneToLoad, LoadSceneMode.Single);
        }
        public void LoadStoredSceneAdditive()
        {
            if (NetworkManager.Singleton.IsServer)
                NetworkManager.Singleton.SceneManager.LoadScene(_sceneToLoad, LoadSceneMode.Additive);
        }
    } 
}