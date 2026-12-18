using Damage;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using XP;

public class BossController : MonoBehaviour, ITurnActor
{
    [HideInInspector] public PlayerSpawner playerSpawner;

    [SerializeField] private List<BossAttackTemplate> possibleAttacks;
    [SerializeField] private int maxConcurrentAttacks;

    private List<PendingAttack> pendingAttacks = new();
    private Dictionary<BossAttackTemplate, int> cooldowns = new();
    private Transform player;
    private PlayerCameraSwitcher playerCameraSwitcher;
    private EnemyRoomIdentifier enemyRoomIdentifier;

    public UnityEvent<List<PendingAttack>> onPendingAttacksChanged;

    System.Random random;
    private void Start()
    {
        random = new System.Random();
        enemyRoomIdentifier = GetComponent<EnemyRoomIdentifier>();
    }

    public void OnPlayerSpawned(PlayerGridMovement player)
    {
        this.player = player.transform;
        playerCameraSwitcher = player.gameObject.GetComponent<PlayerCameraSwitcher>();
    }

    private void OnDisable()
    {
        if(playerSpawner != null)
        {
            playerSpawner.onPlayerSpawned -= OnPlayerSpawned;
        } 
    }

    public bool TakeTurn()
    {
        if (playerCameraSwitcher == null)
        {
            onPendingAttacksChanged?.Invoke(pendingAttacks);
            return false;
        }
        if (playerCameraSwitcher.currentCameraIndex != enemyRoomIdentifier.roomIndex)
        {
            onPendingAttacksChanged?.Invoke(pendingAttacks);
            return false;
        }
        Debug.Log("Taking turn");
        for(int i = pendingAttacks.Count - 1; i >= 0; i--)
        {
            pendingAttacks[i].turnsRemaining--;
            if (pendingAttacks[i].turnsRemaining <= 0)
            {
                ExecuteAttack(pendingAttacks[i]);
                pendingAttacks.RemoveAt(i);
            }
        }
        List<BossAttackTemplate> pendingDeletionCooldowns = new();
        foreach(BossAttackTemplate bossAttackTemplate in cooldowns.Keys.ToList<BossAttackTemplate>())
        {
            cooldowns[bossAttackTemplate]--;
            if(cooldowns[bossAttackTemplate] <= 0)
            {
                pendingDeletionCooldowns.Add(bossAttackTemplate);
            }
        }
        foreach(BossAttackTemplate bossAttackTemplate in pendingDeletionCooldowns)
        {
            cooldowns.Remove(bossAttackTemplate);
        }
        if(pendingAttacks.Count < maxConcurrentAttacks)
        {
            TryNewTelegraph();
        }
        onPendingAttacksChanged?.Invoke(pendingAttacks);
        return false;
    }

    private void TryNewTelegraph()
    {
        List<BossAttackTemplate> possibleAttacks = new();
        foreach(BossAttackTemplate bossAttackTemplate in this.possibleAttacks)
        {
            if (!cooldowns.ContainsKey(bossAttackTemplate))
            {
                possibleAttacks.Add(bossAttackTemplate);
            }
        }
        if(possibleAttacks.Count > 0)
        {
            int randomAttackNumber = random.Next(possibleAttacks.Count);
            PendingAttack pendingAttack = new PendingAttack(possibleAttacks[randomAttackNumber], transform.position, player.position);
            pendingAttacks.Add(pendingAttack);
            cooldowns.TryAdd(pendingAttack.bossAttackTemplate, pendingAttack.bossAttackTemplate.cooldownTurns + pendingAttack.bossAttackTemplate.telegraphTurns);
            Debug.Log(pendingAttack.bossAttackTemplate.displayName);
        }
    }

    private void ExecuteAttack(PendingAttack pendingAttack)
    {
        Vector2Int playerPosition = new Vector2Int(Mathf.RoundToInt(player.position.x), Mathf.RoundToInt(player.position.z));
        if (pendingAttack.cells.Contains(playerPosition))
        {
            if(player.gameObject.TryGetComponent(out HealthContainer healthContainer))
            {
                if(player.gameObject.TryGetComponent(out StatusEffectContainer statusEffectContainer))
                {
                    HitApplicationStrategy.ApplyHit(pendingAttack.bossAttackTemplate.damage, healthContainer, statusEffectContainer);
                }
            }
        }
    }
}
