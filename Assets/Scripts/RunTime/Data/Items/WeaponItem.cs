using Damage;
using UnityEngine;

namespace Inventory
{
    public class WeaponItem : Item
    {
        public DamageStruct damageSettings;
        public float range;
        public WeaponItem(WeaponItemData itemData)
        {
            id = itemData.id;
            itemName = itemData.itemName;
            itemIcon = itemData.itemIcon;
            damageSettings = itemData.damageSettings;
            range = itemData.range;
        }
    }
}