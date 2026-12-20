using Inventory;
using UnityEngine;

public class HealthItem : Item
{
    public float healthAmount;

    public HealthItem(HealthItemData itemData)
    {
        id = itemData.id;
        itemName = itemData.itemName;
        itemIcon = itemData.itemIcon;
        healthAmount = itemData.healthAmount;
    }
}
