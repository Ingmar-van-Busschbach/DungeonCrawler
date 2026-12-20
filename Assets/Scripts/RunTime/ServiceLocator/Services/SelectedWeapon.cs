using Inventory;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Weapon
{
    public class SelectedWeapon : MonoBehaviour
    {
        [NonSerialized] public WeaponItem selectedWeapon;
        public UnityEvent<WeaponItem> onWeaponSelectionChanged;
        public event Action<WeaponItem> onWeaponSelectionChangedEvent;

        public void SelectWeapon(WeaponItem newWeapon)
        {
            //Debug.Log("New weapon found dealing at least " + newWeapon.damageSettings.elementalDamage[0].damage.Value);
            selectedWeapon = newWeapon;
            onWeaponSelectionChanged?.Invoke(selectedWeapon);
            onWeaponSelectionChangedEvent?.Invoke(selectedWeapon);
        }
    }
}