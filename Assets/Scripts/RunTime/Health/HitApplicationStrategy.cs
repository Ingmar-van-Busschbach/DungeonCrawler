using UnityEngine;

namespace Damage
{
    public class HitApplicationStrategy
    {
        public static void ApplyHit(DamageStruct damageStruct, HealthContainer health, StatusEffectContainer statusEffectContainer)
        {
            
            DamageInstance damageInstance = damageStruct.CriticalDamage();
            Debug.Log(damageInstance.damageEntries);
            health.ApplyDamage(damageInstance);

            StatusInstance statusInstance = damageStruct.StatusEffects();
            statusEffectContainer.ApplyStatus(statusInstance);
        }
    }
}

