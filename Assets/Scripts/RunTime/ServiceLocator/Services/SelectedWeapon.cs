using Inventory;
using System;
using UnityEngine;

namespace Weapon
{
    public class SelectedWeapon : MonoBehaviour
    {
        [NonSerialized] public WeaponItem selectedWeapon;

        public void SelectWeapon(WeaponItem newWeapon)
        {
            //Debug.Log("New weapon found dealing at least " + newWeapon.damageSettings.elementalDamage[0].damage.Value);
            selectedWeapon = newWeapon;
        }
    }
}