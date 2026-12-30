using System;
using System.Collections.Generic;
using Game.Utilities;
using Gemserk.Leopotam.Ecs;
using Gemserk.Utilities;
using MyBox;
using UnityEngine;

namespace Game.Components
{
    public interface ICustomEffect
    {
        void ApplyEffect(float calculatedValue, EffectsComponent effects, Target target, Entity source, Effect effect);
    }
    
    [Serializable]
    public struct Effect
    {
        public enum EffectType
        {
            Damage = 0,
            Custom = 1
        }

        public enum ValueCalculationType
        {
            Random = 0,
            BasedOnFactor = 1,
            Max = 2
        }
        
        public enum TargetType
        {
            Target = 0, 
            Source = 1
        }
        
        public EffectType type;

        public float minValue;
        public float maxValue;

        public ValueCalculationType valueCalculationType;
        
        public TargetType targetType;
        
        [ObjectType(typeof(ICustomEffect), assetReferencesOnWhenStart = false, disableAssetReferences = false, 
            disablePrefabReferences = false, prefabReferencesOnWhenStart = true, 
            disableSceneReferences = true, filterString = "Effect")]
        public UnityEngine.Object customEffect;
    }
    
    public struct EffectsComponent : IEntityComponent
    {
        public enum DelayType
        {
            Random = 0,
            UseFactor = 1,
            None = 2,
            Max = 3
        }
        
        public Target target;
        public Entity source;
        public List<Effect> effects;
        // public float factor;

        public float factor;
        public float valueMultiplier;

        public DelayType delayType;
        public int minDelay;
        public int maxDelay;

        public int delayFramesToApply;
        public bool hasDelaySet;

        public int currentFrame;

        public Vector3 position;
        public Vector3 direction;
        public int player;
        
        private static ulong _lastId;
        
        public static ulong GetId() => _lastId++;
    }

    public struct EffectIdentifierComponent : IEntityComponent
    {
        public ulong id;
    }
    
    public class EffectsComponentDefinition : ComponentDefinitionBase
    {
        public List<Effect> effects;

        public EffectsComponent.DelayType delayType = EffectsComponent.DelayType.Random;
        
        [ConditionalField(nameof(delayType), true, EffectsComponent.DelayType.None)]
        public int minDelay;
        
        [ConditionalField(nameof(delayType), true, EffectsComponent.DelayType.None)]
        public int maxDelay;

        public override void Apply(World world, Entity entity)
        {
            world.AddComponent(entity, new EffectsComponent()
            {
                effects = new List<Effect>(effects),
                factor = 1f,
                valueMultiplier = 1f,
                minDelay = minDelay,
                maxDelay = maxDelay,
                delayType = delayType
            });
        }
    }
}