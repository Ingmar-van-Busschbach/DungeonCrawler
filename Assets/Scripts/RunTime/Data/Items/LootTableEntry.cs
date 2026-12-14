using Inventory;
using UnityEngine;

namespace Inventory
{
    [System.Serializable]
    public struct LootTableEntry
    {
        public LootTableEntry[] subTable;
        public ItemData item;
        public int weight;

        readonly public ItemData GetItem(System.Random random)
        {
            if (subTable == null)
            {
                return item;
            }
            else
            {
                int totalWeight = 0;
                foreach (LootTableEntry subTableEntry in subTable)
                {
                    totalWeight += subTableEntry.weight;
                }
                int randomValue = random.Next(0, totalWeight);
                totalWeight = 0;
                foreach (LootTableEntry subTableEntry in subTable)
                {
                    totalWeight += subTableEntry.weight;
                    if (randomValue <= totalWeight)
                    {
                        return subTableEntry.GetItem(random);
                    }
                }
                return item;
            }
        }
    }
}


