using System.Collections.Generic;
using Gemserk.Leopotam.Ecs;
using Gemserk.Utilities;
using MyBox;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Components
{
    public class HealthComponentDefinition : ComponentDefinitionBase
    {
        public float health;
        [FormerlySerializedAs("invulnerabilityTime")] 
        public float temporaryInvulnerabilityTimeAfterHit;
        public bool autoDestroyOnDeath;
        public bool autoDisableOnDeath;

        public bool hasHealthBar;
        [ConditionalField(nameof(hasHealthBar))] 
        public Vector3 healthBarOffset;
        [ConditionalField(nameof(hasHealthBar))] 
        public int healthBarSize = 1;

        public bool hasDamageNumber;
        [ConditionalField(nameof(hasDamageNumber))] 
        public float damageNumberAccumulator = 0;

        public bool startsInvulnerable;

        [Separator("Friendly Damage")]
        public bool hasDamagePerTeamMultipliers;
        [ConditionalField(nameof(hasDamagePerTeamMultipliers))] 
        public float alliedDamageMultiplier = 1;
        [ConditionalField(nameof(hasDamagePerTeamMultipliers))] 
        public float enemyDamageMultiplier = 1;

        public override void Apply(World world, Entity entity)
        {
            world.AddComponent(entity, new HealthComponent
            {
                total = health,
                current = health,
                damages = new List<HealthChangeData>(),
                processedDamages = new List<HealthChangeData>(),
                temporaryInvulnerability = new Cooldown(temporaryInvulnerabilityTimeAfterHit),
                autoDestroyOnDeath = autoDestroyOnDeath,
                autoDisableOnDeath = autoDisableOnDeath,
                healEffects = new List<HealthChangeData>(),
                processedHealEffects = new List<HealthChangeData>(),
                timeSinceLastHit = Mathf.Infinity,
                timeSinceLastChange = Mathf.Infinity,
                invulnerableCount = startsInvulnerable ? 1 : 0
            });

            if (hasHealthBar)
            {
                world.AddComponent(entity, new HealthBarComponent()
                {
                    offset = healthBarOffset,
                    size = healthBarSize
                });
            }
            
            if (hasDamageNumber)
            {
                world.AddComponent(entity, new HealthDamageNumberComponent()
                {
                    minToShow = damageNumberAccumulator
                });
            }

            if (hasDamagePerTeamMultipliers)
            {
                world.AddComponent(entity, new HealthPlayerTeamDamageMultiplier()
                {
                    alliedDamageMultiplier = alliedDamageMultiplier,
                    enemyDamageMultiplier = enemyDamageMultiplier
                });
            }
        }
    }
}