using Game.Utilities;
using Gemserk.BitmaskTypes;
using Gemserk.Leopotam.Ecs;
using MyBox;
using UnityEngine;

namespace Game.Components
{
    public struct TargetComponent : IEntityComponent
    {
        public Target target;
    }

    public class TargetComponentDefinition : ComponentDefinitionBase
    {
        [ConditionalField(nameof(targetTypeAsset), true)]  
        public TargetType targetType = TargetType.TargetType0;

        public IntTypeAsset targetTypeAsset;

        public float size;

        public override void Apply(World world, Entity entity)
        {
            var targetTypeFlag = targetTypeAsset ? targetTypeAsset.value : (int)targetType;
            
            world.AddComponent(entity, new TargetComponent()
            {
                target = new Target
                {
                    entity = entity,
                    targetType = targetTypeFlag,
                    targetTypeIndex = TargetExtensions.GetTargetTypeIndex(targetTypeFlag),
                    size = size
                }
            });
        }

        private void OnDrawGizmosSelected()
        {
            if (size > 0)
            {
                Gizmos.color = Color.burlywood;
                Gizmos.DrawWireSphere(transform.position, size);
            }
        }
    }
}