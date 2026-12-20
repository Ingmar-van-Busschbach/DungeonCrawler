using EventBus;
using System;
using UnityEngine;

namespace Inventory
{
    public class ItemGiver : MonoBehaviour
    {
        [SerializeField] private LootTableSO table;
        [NonSerialized] public System.Random random;

        public void GiveItem()
        {
            ItemData itemData = table.lootTableEntry.GetItem(random);
            WeaponItemData weaponItem = itemData as WeaponItemData;
            if (weaponItem != null)
            {
                Debug.Log("Giving item: " + weaponItem.itemName);
                EventBus<QuestEvent>.Publish(new QuestEvent("PickupWeapon", 1));
                SingletonPlayerInventory.Instance.inventory.AddItem(weaponItem.CreateItem());
            }
            HealthItemData healthItem = itemData as HealthItemData;
            if (healthItem != null)
            {
                Debug.Log("Giving item: " + healthItem.itemName);
                SingletonPlayerInventory.Instance.inventory.AddItem(healthItem.CreateItem());
            }
        }
    }
}