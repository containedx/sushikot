using System.Linq;
using Sushikot.Ordering;
using UnityEngine;
using UnityEngine.UI;

namespace Sushikot.UI.Ordering
{
    /// <summary>
    /// The order menu's content: MENU tab (items of the chosen category, each with ADD)
    /// and CART tab (what was added, each with REMOVE). Owns the player's cart.
    /// </summary>
    public class OrderMenuView : MonoBehaviour
    {
        [Header("Menu")]
        [SerializeField] private MenuItemData[] catalog;

        [Header("Tabs")]
        [SerializeField] private TabButton menuTab;
        [SerializeField] private TabButton cartTab;
        [SerializeField] private Text cartTabLabel;

        [Header("Categories")]
        [SerializeField] private GameObject categoryBar;
        [Tooltip("One per MenuCategory, in the same order as the enum.")]
        [SerializeField] private TabButton[] categoryTabs;

        [Header("List")]
        [SerializeField] private Transform listRoot;
        [SerializeField] private MenuItemView itemViewPrefab;
        [SerializeField] private GameObject emptyCartLabel;
        [SerializeField] private Button orderButton;

        private readonly Cart cart = new Cart();
        private bool showingCart;
        private MenuCategory category = MenuCategory.Sushi;

        public Cart Cart => cart;

        private void Awake()
        {
            menuTab.Button.onClick.AddListener(() => ShowCart(false));
            cartTab.Button.onClick.AddListener(() => ShowCart(true));

            for (int i = 0; i < categoryTabs.Length; i++)
            {
                var tabCategory = (MenuCategory)i;
                categoryTabs[i].Button.onClick.AddListener(() => SelectCategory(tabCategory));
            }

            orderButton.onClick.AddListener(PlaceOrder);
            cart.Changed += Refresh;
        }

        private void OnEnable() => Refresh();

        private void ShowCart(bool cartVisible)
        {
            showingCart = cartVisible;
            Refresh();
        }

        private void SelectCategory(MenuCategory newCategory)
        {
            category = newCategory;
            Refresh();
        }

        private void Refresh()
        {
            menuTab.SetSelected(!showingCart);
            cartTab.SetSelected(showingCart);
            cartTabLabel.text = $"CART ({cart.TotalCount})";

            categoryBar.SetActive(!showingCart);
            for (int i = 0; i < categoryTabs.Length; i++)
                categoryTabs[i].SetSelected((MenuCategory)i == category);

            ClearList();
            if (showingCart) ListCart();
            else ListCategory();

            emptyCartLabel.SetActive(showingCart && cart.TotalCount == 0);
            orderButton.gameObject.SetActive(showingCart);
            orderButton.interactable = cart.TotalCount > 0;
        }

        // Placeholder: what happens with a placed order (kitchen, delivery...) comes later.
        private void PlaceOrder()
        {
            string order = string.Join(", ", cart.Items.Select(item => $"{item.DisplayName} x{cart.QuantityOf(item)}"));
            Debug.Log($"Order placed: {order}");

            showingCart = false;
            cart.Clear(); // raises Changed -> Refresh
        }

        private void ListCategory()
        {
            foreach (MenuItemData item in catalog)
                if (item.Category == category)
                    CreateView().Bind(item.Icon, item.DisplayName, "ADD", () => cart.Add(item));
        }

        private void ListCart()
        {
            foreach (MenuItemData item in cart.Items)
                CreateView().Bind(item.Icon, $"{item.DisplayName} x{cart.QuantityOf(item)}", "REMOVE", () => cart.RemoveOne(item));
        }

        private MenuItemView CreateView() => Instantiate(itemViewPrefab, listRoot);

        private void ClearList()
        {
            foreach (Transform child in listRoot)
            {
                child.gameObject.SetActive(false); // out of the layout right away; destroyed at the end of the frame
                Destroy(child.gameObject);
            }
        }
    }
}
