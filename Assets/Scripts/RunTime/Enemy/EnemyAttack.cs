using Damage;
using UnityEngine;

[RequireComponent(typeof(EnemyGridMovement))]
public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private DamageStruct weaponSettings;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private float attackRange = 2.0f;

    private EnemyGridMovement enemyGridMovement;
    private void OnEnable()
    {
        enemyGridMovement = GetComponent<EnemyGridMovement>();
        enemyGridMovement.onNearPlayer.AddListener(Attack);
    }

    private void OnDisable()
    {
        enemyGridMovement.onNearPlayer.RemoveListener(Attack);
    }

    private void Attack(PlayerGridMovement player)
    {
        if (player.gameObject.TryGetComponent(out HealthContainer healthContainer))
        {
            if (player.gameObject.TryGetComponent(out StatusEffectContainer statusEffectContainer))
            {
                HitApplicationStrategy.ApplyHit(weaponSettings, healthContainer, statusEffectContainer);
            }
        }
    }
}
