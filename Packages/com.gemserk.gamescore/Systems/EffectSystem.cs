using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Components;
using Game.Utilities;
using Gemserk.Leopotam.Ecs;
using Gemserk.Leopotam.Ecs.Components;
using Gemserk.Utilities;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Game.Systems
{
    public class EffectSystem : BaseSystem, IEcsRunSystem, IEcsInitSystem
    {
        readonly EcsFilterInject<Inc<EffectsComponent, PositionComponent>, Exc<DisabledComponent>> effectsPositionFilter = default;
        readonly EcsFilterInject<Inc<EffectsComponent, LookingDirection>, Exc<DisabledComponent>> effectsDirectionFilter = default;
        readonly EcsFilterInject<Inc<EffectsComponent, PlayerComponent>, Exc<DisabledComponent>> effectsPlayerFilter = default;
        
        readonly EcsFilterInject<Inc<EffectsComponent>, Exc<DisabledComponent>> effectsFilter = default;
        readonly EcsFilterInject<Inc<EffectsComponent, EffectIdentifierComponent>, Exc<DisabledComponent>> effectsIdentifiersFilter = default;
        
        readonly EcsFilterInject<Inc<EffectsComponent, DestroyableComponent>, Exc<DisabledComponent>> destroyableEffectsFilter = default;
        
        readonly EcsFilterInject<Inc<AreaEffectComponent, LookingDirection>, Exc<DisabledComponent>> areaEffectDirectionFilter = default;
        readonly EcsFilterInject<Inc<AreaEffectComponent, PositionComponent, PlayerComponent>, Exc<DisabledComponent>> areaEffects = default;
        readonly EcsFilterInject<Inc<AreaEffectComponent, DestroyableComponent>, Exc<DisabledComponent>> destroyableAreaEffects = default;
        
        private static readonly List<Target> Targets = new List<Target>();
        private static readonly HashSet<int> EntitiesToDestroy = new HashSet<int>();

        public static readonly float[] DamagePerTeam = new float[PlayerComponent.MaxPlayers];
        
        public void Init(EcsSystems systems)
        {
            for (var i = 0; i < DamagePerTeam.Length; i++)
            {
                DamagePerTeam[i] = 1f;
            }
        }
        
        public void Run(EcsSystems systems)
        {
            foreach (var e in effectsPositionFilter.Value)
            {
                ref var effects = ref effectsPositionFilter.Pools.Inc1.Get(e);
                var position = effectsPositionFilter.Pools.Inc2.Get(e);
                effects.position = position.value;
            }
            
            foreach (var e in effectsDirectionFilter.Value)
            {
                ref var effects = ref effectsDirectionFilter.Pools.Inc1.Get(e);
                var direction = effectsDirectionFilter.Pools.Inc2.Get(e);
                effects.direction = direction.value;
            }
            
            // TODO: maybe for effects without direction autocalculate it based on direction from source to target.
            
            foreach (var e in effectsPlayerFilter.Value)
            {
                ref var effects = ref effectsPlayerFilter.Pools.Inc1.Get(e);
                var player = effectsPlayerFilter.Pools.Inc2.Get(e);
                effects.player = player.player;
            }

            EntitiesToDestroy.Clear();
            
            foreach (var e1 in effectsIdentifiersFilter.Value)
            {
                if (!EntitiesToDestroy.Contains(e1))
                {
                    ref var effect1 = ref effectsIdentifiersFilter.Pools.Inc1.Get(e1);
                    ref var id1 = ref effectsIdentifiersFilter.Pools.Inc2.Get(e1);
                    
                    foreach (var e2 in effectsIdentifiersFilter.Value)
                    {
                        ref var effect2 = ref effectsIdentifiersFilter.Pools.Inc1.Get(e2);
                        ref var id2 = ref effectsIdentifiersFilter.Pools.Inc2.Get(e2);
                        
                        if (id1.id == id2.id && e1 != e2 && effect1.target == effect2.target)
                        {
                            EntitiesToDestroy.Add(e2);
                        }
                    }
                }
            }

            foreach (var e in EntitiesToDestroy)
            {
                world.DestroyEntity(world.GetEntity(e));
            }

            foreach (var e in effectsFilter.Value)
            {
                // var cursor = ref cursorInputFilter.Pools.Inc1.Get(e);
                ref var effects = ref effectsFilter.Pools.Inc1.Get(e);
                effects.delayFramesToApply = 0;

                if (effects.delayType != EffectsComponent.DelayType.None)
                {
                    if (!effects.hasDelaySet && effects.maxDelay > 0 && effects.minDelay >= 0)
                    {
                        if (effects.delayType == EffectsComponent.DelayType.Random)
                        {
                            effects.delayFramesToApply = UnityEngine.Random.Range(effects.minDelay, effects.maxDelay);
                        } else if (effects.delayType == EffectsComponent.DelayType.UseFactor)
                        {
                            var delay = effects.factor * effects.maxDelay + effects.minDelay;
                            effects.delayFramesToApply = Mathf.RoundToInt(delay);
                            // maybe would be better to have an expansion speed or something like that
                        } else if (effects.delayType == EffectsComponent.DelayType.Max)
                        {
                            effects.delayFramesToApply = effects.maxDelay;
                        }

                        effects.hasDelaySet = true;
                    }
                }

                effects.currentFrame++;

                if (effects.currentFrame < effects.delayFramesToApply)
                {
                    continue;
                }
                
                foreach (var effect in effects.effects)
                {
                    if (effect.targetType == Effect.TargetType.Target)
                    {
                        if (effects.target != null && effects.target.entity.Exists())
                        {
                            ApplyEffect(effects, effects.target, effects.source, effect);
                        }
                    }

                    if (effect.targetType == Effect.TargetType.Source)
                    {
                        if (effects.source.Exists())
                        {
                            ApplyEffect(effects, effects.source.Get<TargetComponent>().target, effects.source, effect);
                        }
                    }
                }
            }
            
            foreach (var e in destroyableEffectsFilter.Value)
            {
                var effects = effectsFilter.Pools.Inc1.Get(e);
                ref var destroyable = ref destroyableEffectsFilter.Pools.Inc2.Get(e);
                
                if (effects.currentFrame >= effects.delayFramesToApply)
                {
                    destroyable.destroy = true;
                }
            }
            
            // COPY DIRECTION FROM LOOKING DIRECTION?

            foreach (var e in areaEffectDirectionFilter.Value)
            {
                // var cursor = ref cursorInputFilter.Pools.Inc1.Get(e);
                ref var areaEffect = ref areaEffectDirectionFilter.Pools.Inc1.Get(e);
                var lookingDirection = areaEffectDirectionFilter.Pools.Inc2.Get(e);
                areaEffect.direction = lookingDirection.value;
            }

            foreach (var e in areaEffects.Value)
            {
                // var cursor = ref cursorInputFilter.Pools.Inc1.Get(e);
                ref var areaEffect = ref areaEffects.Pools.Inc1.Get(e);
                var position = areaEffects.Pools.Inc2.Get(e);
                var player = areaEffects.Pools.Inc3.Get(e);
                
                world.GetTargets(new RuntimeTargetingParameters()
                {
                    alliedPlayersBitmask = player.GetAlliedPlayers(),
                    position = position.value,
                    direction = areaEffect.direction,
                    filter = areaEffect.targeting,
                    rangeMultiplier = areaEffect.rangeMultiplier
                }, Targets);

                var rangeSqr = areaEffect.targeting.maxRangeSqr * (areaEffect.rangeMultiplier * areaEffect.rangeMultiplier);

                foreach (var target in Targets)
                {
                    var direction = target.position - position.value;
                    var distSqr = (target.position - position.value).sqrMagnitude;
                    
                    foreach (var effectDefinition in areaEffect.effectDefinitions)
                    {
                        var effectEntity = world.CreateEntity(effectDefinition);
                        // create effects
                        ref var effects = ref effectEntity.Get<EffectsComponent>();
                        effects.target = target;
                        effects.source = areaEffect.source;
                        effects.factor = 1f - Mathf.Clamp01(distSqr / rangeSqr);
                        effects.valueMultiplier = areaEffect.effectValueMultiplier;
                        effects.direction = direction.normalized;
                        
                        // damage = Mathf.Lerp(effect.maxValue, effect.minValue, factor);

                        // Changed to spawn effect over the target instead of using the area effect position.
                        effectEntity.Get<PositionComponent>().value = target.position;
                        // effectEntity.Get<PositionComponent>().value = position.value;
                        effectEntity.Get<PlayerComponent>().player = player.player;
                    }
                }
                        
                Targets.Clear();
            }
            
            // TODO: AREA EFFECTS CAN DO EFFECTS OVER TIME, ONCE PER TARGET OR MULTIPLE TIMES, ETC (AND/OR RETARGET)
            foreach (var e in destroyableAreaEffects.Value)
            {
                ref var destroyable = ref destroyableAreaEffects.Pools.Inc2.Get(e);
                destroyable.destroy = true;
            }
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        // public static void ApplyEffect(float factor, float valueMultiplier, Target target, Entity source, Effect effect, Vector3 position, int player)
        public static void ApplyEffect(EffectsComponent effects, Target target, Entity source, Effect effect)
        {
            var factor = effects.factor;
            var valueMultiplier = effects.valueMultiplier;
            var position = effects.position;
            var player = effects.player;

            var value = effect.valueCalculationType switch
            {
                Effect.ValueCalculationType.BasedOnFactor => Mathf.Lerp(effect.minValue, effect.maxValue, factor),
                Effect.ValueCalculationType.Random => Random.Range(effect.minValue, effect.maxValue),
                Effect.ValueCalculationType.Max => effect.maxValue,
                _ => effect.minValue
            };

            if (effect.type == Effect.EffectType.Damage && target.entity.Has<HealthComponent>())
            {
                var playerDamageMult = DamagePerTeam[player];
                
                ref var health = ref target.entity.Get<HealthComponent>();
                health.damages.Add(new HealthChangeData
                {
                    value = value * valueMultiplier * playerDamageMult,
                    position = position,
                    source = source,
                    player = player
                });
            } else  if (effect.type == Effect.EffectType.Custom && effect.customEffect != null)
            {
                var customEffect = effect.customEffect.GetInterface<ICustomEffect>();
                customEffect.ApplyEffect(value, effects, target, source, effect);
            }
        }

    }
}