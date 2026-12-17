using Damage;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatusEntryPresenter : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    public void Present(StatusEntry statusEntry)
    {
        text.text = statusEntry.statusType.ToString() + " x" + statusEntry.stacks.ToString() + ": " + statusEntry.remainingDuration.ToString();
    }
}
