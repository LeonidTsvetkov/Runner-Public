using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FPRunner.UI
{
	[RequireComponent(typeof(Button))]
	public class UIButton : MonoBehaviour, ISelectHandler, IPointerEnterHandler
	{
		private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }
        private void OnEnable()
        {
            _button.onClick.AddListener(OnPressed);
        }
        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnPressed);
        }

        private void OnPressed()
        {
            AudioManager.Instance.PlaySound2D(AudioManager.Instance.UISounds.Pressed);
        }
        public void OnSelect(BaseEventData eventData)
        {
            AudioManager.Instance.PlaySound2D(AudioManager.Instance.UISounds.Hover);
        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            AudioManager.Instance.PlaySound2D(AudioManager.Instance.UISounds.Hover);
        }
    }
}