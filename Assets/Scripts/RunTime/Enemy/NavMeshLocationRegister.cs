using UnityEngine;

public class NavMeshLocationRegister : MonoBehaviour
{
    void Start()
    {
        Vector3 location = transform.position;
        location = new Vector3(Mathf.Round(location.x), Mathf.Round(location.y), Mathf.Round(location.z));
        ServiceLocator.GetService<NavMeshLocationService>().UpdateLocation(gameObject, new Vector2(location.x, location.z));
    }
}
