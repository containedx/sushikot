using System;
using UnityEngine;
using UnityEngine.UI;

namespace Sushikot.UI.Ordering
{
    /// <summary>A menu card: icon, name and one action button (e.g. ADD or REMOVE).</summary>
    public class MenuItemView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private Text nameLabel;
        [SerializeField] private Button button;
        [SerializeField] private Text buttonLabel;

        public void Bind(Sprite iconSprite, string title, string buttonText, Action onClick)
        {
            icon.sprite = iconSprite;
            nameLabel.text = title;
            buttonLabel.text = buttonText;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick());
        }
    }
}
