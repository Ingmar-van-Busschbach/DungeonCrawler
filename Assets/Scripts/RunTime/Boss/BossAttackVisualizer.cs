
using JetBrains.Annotations;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BossAttackVisualizer : MonoBehaviour
{
    public Transform parent;

    [SerializeField] private Gradient colorGradient;
    [SerializeField] private Renderer visualizationPrefab;
    [SerializeField] private float yPos = 0.1f;

    private List<Renderer> visualizationTiles = new();

    public void ClearAllVisualizers()
    {
        foreach (Renderer renderer in visualizationTiles)
        {
            renderer.enabled = false;
        }
    }

    public void OnPendingAttacksChanged(List<PendingAttack> pendingAttacks)
    {
        foreach (Renderer renderer in visualizationTiles)
        {
            renderer.enabled = false;
        }
        Dictionary<Vector2Int, float> positionsToDraw = new();
        foreach(PendingAttack pendingAttack in pendingAttacks)
        {
            foreach(Vector2Int position in pendingAttack.cells)
            {
                if (positionsToDraw.ContainsKey(position))
                {
                    float turnRatio = (float)pendingAttack.turnsRemaining / (float)pendingAttack.bossAttackTemplate.telegraphTurns;
                    if (positionsToDraw[position] > turnRatio)
                    {
                        positionsToDraw[position] = turnRatio;
                    }
                }
                else
                {
                    positionsToDraw.TryAdd(position, (float)pendingAttack.turnsRemaining / (float)pendingAttack.bossAttackTemplate.telegraphTurns);
                }
            }
        }
        int missingPieces = positionsToDraw.Count - visualizationTiles.Count;
        if(missingPieces > 0)
        {
            for (int i = 0; i < missingPieces; i++)
            {
                visualizationTiles.Add(Instantiate(visualizationPrefab, parent));
            }
        }
        List<Vector2Int> positionList = positionsToDraw.Keys.ToList();
        for(int i = 0; i < positionList.Count; i++)
        {
            visualizationTiles[i].transform.position = new Vector3(positionList[i].x, yPos, positionList[i].y);
            SetColor(visualizationTiles[i], colorGradient.Evaluate(positionsToDraw[positionList[i]]));
            visualizationTiles[i].enabled = true;
        }
    }
    private void SetColor(Renderer renderer, Color color)
    {
        renderer.material.SetColor("_Color", color);
    }
}
