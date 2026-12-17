using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Damage
{
    public class StatusEffectContainer : MonoBehaviour
    {
        private List<StatusEntry> statuses = new();
        public event Action<List<StatusEntry>> onStatusUpdated;
        bool onPlayerTurnCompleted;
        public void ApplyStatus(StatusInstance statusInstance)
        {
            foreach(EDamageType statusType in statusInstance.statuses)
            {
                statuses.Add(new StatusEntry(statusType, statusInstance.statusDuration, statusInstance.statusDamage));
                onStatusUpdated?.Invoke(statuses);
            }
        }

        private void OnEnable()
        {
            SingletonEnemyTurnManager.Instance.enemyTurnManager.onEnemyTurnCompleted += OnEnemyMoveCompleted;
            SingletonEnemyTurnManager.Instance.enemyTurnManager.onPlayerTurnCompleted += OnPlayerMoveCompleted;
        }

        private void OnDisable()
        {
            SingletonEnemyTurnManager.Instance.enemyTurnManager.onEnemyTurnCompleted -= OnEnemyMoveCompleted;
            SingletonEnemyTurnManager.Instance.enemyTurnManager.onPlayerTurnCompleted -= OnPlayerMoveCompleted;
        }

        private void OnPlayerMoveCompleted()
        {
            onPlayerTurnCompleted = true;
        }

        private void OnEnemyMoveCompleted()
        {
            if (!onPlayerTurnCompleted)
            {
                return;
            }
            onPlayerTurnCompleted = false;
            List<StatusEntry> pendingDeletion = new();
            for(int i = 0; i < statuses.Count; i++)
            {
                statuses[i].remainingDuration -= 1;
                if (statuses[i].remainingDuration <= 0)
                {
                    pendingDeletion.Add(statuses[i]);
                }
            }
            foreach(StatusEntry deletedStatusEntry in pendingDeletion)
            {
                statuses.Remove(deletedStatusEntry);
            }
            onStatusUpdated?.Invoke(statuses);
        }
    }
}

