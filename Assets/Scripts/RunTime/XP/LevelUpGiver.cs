using Buffables;
using UnityEngine;

namespace XP
{
    public class LevelUpGiver : MonoBehaviour
    {
        [SerializeField] private LevelUpBonus level2;
        [SerializeField] private LevelUpBonus level3;
        [SerializeField] private LevelUpBonus level4;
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
            switch (currentLevel)
            {
                case 0:
                    break;
                case 1:
                    ServiceLocator.GetService<WeaponBuffer>().AddBuff(level2.buff, level2.buffCategory);
                    break;
                case 2:
                    ServiceLocator.GetService<WeaponBuffer>().AddBuff(level3.buff, level3.buffCategory);
                    break;
                case 3:
                    ServiceLocator.GetService<WeaponBuffer>().AddBuff(level4.buff, level4.buffCategory);
                    break;
            }
        }
    }
}
