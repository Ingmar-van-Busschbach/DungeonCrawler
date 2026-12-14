using UnityEngine;
using UnityEngine.Events;

namespace Triggers
{
    [RequireComponent(typeof(Collider))]
    public class ColliderTrigger : MonoBehaviour
    {
        [SerializeField] private UnityEvent triggerEvent;
        private void OnTriggerEnter(Collider other)
        {
            triggerEvent?.Invoke();
        }
    }
}

