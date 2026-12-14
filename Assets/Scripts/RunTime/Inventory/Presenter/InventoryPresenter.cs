using UnityEngine;

namespace Inventory
{
    public abstract class InventoryPresenter : MonoBehaviour
    {
        [SerializeField] protected InventoryContainer inventory;

        private void OnEnable()
        {
            inventory.onItemsChanged += PresentInventory;
        }
        private void OnDisable()
        {
            inventory.onItemsChanged -= PresentInventory;
        }
        public abstract void PresentInventory();
        public void ChangeInventorySorting(ESortType sortType)
        {
            inventory.sortType = sortType;
            PresentInventory();
        }
    }
}