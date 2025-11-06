using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Unity.Netcode;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using System.Collections.Generic;

namespace FPRunner.UI
{
	public class UIManager : Singleton<UIManager>
	{
		[SerializeField]
		private Image _blackImage;
		[SerializeField]
		private Image _whiteImage;

        private readonly List<GameObject> _activeWindows = new();

        private InputSystemUIInputModule _uiInput;

        protected override void Awake()
        {
            base.Awake();

            _uiInput = FindFirstObjectByType<InputSystemUIInputModule>();
        }
        private void OnEnable()
        {
            _uiInput.cancel.action.performed += OnCancel;
        }
        private void OnDisable()
        {
            _uiInput.cancel.action.performed -= OnCancel;
        }

        public void OpenWindow(GameObject window)
        {
            if (!_activeWindows.Contains(window))
            {
                window.SetActive(true);
                _activeWindows.Add(window);
            }
        }
        public void CloseWindow(GameObject window)
        {
            if (_activeWindows.Contains(window))
            {
                window.SetActive(false);
                _activeWindows.Remove(window);
            }
        }

        private void OnCancel(InputAction.CallbackContext _)
        {
            if (_activeWindows.Count > 0)
            {
                CloseWindow(_activeWindows[^1]);
            }
        }

        #region FX
        public void FadeInBlack()
        {
			_blackImage.color = new Color(_blackImage.color.r, _blackImage.color.g, _blackImage.color.b, 0f);
        }
        public void FadeOutBlack()
        {
            _blackImage.color = new Color(_blackImage.color.r, _blackImage.color.g, _blackImage.color.b, 1f);
        }
        public void FadeInWhite()
        {
            _whiteImage.color = new Color(_blackImage.color.r, _blackImage.color.g, _blackImage.color.b, 0f);
        }
        public void FadeOutWhite()
        {
            _whiteImage.color = new Color(_blackImage.color.r, _blackImage.color.g, _blackImage.color.b, 1f);
        }
        public void FadeInBlack(float overTime)
		{
			_blackImage.DOFade(0f, overTime);
		}
		public void FadeOutBlack(float overTime)
		{
			_blackImage.DOFade(1f, overTime);
		}
		public void FadeInWhite(float overTime)
		{
			_whiteImage.DOFade(0f, overTime);
		}
		public void FadeOutWhite(float overTime)
		{
			_whiteImage.DOFade(1f, overTime);
		}

		[Rpc(SendTo.Everyone)]
		public void FadeInBlackRpc()
		{
			FadeInBlack();
		}
        [Rpc(SendTo.Everyone)]
        public void FadeOutBlackRpc()
        {
            _blackImage.color = new Color(_blackImage.color.r, _blackImage.color.g, _blackImage.color.b, 1f);
        }
        [Rpc(SendTo.Everyone)]
        public void FadeInWhiteRpc()
        {
            _whiteImage.color = new Color(_blackImage.color.r, _blackImage.color.g, _blackImage.color.b, 0f);
        }
        [Rpc(SendTo.Everyone)]
        public void FadeOutWhiteRpc()
        {
            _whiteImage.color = new Color(_blackImage.color.r, _blackImage.color.g, _blackImage.color.b, 1f);
        }
        [Rpc(SendTo.Everyone)]
        public void FadeInBlackRpc(float overTime)
        {
            _blackImage.DOFade(0f, overTime);
        }
        [Rpc(SendTo.Everyone)]
        public void FadeOutBlackRpc(float overTime)
        {
            _blackImage.DOFade(1f, overTime);
        }
        [Rpc(SendTo.Everyone)]
        public void FadeInWhiteRpc(float overTime)
        {
            _whiteImage.DOFade(0f, overTime);
        }
        [Rpc(SendTo.Everyone)]
        public void FadeOutWhiteRpc(float overTime)
        {
            _whiteImage.DOFade(1f, overTime);
        }
        #endregion
    }
}