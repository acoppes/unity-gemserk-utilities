using Gemserk.Leopotam.Ecs;

namespace ShipMiner.Components
{
    public struct CheckInsideCameraComponent : ITagComponent
    {
        
    }
    
    public struct InsideCameraComponent : ITagComponent
    {
        
    }

    public struct OutsideCameraComponent : ITagComponent
    {
        
    }
    
    public class InsideCameraComponentDefinition : ComponentDefinitionBase
    {
        public override void Apply(World world, Entity entity)
        {
            entity.Add(new CheckInsideCameraComponent());
        }
    }
}