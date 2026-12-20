using Buffables;
using UnityEngine;
using System.Collections.Generic;

namespace XP
{
    public class LevelUpGiver : MonoBehaviour
    {
        [SerializeField] private List<LevelUpBonus> levelUpBuffs;
        [SerializeField] private XPContainer xpContainer;

        private void OnEnable()
        {
            xpContainer.onLevelUp += OnLevelUp;
        }

        private void OnDisable()
        {
            xpContainer.onLevelUp -= OnLevelUp;
        }

        public void OnLevelUp(int currentLevel)
        {
            Debug.Log("Level up received! Level " + currentLevel);
            ServiceLocator.GetService<WeaponBuffer>().AddBuff(levelUpBuffs[currentLevel-1].buff, levelUpBuffs[currentLevel-1].buffCategory);
        }
    }
}
