using System;
using System.Collections.Generic;

namespace Sushikot.Ordering
{
    /// <summary>What the player wants to order: menu items with quantities, in the order they were added.</summary>
    public class Cart
    {
        private readonly List<MenuItemData> items = new List<MenuItemData>();
        private readonly Dictionary<MenuItemData, int> quantities = new Dictionary<MenuItemData, int>();

        public event Action Changed;

        public IReadOnlyList<MenuItemData> Items => items;
        public int TotalCount { get; private set; }

        public int QuantityOf(MenuItemData item) => quantities.TryGetValue(item, out int quantity) ? quantity : 0;

        public void Add(MenuItemData item)
        {
            if (quantities.TryGetValue(item, out int quantity))
            {
                quantities[item] = quantity + 1;
            }
            else
            {
                quantities[item] = 1;
                items.Add(item);
            }

            TotalCount++;
            Changed?.Invoke();
        }

        public void RemoveOne(MenuItemData item)
        {
            if (!quantities.TryGetValue(item, out int quantity)) return;

            if (quantity > 1)
            {
                quantities[item] = quantity - 1;
            }
            else
            {
                quantities.Remove(item);
                items.Remove(item);
            }

            TotalCount--;
            Changed?.Invoke();
        }

        public void Clear()
        {
            items.Clear();
            quantities.Clear();
            TotalCount = 0;
            Changed?.Invoke();
        }
    }
}
