using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace DriftMaster.Audio
{
    public sealed class UiButtonAudioListener : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler, ISelectHandler, ISubmitHandler
    {
        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
            if (button == null)
            {
                enabled = false;
                return;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (button == null || !button.interactable) return;
            UiAudioChannel.Instance?.PlayHover();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (button == null || !button.interactable) return;
            UiAudioChannel.Instance?.PlayPress();
        }

        public void OnSelect(BaseEventData eventData)
        {
            if (button == null || !button.interactable) return;
            UiAudioChannel.Instance?.PlaySelectHover();
        }

        public void OnSubmit(BaseEventData eventData)
        {
            if (button == null || !button.interactable) return;
            UiAudioChannel.Instance?.PlayPress();
        }
    }
}
