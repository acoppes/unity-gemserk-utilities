using Game.Components;
using Gemserk.Leopotam.Ecs;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;

namespace Game.Systems
{
    public class PhysicsCleanupCollisionsSystem : BaseSystem, IEcsRunSystem
    {
        readonly EcsFilterInject<Inc<PhysicsComponent>, Exc<DisabledComponent>> physicsFilter = default;
        readonly EcsFilterInject<Inc<Physics2dComponent>, Exc<DisabledComponent>> physics2dFilter = default;
        readonly EcsFilterInject<Inc<Physics2dComponent, Physics2dContactsComponent>, Exc<DisabledComponent>> physics2dContactsFilter = default;
        
        public void Run(EcsSystems systems)
        {
            foreach (var e in physicsFilter.Value)
            {
                ref var physicsComponent = ref physicsFilter.Pools.Inc1.Get(e);
                physicsComponent.collisions.Clear();
                physicsComponent.contactsCount = 0;
            }

            foreach (var e in physics2dContactsFilter.Value)
            {
                ref var physics2dComponent = ref physics2dContactsFilter.Pools.Inc1.Get(e);
                ref var contacts = ref physics2dContactsFilter.Pools.Inc2.Get(e);
                contacts.contacts.Clear();

                if (physics2dComponent.body)
                {
                    Physics2D.GetContacts(physics2dComponent.body, contacts.contacts);
                }
                else if (!physics2dComponent.isTrigger)
                {
                    Physics2D.GetContacts(physics2dComponent.collideWithDynamicCollider, contacts.contacts);
                }
            }
        }
    }
}