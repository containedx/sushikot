using System;
using UnityEngine;
using UnityEngine.UI;

namespace Sushikot.UI
{
    /// <summary>A retro "Windows" style window that can be shown, hidden and closed with its X button.</summary>
    public class RetroWindow : MonoBehaviour
    {
        [SerializeField] private Button closeButton;

        /// <summary>Raised when the player clicks the window's X. Whoever opened the window decides what closing means.</summary>
        public event Action CloseRequested;

        private void Awake()
        {
            closeButton.onClick.AddListener(() => CloseRequested?.Invoke());
        }

        public void Show() => gameObject.SetActive(true);

        public void Hide() => gameObject.SetActive(false);
    }
}
