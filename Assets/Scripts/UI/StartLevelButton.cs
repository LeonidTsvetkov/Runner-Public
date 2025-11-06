using UnityEngine;

namespace FPRunner.UI
{
	public class StartLevelButton : MonoBehaviour
	{
		public void OnPressed()
		{
			SceneLoader.Instance.LoadStoredScene();
		}
	}
}