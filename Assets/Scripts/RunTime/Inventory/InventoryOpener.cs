using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryOpener : MonoBehaviour
{
    [SerializeField] private RectTransform inventory;

    public void ChangeInventoryVisibility(bool visible)
    {

        inventory.gameObject.SetActive(visible);
    }
}
