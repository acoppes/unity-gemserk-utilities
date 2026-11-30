using System.Collections.Generic;
using Game.Components;
using Game.Components.Abilities;
using Game.Utilities;
using Gemserk.Leopotam.Ecs;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace Game.Systems
{
    public class AbilitiesSystem : BaseSystem, IEcsRunSystem
    {
        readonly EcsFilterInject<Inc<AbilitiesComponent>, Exc<DisabledComponent>> abilitiesFilter = default;
        readonly EcsFilterInject<Inc<AbilitiesComponent, PositionComponent>, Exc<DisabledComponent>> positionFilter = default;
        readonly EcsFilterInject<Inc<AbilitiesComponent, LookingDirection>, Exc<DisabledComponent>> directionFilter = default;
        readonly EcsFilterInject<Inc<AbilitiesComponent, PlayerComponent>, Exc<DisabledComponent>> playerFilter = default;
        
        // readonly EcsFilterInject<Inc<TargetComponent>, Exc<DisabledComponent>> targetsFilter = default;
        
        // var ecsFilter = world.GetFilter<TargetComponent>().Exc<DisabledComponent>().End();
        
        private readonly List<Target> temporaryTargets = new List<Target>();
        
        public void Run(EcsSystems systems)
        {
            // use object and component enabled to pause update
            if (!isActiveAndEnabled)
            {
                return;
            }
            
            foreach (var entity in positionFilter.Value)
            {
                ref var abilities = ref positionFilter.Pools.Inc1.Get(entity);
                var position = positionFilter.Pools.Inc2.Get(entity);

                foreach (var ability in abilities.abilities)
                {
                    ability.center = position.value;
                }
            }
            
            foreach (var entity in directionFilter.Value)
            {
                ref var abilities = ref directionFilter.Pools.Inc1.Get(entity);
                var lookingDirection = directionFilter.Pools.Inc2.Get(entity);

                foreach (var ability in abilities.abilities)
                {
                    ability.direction = lookingDirection.value;
                }
            }
            
            foreach (var entity in playerFilter.Value)
            {
                ref var abilities = ref playerFilter.Pools.Inc1.Get(entity);
                var player = playerFilter.Pools.Inc2.Get(entity);

                foreach (var ability in abilities.abilities)
                {
                    ability.player = player.player;
                }
            }

            foreach (var entity in abilitiesFilter.Value)
            {
                ref var abilitiesComponent = ref abilitiesFilter.Pools.Inc1.Get(entity);
                abilitiesComponent.hasExecutingAbility = false;
                
                foreach (var ability in abilitiesComponent.abilities)
                {
                    if (ability.isExecuting)
                    {
                        abilitiesComponent.hasExecutingAbility = true;
                        break;
                    }
                }

                foreach (var ability in abilitiesComponent.abilities)
                {
                    var reloadCooldown = false;

                    if (ability.isExecuting)
                    {
                        ability.executionTime += dt;
                        ability.totalExecutionTime += dt;
                        ability.duration.Increase(dt);
                    }
                    
                    if (ability.resetCooldownType == Ability.ResetCooldownType.ResetsIfAnyActionExecuting && abilitiesComponent.hasExecutingAbility)
                    {
                        ability.cooldown.Reset();
                    }
                    
                    if (ability.cooldownType == Ability.ReloadCooldownType.IfNoExecuting && !ability.isExecuting)
                    {
                        reloadCooldown = true;
                    } 
                    
                    if (!abilitiesComponent.hasExecutingAbility &&
                               ability.cooldownType == Ability.ReloadCooldownType.IfNoActionsExecuting)
                    {
                        reloadCooldown = true;
                    }

                    if (ability.cooldownType == Ability.ReloadCooldownType.Disabled)
                    {
                        reloadCooldown = false;
                    }
                    
                    if (reloadCooldown)
                    {
                        ability.cooldown.Increase(dt);
                    }

                    if (!ability.targetsLocked)
                    {
                        var recalculateTargets = false;

                        if (ability.autoTargetType == Ability.AutoTargetType.OnCooldownReady)
                        {
                            recalculateTargets = ability.cooldown.IsReady;
                        } else if (ability.autoTargetType == Ability.AutoTargetType.Always)
                        {
                            recalculateTargets = true;
                        } else if (ability.autoTargetType == Ability.AutoTargetType.OnCooldownReadyNoActionsExecuting)
                        {
                            recalculateTargets = ability.cooldown.IsReady && !abilitiesComponent.hasExecutingAbility;
                        }
                        
                        if (recalculateTargets)
                        {
                            temporaryTargets.Clear();
                            var runtimeTargetingParameters = ability.GetRuntimeTargetingParameters();

                            // stop target search if no sorter
                            if (ability.maxTargets > 0 && runtimeTargetingParameters.filter.sorter == null)
                            {
                                // foreach (var targetEntity in targetsFilter.Value)
                                // {
                                //     var targetComponent = targetsFilter.Pools.Inc1.Get(targetEntity);
                                //     if (TargetingUtils.ValidateTarget(targetComponent.target, runtimeTargetingParameters))
                                //     {
                                //         temporaryTargets.Add(targetComponent.target);
                                //         if (temporaryTargets.Count >= ability.maxTargets)
                                //         {
                                //             break;
                                //         }
                                //     }
                                // }
                                
                                for (var targetTypeIndex = 0; targetTypeIndex < TargetingUtilsTargets.Instance.targetsPerType.Length; targetTypeIndex++)
                                {
                                    if (temporaryTargets.Count >= ability.maxTargets)
                                        break;
                                    
                                    var targetType = 1 << targetTypeIndex;
                                    
                                    if (!runtimeTargetingParameters.filter.targetTypes.HasTargetFlag(targetType))
                                    {
                                        continue;
                                    }

                                    var targets = TargetingUtilsTargets.Instance.targetsPerType[targetTypeIndex];
                                    foreach (var target in targets)
                                    {
                                        if (TargetingUtils.ValidateTarget(target, runtimeTargetingParameters))
                                        {
                                            temporaryTargets.Add(target);
                                            if (temporaryTargets.Count >= ability.maxTargets)
                                                break;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // foreach (var targetEntity in targetsFilter.Value)
                                // {
                                //     var targetComponent = targetsFilter.Pools.Inc1.Get(targetEntity);
                                //     if (TargetingUtils.ValidateTarget(targetComponent.target, runtimeTargetingParameters))
                                //     {
                                //         temporaryTargets.Add(targetComponent.target);
                                //     }
                                // }
                                
                                for (var targetTypeIndex = 0; targetTypeIndex < TargetingUtilsTargets.Instance.targetsPerType.Length; targetTypeIndex++)
                                {
                                    var targetType = 1 << targetTypeIndex;
                                    
                                    if (!runtimeTargetingParameters.filter.targetTypes.HasTargetFlag(targetType))
                                    {
                                        continue;
                                    }

                                    var targets = TargetingUtilsTargets.Instance.targetsPerType[targetTypeIndex];
                                    foreach (var target in targets)
                                    {
                                        if (TargetingUtils.ValidateTarget(target, runtimeTargetingParameters))
                                        {
                                            temporaryTargets.Add(target);
                                        }
                                    }
                                }
                            }

                            runtimeTargetingParameters.filter.sorter?.Sort(temporaryTargets, runtimeTargetingParameters);

                            ability.CopyTargets(temporaryTargets);
                        }
                    }
                    
                    if (ability.targetsLocked)
                    {
                        for (var i = 0; i < ability.abilityTargets.Count; i++)
                        {
                            var abilityTarget = ability.abilityTargets[i];
                                
                            if (abilityTarget.target == null)
                            {
                                abilityTarget.valid = false;
                                continue;
                            }

                            abilityTarget.valid = abilityTarget.target.entity && ability.IsValidTarget(abilityTarget.target);
                            // while target is valid, update position of ability target.
                            if (abilityTarget.valid)
                            {
                                abilityTarget.position = abilityTarget.target.position;
                            }
                            
                            ability.abilityTargets[i] = abilityTarget;
                        }
                    }
                }
            }
        }
    }
}