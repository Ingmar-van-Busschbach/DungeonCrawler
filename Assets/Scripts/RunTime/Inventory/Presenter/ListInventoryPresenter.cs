using UnityEngine;

namespace Inventory
{
    public class ListInventoryPresenter : InventoryPresenter
    {
        [SerializeField] private ItemPresenter itemPresenterPrefab;
        [SerializeField] private Transform listParent;

        private void Start()
        {
            PresentInventory();
        }
        public override void PresentInventory()
        {
            for(int i = 0; i < listParent.childCount; i++)
            {
                Destroy(listParent.GetChild(i).gameObject);
            }
            Item[] items = inventory.GetSortedItems();
            for (int i = 0; i < items.Length; i++)
            {
                ItemPresenter itemPresenter = Instantiate(itemPresenterPrefab, listParent);
                itemPresenter.PresentItem(items[i]);
            }
        }
    }
}