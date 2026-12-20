using Damage;
using Inventory;
using System;
using System.Collections.Generic;
using UnityEngine;
using Weapon;

namespace Buffables
{
    public class WeaponBuffer : MonoBehaviour
    {
        public DamageStruct buffComposit;
        private SelectedWeapon selectedWeapon;
        private List<FloatBuff> buffs = new();

        public event Action<List<FloatBuff>> onBuffsChanged;

        private void OnEnable()
        {
            ServiceLocator.RegisterService<WeaponBuffer>(this);
        }

        private void Start()
        {
            selectedWeapon = ServiceLocator.GetService<SelectedWeapon>();
            selectedWeapon.onWeaponSelectionChangedEvent += OnWeaponChanged;
        }

        private void OnDisable()
        {
            ServiceLocator.UnregisterService<WeaponBuffer>(this);
            if(selectedWeapon != null )
            {
                selectedWeapon.onWeaponSelectionChangedEvent -= OnWeaponChanged;
            }
        }

        public void AddBuff(FloatBuff buff, BuffCategory buffCategory)
        {
            Debug.Log(buffCategory.ToString() + buff.value.ToString() + buff.buffType.ToString());
            buffs.Add(buff);
            switch (buffCategory)
            {
                case BuffCategory.Damage:
                    buffComposit.baseDamageMultiplier.AddBuff(buff);
                    break;
                case BuffCategory.CriticalChance:
                    buffComposit.criticalChance.AddBuff(buff);
                    break;
                case BuffCategory.CriticalDamage:
                    buffComposit.criticalDamage.AddBuff(buff);
                    break;
                case BuffCategory.StatusChance:
                    buffComposit.statusChance.AddBuff(buff);
                    break;
                case BuffCategory.SatusDuration:
                    buffComposit.statusDuration.AddBuff(buff);
                    break;
            }
            if(selectedWeapon.selectedWeapon != null)
            {
                selectedWeapon.selectedWeapon.damageSettings = ApplyBuffs(selectedWeapon.selectedWeapon.damageSettings);
            }
            onBuffsChanged?.Invoke(buffs);
        }

        public DamageStruct ApplyBuffs(DamageStruct baseDamageStruct)
        {
            Debug.Log("Applying buffs to current weapon!");
            baseDamageStruct.baseDamageMultiplier.buffs = buffComposit.baseDamageMultiplier.buffs;
            baseDamageStruct.criticalChance.buffs = buffComposit.criticalChance.buffs;
            baseDamageStruct.criticalDamage.buffs = buffComposit.criticalDamage.buffs;
            baseDamageStruct.statusChance.buffs = buffComposit.statusChance.buffs;
            baseDamageStruct.statusDuration.buffs = buffComposit.statusDuration.buffs;
            return baseDamageStruct;
        }

        public void OnWeaponChanged(WeaponItem weapon)
        {
            weapon.damageSettings = ApplyBuffs(weapon.damageSettings);
        }
    }

    public enum BuffCategory { Damage, CriticalChance, CriticalDamage, StatusChance, SatusDuration };
}