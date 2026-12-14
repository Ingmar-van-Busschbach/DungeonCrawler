using Inventory;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryOpenerInput : MonoBehaviour
{
    bool visible = true;
    public void ChangeInventoryVisibility(InputAction.CallbackContext context)
    {
        SingletonPlayerInventory.Instance.opener.ChangeInventoryVisibility(visible);
        visible = !visible;
    }
}
