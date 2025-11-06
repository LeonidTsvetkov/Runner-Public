using UnityEngine;

namespace FPRunner.UI
{
	public class LevelGameLoopUI : MonoBehaviour
	{
        [SerializeField]
        private float _fadeInTimeOnStart = 1f;
        [SerializeField]
        private float _fadeOutTimeOnEnd = 1f;

        private void OnEnable()
        {
            LevelManager.Instance.LevelStateChanged += OnLevelStateChanged;
        }
        private void OnDisable()
        {
            LevelManager.Instance.LevelStateChanged -= OnLevelStateChanged;
        }
        private void Start()
        {
            if (LevelManager.Instance.CurrentState == LevelState.Loading)
                UIManager.Instance.FadeOutBlack();
        }

        private void OnLevelStateChanged(LevelState state)
        {
            if (state == LevelState.NotStarted)
                UIManager.Instance.FadeInBlack(_fadeInTimeOnStart);
            else if (state == LevelState.Ended)
                UIManager.Instance.FadeOutBlack(_fadeOutTimeOnEnd);
        }
    }
}