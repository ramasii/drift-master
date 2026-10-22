using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace DriftMaster.UI
{
    /// <summary>
    /// Tombol yang berubah sprite saat ditekan (pressed) dan kembali ke sprite normal saat dilepas (unpressed).
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class PressureButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private Sprite unpressedSprite;
        [SerializeField] private Sprite pressedSprite;

        private Image image;

        private void Awake()
        {
            image = GetComponent<Image>();
            if (image != null && unpressedSprite != null)
            {
                image.sprite = unpressedSprite;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (image != null && pressedSprite != null)
            {
                image.sprite = pressedSprite;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            ResetSprite();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ResetSprite();
        }

        private void ResetSprite()
        {
            if (image != null && unpressedSprite != null)
            {
                image.sprite = unpressedSprite;
            }
        }
    }
}