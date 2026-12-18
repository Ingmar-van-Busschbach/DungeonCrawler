using System.Collections.Generic;
using UnityEngine;

public class PendingAttack
{
    public BossAttackTemplate bossAttackTemplate;
    public HashSet<Vector2Int> cells = new();
    public int turnsRemaining;

    public PendingAttack(BossAttackTemplate bossAttackTemplate, Vector3 bossPosition, Vector3 targetPosition)
    {
        this.bossAttackTemplate = bossAttackTemplate;
        bossAttackTemplate.GetCells(bossPosition, targetPosition, cells);
        turnsRemaining = bossAttackTemplate.telegraphTurns;
    }
}
