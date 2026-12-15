using UnityEngine;
using Weapon;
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
        ServiceLocator.RegisterService<SelectedWeapon>(GetComponent<SelectedWeapon>());
    }

    public void UnregisterServices()
    {
        ServiceLocator.UnregisterService<NavMeshLocationService>(GetComponent<NavMeshLocationService>());
        ServiceLocator.UnregisterService<SelectedWeapon>(GetComponent<SelectedWeapon>());
    }

    void OnDestroy()
    {
        UnregisterServices();
    }
}
