using UnityEngine.UI;

namespace Inventory
{
    public class ItemButtonPresenter : ItemPresenter
    {
        private Button button;
        public void Awake()
        {
            button = GetComponent<Button>();
        }
        public override void PresentItem(Item item)
        {
            button.image.sprite = item.itemIcon;
        }
    }
}

