using UnityEngine;
using UnityEngine.SceneManagement;

namespace FPRunner
{
	public static class LoadSingletons
	{
		[RuntimeInitializeOnLoadMethod]
		private static void Init()
		{
			SceneManager.LoadScene("LoadOnStartupScene", LoadSceneMode.Additive);
		}
	}
}