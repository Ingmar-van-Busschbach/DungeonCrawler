using Inventory;
using UnityEngine;

namespace Inventory
{
    [CreateAssetMenu(fileName = "HealthItemData", menuName = "Scriptable Objects/HealthItemData")]
    public class HealthItemData : ItemData
    {
        public float healthAmount;

        public HealthItem CreateItem()
        {
            return new HealthItem(this);
        }
    }
}