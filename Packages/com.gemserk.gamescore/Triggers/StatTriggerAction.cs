using Game.Components;
using Game.Utilities;
using Gemserk.Leopotam.Ecs;
using Gemserk.Triggers;
using Gemserk.Triggers.Queries;

namespace Game.Triggers
{
    public class StatTriggerAction : WorldTriggerAction
    {
        [StatValueProperty]
        public int statType;

        public float baseValue;
        
        public TriggerTarget triggerTarget;
        
        public override string GetObjectName()
        {
            return $"SetStatBaseValue({RegisteredStats.StatToName(statType)},{triggerTarget}, {baseValue})";
        }
        
        public override ITrigger.ExecutionResult Execute(object activator = null)
        {
            var targets = world.GetEntities(triggerTarget, activator);

            foreach (var targetEntity in targets)
            {
                var stats = targetEntity.Get<StatsComponent>();
                var stat = stats.GetStat(statType);
                stat.baseValue = baseValue;
                stats.SetStat(stat);
            }

            return ITrigger.ExecutionResult.Completed;
        }

    }
}