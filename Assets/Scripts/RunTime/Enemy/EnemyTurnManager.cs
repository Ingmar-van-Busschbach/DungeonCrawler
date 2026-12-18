using System.Collections.Generic;
using System;
using UnityEngine;

public class EnemyTurnManager : MonoBehaviour
{
    public event Action onEnemyTurnCompleted;
    public event Action onPlayerTurnCompleted;
    public List<ITurnActor> enemies = new();

    public void OnEnemyTurnCompleted()
    {
        onEnemyTurnCompleted?.Invoke();
    }

    public void OnPlayerTurnCompleted()
    {
        bool enemyCanMove = false;
        foreach(ITurnActor enemy in enemies)
        {
            if (enemy.TakeTurn())
            {
                enemyCanMove = true;
            }
        }
        if (!enemyCanMove)
        {
            OnEnemyTurnCompleted();
        }
        onPlayerTurnCompleted?.Invoke();
    }
}
