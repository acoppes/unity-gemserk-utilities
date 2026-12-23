using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Models;
using Gemserk.Leopotam.Ecs;
using Gemserk.Leopotam.Ecs.Events;
using Gemserk.Utilities;
using MyBox;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Components
{
    [Flags]
    public enum DamageType
    {
        None = 0,
        DamageType0 = 1 << 0,
        DamageType1 = 1 << 1,
        DamageType2 = 1 << 2,
        DamageType3 = 1 << 3,
        DamageType4 = 1 << 4,
        DamageType5 = 1 << 5,
        DamageType6 = 1 << 6,
        DamageType7 = 1 << 7,
        Everything = -1
    }
    
    public static class DamageTypeExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasDamageFlag(this DamageType self, DamageType flag)
        {
            return (self & flag) == flag;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasDamageFlag(this DamageType self, int flag)
        {
            return ((int)self & flag) == flag;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasDamageFlag(int self, int flag)
        {
            return (self & flag) == flag;
        }
    }
    
     public struct HealthChangeData
    {
        public float value;
        public Vector3 position;
        public int player;
        public Entity source;
        public object data;

        public DamageType damageType;

        public DamageType GetDamageType() => damageType == 0 ? DamageType.DamageType0 : damageType;
    }

    public struct HealthPlayerTeamDamageMultiplier
    {
        public float alliedDamageMultiplier;
        public float enemyDamageMultiplier;
    }

    public struct HealthDamageNumberComponent : IEntityComponent
    {
        public float minToShow;
        public float current;
    }

    public struct HealthStateChangedEvent : IEventComponent
    {
        public bool wasKilled;
    }

    // public struct HealthAliveStateControllerEvent : IEntityComponent
    // {
    //     
    // }
    
    public interface IHealthStateChanged : IControllerEvent
    {
        void OnHealthStateChanged(World world, Entity entity);
    }

    public struct HealthBarComponent : IEntityComponent
    {
        public HealthBarModel instance;
        public Vector3 offset;
        public int size;
        // public bool disabled;

        public int player;
        public Vector3 position;
        public float factor;
        public bool visible;
        public bool highlighted;
    }
    
    public struct HealthComponent : IEntityComponent
    {
        [Flags]
        public enum AliveType
        {
            None = 0,
            Alive = 1 << 1,
            Death = 1 << 2
        }
        
        public float total;
        public float current;

        public float damageResistance;

        public float timeSinceLastHit;
        public float timeSinceLastChange;
        public float timeInFullHealth;

        public Cooldown temporaryInvulnerability;
        
        public int invulnerableCount;
        public bool invulnerable => invulnerableCount > 0;

        public AliveType previousAliveState;
        
        public AliveType aliveType
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => current > 0 ? AliveType.Alive : AliveType.Death;
        }

        public bool wasKilledLastFrame
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => previousAliveState == AliveType.Alive && aliveType == AliveType.Death;
        }

        public bool autoDestroyOnDeath;
        public bool autoDisableOnDeath;

        public bool triggerForceDeath;
        
        // public bool IsFull() => Mathf.Approximately(current, total);

        private const float MinHealthDiff = 0.01f;

        public bool IsFull() => Mathf.Abs(total - current) < MinHealthDiff;

        public float factor
        {
            get => current / total;
            set => current = total * value;
        }

        // public bool interrumpible;
        
        public List<HealthChangeData> damages;
        public List<HealthChangeData> processedDamages;
        
        public List<HealthChangeData> healEffects;
        public List<HealthChangeData> processedHealEffects;

        public DamageType validDamageTypeMask;
    }
    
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
        
        public DamageType validDamageTypeMask = DamageType.Everything; 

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
                invulnerableCount = startsInvulnerable ? 1 : 0,
                validDamageTypeMask = validDamageTypeMask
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