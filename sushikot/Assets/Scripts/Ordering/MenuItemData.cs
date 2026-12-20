using UnityEngine;

namespace Sushikot.Ordering
{
    /// <summary>One dish or drink on the restaurant menu.</summary>
    [CreateAssetMenu(menuName = "Sushikot/Menu Item", fileName = "MenuItem")]
    public class MenuItemData : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;
        [SerializeField] private MenuCategory category;

        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public MenuCategory Category => category;
    }
}
