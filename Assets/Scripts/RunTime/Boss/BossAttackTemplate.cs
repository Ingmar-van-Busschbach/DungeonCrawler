using Damage;
using System.Collections.Generic;
using UnityEngine;

public abstract class BossAttackTemplate : ScriptableObject
{
    public string displayName;
    [Min(0)] public int telegraphTurns = 2;
    [Min(0)] public int cooldownTurns = 3;
    public DamageStruct damage;

    public abstract void GetCells(Vector3 bossPos, Vector3 targetPos, HashSet<Vector2Int> cells);
}
