using System.Collections.Generic;
using Game.Components;
using Game.Utilities;
using Gemserk.Leopotam.Ecs;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace Game.Systems
{
    public class TargetingUtilsTargets
    {
        public static TargetingUtilsTargets Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new TargetingUtilsTargets();
                }
                return instance;
            }
        }

        private static TargetingUtilsTargets instance;
        
        public readonly List<Target>[] targetsPerType = new List<Target>[Target.TotalTargetTypes];

        public static void RegisterTarget(Target target)
        {
            Instance.targetsPerType[target.targetTypeIndex].Add(target);
        }
        
        public static void UnregisterTarget(Target target)
        {
            Instance.targetsPerType[target.targetTypeIndex].Remove(target);
        }
        
        private TargetingUtilsTargets()
        {
            for (var i = 0; i < targetsPerType.Length; i++)
            { 
                targetsPerType[i] = new List<Target>();
            }
        }

        public static void Reset()
        {
            for (var index = 0; index < Instance.targetsPerType.Length; index++)
            {
                Instance.targetsPerType[index].Clear();
            }
        }
    }
    
    public class TargetSystem : BaseSystem, IEcsRunSystem, IEntityCreatedHandler, IEntityDestroyedHandler, IEcsInitSystem, IEcsDestroySystem
    {
        readonly EcsFilterInject<Inc<TargetComponent>, Exc<DisabledComponent>> filter = default;
        readonly EcsFilterInject<Inc<TargetComponent, PositionComponent>, Exc<DisabledComponent>> positionFilter = default;
        readonly EcsFilterInject<Inc<TargetComponent, PlayerComponent>, Exc<DisabledComponent>> playerFilter = default;
        readonly EcsFilterInject<Inc<TargetComponent, HealthComponent>, Exc<DisabledComponent>> healthFilter = default;
        readonly EcsFilterInject<Inc<TargetComponent, MovementComponent>, Exc<DisabledComponent>> movementFilter = default;
        
        readonly EcsFilterInject<Inc<TargetComponent, DisabledComponent>> disabledEntities = default;
        
        public void Init(EcsSystems systems)
        {
            TargetingUtilsTargets.Reset();
        }
        
        public void Destroy(EcsSystems systems)
        {
            TargetingUtilsTargets.Reset();
        }
        
        public void OnEntityCreated(World world, Entity entity)
        {
            if (entity.Has<TargetComponent>())
            {
                var target = entity.Get<TargetComponent>().target;
                TargetingUtilsTargets.RegisterTarget(target);
            }
        }

        public void OnEntityDestroyed(World world, Entity entity)
        {
            if (entity.Has<TargetComponent>())
            {
                var target = entity.Get<TargetComponent>().target;
                TargetingUtilsTargets.UnregisterTarget(target);
            }
        }
        
        public void Run(EcsSystems systems)
        {
            foreach (var entity in disabledEntities.Value)
            {
                ref var target = ref disabledEntities.Pools.Inc1.Get(entity);
                target.target.disabled = true;
            }
            
            foreach (var entity in filter.Value)
            {
                ref var target = ref filter.Pools.Inc1.Get(entity);
                target.target.disabled = false;
                target.target.targeted = false;
                target.target.entity = world.GetEntity(entity);
            }

            foreach (var entity in positionFilter.Value)
            {
                ref var target = ref positionFilter.Pools.Inc1.Get(entity);
                var position = positionFilter.Pools.Inc2.Get(entity);
                target.target.position = position.value;
            }
            
            foreach (var entity in playerFilter.Value)
            {
                ref var targetComponent = ref playerFilter.Pools.Inc1.Get(entity);
                var playerComponent = playerFilter.Pools.Inc2.Get(entity);

                targetComponent.target.player = playerComponent.player;
            }

            // var nameComponents = world.GetComponents<NameComponent>();
            // foreach (var entity in world.GetFilter<TargetComponent>().Inc<NameComponent>().End())
            // {
            //     ref var targetComponent = ref targetComponents.Get(entity);
            //     var nameComponent = nameComponents.Get(entity);
            //     targetComponent.target.name = nameComponent.name;
            // }
            
            foreach (var entity in healthFilter.Value)
            {
                ref var targetComponent = ref healthFilter.Pools.Inc1.Get(entity);
                var healthComponent = healthFilter.Pools.Inc2.Get(entity);

                targetComponent.target.aliveType = healthComponent.aliveType;
                targetComponent.target.healthFactor = healthComponent.factor;
            }

            foreach (var entity in movementFilter.Value)
            {
                ref var targetComponent = ref movementFilter.Pools.Inc1.Get(entity);
                var movementComponent = movementFilter.Pools.Inc2.Get(entity);
                targetComponent.target.velocity = movementComponent.currentVelocity;
            }
        }
        
    }
}