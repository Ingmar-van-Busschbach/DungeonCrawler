using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BossConeAttack", menuName = "Scriptable Objects/BossConeAttack")]
public class BossConeAttack : BossAttackTemplate
{
    public float range = 3f;
    public float angle = 45f;

    public override void GetCells(Vector3 bossPos, Vector3 targetPos, HashSet<Vector2Int> cells)
    {
        Vector3 forward = targetPos - bossPos;
        forward.y = 0;
        forward.Normalize();
        int r = Mathf.CeilToInt(range);
        for (int x = -r; x <= r; x++)
        {
            for (int z = -r; z <= r; z++)
            {
                
                Vector3 position = new Vector3(x, 0, z);
                if (position.magnitude > range || position.sqrMagnitude < 0.01f)
                {
                    continue;
                }
                if(Vector3.Angle(forward, position.normalized) <= angle * 0.5f)
                {
                    Vector2Int cellPos = new Vector2Int(Mathf.RoundToInt(bossPos.x) + x, Mathf.RoundToInt(bossPos.z) + z);
                    cells.Add(cellPos);
                }
            }
        }
    }
}
