using UnityEngine;
using UnityEngine.UI;

namespace Sushikot.UI.Ordering
{
    /// <summary>A button that looks different when it is the selected tab.</summary>
    public class TabButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color selectedColor = Color.yellow;

        public Button Button => button;

        public void SetSelected(bool selected) => background.color = selected ? selectedColor : normalColor;
    }
}
