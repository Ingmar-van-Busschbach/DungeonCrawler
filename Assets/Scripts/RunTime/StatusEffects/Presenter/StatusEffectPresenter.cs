using Damage;
using Inventory;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
    public class StatusEffectPresenter : MonoBehaviour
    {
        [SerializeField] private StatusEffectContainer container;
        [SerializeField] private PlayerSpawner playerSpawner;
        [SerializeField] private StatusEntryPresenter entryPresenter;
        [SerializeField] private Transform listParent;
        private Dictionary<EDamageType, StatusEntry> toPresent = new();
        private void OnEnable()
        {
            if (playerSpawner != null)
            {
                playerSpawner.onPlayerSpawned += OnPlayerSpawned;
            }
        }

        private void OnDisable()
        {
            if (playerSpawner != null)
            {
                playerSpawner.onPlayerSpawned -= OnPlayerSpawned;
            }
            if(container != null)
            {
                container.onStatusUpdated -= OnStatusListUpdated;
            }
        }

        private void OnPlayerSpawned(PlayerGridMovement gridMovement)
        {
            container = gridMovement.gameObject.GetComponent<StatusEffectContainer>();
            container.onStatusUpdated += OnStatusListUpdated;
        }

        private void OnStatusListUpdated(List<StatusEntry> list)
        {
            for (int i = 0; i < listParent.childCount; i++)
            {
                if (listParent.GetChild(i).TryGetComponent<StatusEntryPresenter>(out StatusEntryPresenter statusEntryPresenter))
                {
                    Destroy(statusEntryPresenter.gameObject);
                }
            }
            toPresent.Clear();
            for (int i = 0; i < list.Count; i++)
            {
                if (!toPresent.ContainsKey(list[i].statusType))
                {
                    toPresent.Add(list[i].statusType, new StatusEntry(list[i].statusType, list[i].remainingDuration, 0));
                    toPresent[list[i].statusType].stacks = 1;
                }
                else
                {
                    toPresent[list[i].statusType].stacks++;
                    if (toPresent[list[i].statusType].remainingDuration < list[i].remainingDuration)
                    {
                        toPresent[list[i].statusType].remainingDuration = list[i].remainingDuration;
                    }
                }
            }
            foreach(StatusEntry statusEntry in toPresent.Values)
            {
                StatusEntryPresenter entryPresenter = Instantiate(this.entryPresenter, listParent);
                entryPresenter.Present(statusEntry);
            }
            
        }
    }
}

