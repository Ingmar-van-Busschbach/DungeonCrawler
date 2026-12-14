using UnityEngine;
/// <summary>
/// Manager services for the service locator
/// </summary>
public class ServiceManager : MonoBehaviour
{
    void Awake()
    {
        InitServices();
    }
    public void InitServices()
    {
        ServiceLocator.RegisterService<NavMeshLocationService>(GetComponent<NavMeshLocationService>());
    }

    public void UnregisterServices()
    {
        ServiceLocator.UnregisterService<NavMeshLocationService>(GetComponent<NavMeshLocationService>());
    }

    void OnDestroy()
    {
        UnregisterServices();
    }
}
