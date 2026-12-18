using Damage;
using Inventory;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using Weapon;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private LayerMask layerMask;
    private bool canAttack = true;
    private void OnEnable()
    {
        SingletonEnemyTurnManager.Instance.enemyTurnManager.onEnemyTurnCompleted += OnEnemyMoveCompleted;
    }
    private void OnDisable()
    {
        SingletonEnemyTurnManager.Instance.enemyTurnManager.onEnemyTurnCompleted -= OnEnemyMoveCompleted;
    }
    private void OnEnemyMoveCompleted()
    {
        canAttack = true;
    }
    public void Attack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!canAttack)
            {
                return;
            }
            WeaponItem weaponItem = ServiceLocator.GetService<SelectedWeapon>().selectedWeapon;
            if (weaponItem != null)
            {
                SingletonEnemyTurnManager.Instance.enemyTurnManager.OnPlayerTurnCompleted();
                Collider[] colliders = Physics.OverlapSphere(transform.position, weaponItem.range, layerMask);
                foreach(Collider collider in colliders)
                {
                    if (collider.gameObject.TryGetComponent(out HealthContainer healthContainer))
                    {
                        if (collider.gameObject.TryGetComponent(out StatusEffectContainer statusEffectContainer))
                        {
                            Debug.Log("Hit!");
                            HitApplicationStrategy.ApplyHit(weaponItem.damageSettings, healthContainer, statusEffectContainer);
                        }
                    }
                }
            }
        }
    }
}
