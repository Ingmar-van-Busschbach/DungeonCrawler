using EventBus;
using UnityEngine;

namespace Inventory
{
    public class ItemGiver : MonoBehaviour
    {
        [SerializeField] LootTableSO table;
        System.Random random;
        private void Start()
        {
            random = new System.Random(0);
        }

        public void GiveItem()
        {
            ItemData itemData = table.lootTableEntry.GetItem(random);
            WeaponItemData weaponItem = itemData as WeaponItemData;
            if (weaponItem != null)
            {
                Debug.Log("Giving item: " + itemData.itemName);
                EventBus<QuestEvent>.Publish(new QuestEvent("PickupWeapon", 1));
                SingletonPlayerInventory.Instance.inventory.AddItem(weaponItem.CreateItem());
            }
        }
    }
}