using Inventory;
using UnityEditor.PackageManager;
using UnityEngine;

public class SingletonStatusScreenOpener : MonoBehaviour
{
    public InventoryOpener opener;
    public static SingletonStatusScreenOpener Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        if (opener == null)
        {
            if (!TryGetComponent(out opener))
            {
                opener = gameObject.AddComponent<InventoryOpener>();
            }
        }
    }
}
