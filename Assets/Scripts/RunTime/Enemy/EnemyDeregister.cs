using UnityEngine;

public class EnemyDeregister : MonoBehaviour
{
    public void Deregister()
    {
        SingletonEnemyTurnManager.Instance.enemyTurnManager.enemies.Remove(gameObject.GetComponent<EnemyGridMovement>());
    }
}
