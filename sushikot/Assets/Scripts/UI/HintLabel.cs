using UnityEngine;
using UnityEngine.UI;

namespace Sushikot.UI
{
    /// <summary>A text on screen that can be shown with a message or hidden.</summary>
    [RequireComponent(typeof(Text))]
    public class HintLabel : MonoBehaviour
    {
        private Text label;

        private void Awake()
        {
            label = GetComponent<Text>();
        }

        public void Show(string message)
        {
            label.text = message;
            label.enabled = true;
        }

        public void Hide()
        {
            label.enabled = false;
        }
    }
}
