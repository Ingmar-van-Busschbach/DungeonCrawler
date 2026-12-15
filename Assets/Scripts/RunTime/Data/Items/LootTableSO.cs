using Inventory;
using UnityEngine;

namespace Inventory
{
    [CreateAssetMenu(fileName = "LootTableSO", menuName = "Scriptable Objects/LootTableSO")]
    public class LootTableSO : ScriptableObject
    {
        public LootTableEntry lootTableEntry;
    }
}

