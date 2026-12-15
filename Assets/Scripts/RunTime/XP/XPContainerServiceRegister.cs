using UnityEngine;

namespace XP
{
    public class XPContainerServiceRegister : MonoBehaviour
    {
        [SerializeField] private XPContainer xpContainer;

        private void Start()
        {
            ServiceLocator.RegisterService<XPContainer>(xpContainer);
        }

        private void OnDisable()
        {
            ServiceLocator.UnregisterService<XPContainer>(xpContainer);
        }
    }
}

