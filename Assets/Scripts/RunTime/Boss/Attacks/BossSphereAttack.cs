using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BossSphereAttack", menuName = "Scriptable Objects/BossSphereAttack")]
public class BossSphereAttack : BossAttackTemplate
{
    public float range = 3f;

    public override void GetCells(Vector3 bossPos, Vector3 targetPos, HashSet<Vector2Int> cells)
    {
        int r = Mathf.CeilToInt(range);
        for (int x = -r; x <= r; x++)
        {
            for (int z = -r; z <= r; z++)
            {

                Vector3 position = new Vector3(x, 0, z);
                if (position.magnitude > range)
                {
                    continue;
                }
                Vector2Int cellPos = new Vector2Int(Mathf.RoundToInt(targetPos.x) + x, Mathf.RoundToInt(targetPos.z) + z);
                cells.Add(cellPos);
            }
        }
    }
}
