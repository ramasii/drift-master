using UnityEngine;

namespace DriftMaster.UI
{
    /// <summary>
    /// Base class for full-screen UI panels (game over, pause, etc).
    /// Open/close is driven by <see cref="UiScreenManager"/>, never by the panel itself.
    /// </summary>
    public abstract class UiPanel : MonoBehaviour
    {
        public bool IsOpen => gameObject.activeSelf;

        public virtual void Open() => gameObject.SetActive(true);

        public virtual void Close() => gameObject.SetActive(false);
    }
}
