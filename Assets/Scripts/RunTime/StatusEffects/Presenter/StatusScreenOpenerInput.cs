using Inventory;
using UnityEngine;
using UnityEngine.InputSystem;

public class StatusScreenOpenerInput : MonoBehaviour
{
    bool visible = true;
    public void ChangeInventoryVisibility(InputAction.CallbackContext context)
    {
        SingletonStatusScreenOpener.Instance.opener.ChangeInventoryVisibility(visible);
        visible = !visible;
    }
}
