using Damage;
using UnityEngine.UI;
using Weapon;

namespace Inventory
{
    public class ItemButtonPresenter : ItemPresenter
    {
        private Button button;
        private Item item;
        public void Awake()
        {
            button = GetComponent<Button>();
        }
        public override void PresentItem(Item item)
        {
            this.item = item;
            button.image.sprite = item.itemIcon;
        }

        public void SelectWeapon()
        {
            WeaponItem weaponItem = item as WeaponItem;
            if(weaponItem != null )
            {
                ServiceLocator.GetService<SelectedWeapon>().SelectWeapon(weaponItem);
            }
            HealthItem healthItem = item as HealthItem;
            if(healthItem != null )
            {
                ServiceLocator.GetService<HealthContainer>().CurrentHealth += healthItem.healthAmount;
                SingletonPlayerInventory.Instance.inventory.RemoveItem(healthItem);
            }
        }
    }
}

