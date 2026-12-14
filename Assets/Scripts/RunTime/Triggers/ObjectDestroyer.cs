using UnityEngine;

namespace Triggers
{
    public class ObjectDestroyer : MonoBehaviour
    {
        public void DestroyObject()
        {
            Destroy(gameObject);
        }
    }

}
