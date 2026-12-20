using Damage;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace Buffables
{
    public class BuffPresenter : MonoBehaviour
    {
        [SerializeField] private Transform listParent;
        [SerializeField] private BuffEntryPresenter prefab;

        private WeaponBuffer weaponBuffer;

        private Dictionary<string, FloatBuff> toPresent = new();

        private void Start()
        {
            weaponBuffer = ServiceLocator.GetService<WeaponBuffer>();
            weaponBuffer.onBuffsChanged += OnBuffsChanged;
        }

        private void OnDisable()
        {
            if (weaponBuffer != null)
            {
                weaponBuffer.onBuffsChanged -= OnBuffsChanged;
            }
        }

        private void OnBuffsChanged(List<FloatBuff> buffs)
        {
            for (int i = 0; i < listParent.childCount; i++)
            {
                if (listParent.GetChild(i).TryGetComponent<BuffEntryPresenter>(out BuffEntryPresenter buffEntryPresenter))
                {
                    Destroy(buffEntryPresenter.gameObject);
                }
            }
            toPresent.Clear();
            for (int i = 0; i < buffs.Count; i++)
            {
                if (!toPresent.ContainsKey(buffs[i].name))
                {
                    toPresent.Add(buffs[i].name, buffs[i]);
                }
                else
                {
                    if (toPresent[buffs[i].name].value > buffs[i].value)
                    {
                        FloatBuff floatBuff = toPresent[buffs[i].name];
                        floatBuff.value = buffs[i].value;
                        toPresent[buffs[i].name] = floatBuff;
                    }
                }
            }
            foreach (FloatBuff buffEntry in toPresent.Values)
            {
                BuffEntryPresenter buffEntryPresenter = Instantiate(prefab, listParent);
                buffEntryPresenter.Present(buffEntry);
            }
        }
    }
}

