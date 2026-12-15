using UnityEngine;
using XP;

namespace XP
{
    public class XPGiver : MonoBehaviour
    {
        public void GiveXP(int amount)
        {
            ServiceLocator.GetService<XPContainer>().CurrentXP = ServiceLocator.GetService<XPContainer>().CurrentXP + amount;
        }
    }
}

