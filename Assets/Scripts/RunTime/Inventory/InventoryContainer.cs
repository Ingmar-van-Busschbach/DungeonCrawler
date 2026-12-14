using UnityEngine;
using System.Collections.Generic;
using System;

namespace Inventory
{
    public class InventoryContainer : MonoBehaviour
    {
        [SerializeField] private List<ItemData> startingItems;

        private List<Item> items;

        public ESortType sortType;
        public event Action onItemsChanged;
        public Item[] Items => items.ToArray();

        private void Awake()
        {
            GenerateInventory();
        }

        private void GenerateInventory()
        {
            items = new List<Item>();
            foreach (ItemData itemData in startingItems)
            {
                WeaponItemData weaponItemData = itemData as WeaponItemData;
                if (weaponItemData != null)
                {
                    items.Add(weaponItemData.CreateItem()); // Create an item from its data.
                }
            }
        }

        public void AddItem(Item item)
        {
            items.Add(item);
            onItemsChanged?.Invoke();
        }

        public void RemoveItem(Item item)
        {
            items.Remove(item);
            onItemsChanged?.Invoke();
        }

        public void SetSortType(int index)
        {
            switch (index)
            {
                case 0:
                    sortType = ESortType.None;
                    break;
                case 1:
                    sortType = ESortType.Alphabetical;
                    break;
                case 2:
                    sortType = ESortType.Damage;
                    break;
            }
        }

        public Item[] GetSortedItems()
        {
            return ItemSorter.SortItems(Items, sortType);
        }
    }
}