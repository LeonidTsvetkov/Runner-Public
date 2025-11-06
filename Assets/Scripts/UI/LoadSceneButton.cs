using Udar.SceneManager;
using UnityEngine;

namespace FPRunner.UI
{
	public class LoadSceneButton : MonoBehaviour
	{
		public void LoadScene(SceneFieldRef sceneFieldRef)
		{
			SceneLoader.Instance.LoadSceneAdditive(sceneFieldRef.SceneField.Name);
		}
	}
}