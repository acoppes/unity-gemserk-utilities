using System.Collections.Generic;

namespace Gemserk.Leopotam.Ecs
{
    public struct EntityDefinitionComponent : IEntityComponent
    {
        public IEntityDefinition definition;
        public IEnumerable<IEntityInstanceParameter> parameters;
    }
}