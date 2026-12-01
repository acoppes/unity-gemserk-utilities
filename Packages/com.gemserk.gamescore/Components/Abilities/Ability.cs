using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Utilities;
using Gemserk.Utilities;
using UnityEngine;

namespace Game.Components.Abilities
{
    public struct AbilityTarget
    {
        public Vector3 position;
        public Target target;
        public bool valid;

        public Vector3 targetPosition => (target != null && valid) ? target.position : position;
        
        public override string ToString()
        {
            return $"[{target},{position},{valid}]";
        }
    }
    
    public class Ability
    {
        public enum ReloadCooldownType
        {
            IfNoExecuting = 0, // reloads when no executing
            IfNoActionsExecuting = 1, // reloads when no action executing
            None = 2, // doesn't automatically reload
        }

        public enum ResetCooldownType
        {
            None = 0,
            ResetsIfAnyActionExecuting = 1
        }

        public enum StopType
        {
            Completed,
            Interrupted,
            Cancelled
        }

        public enum AutoTargetType
        {
            None = 0, 
            Always = 1,
            OnCooldownReady = 2,
            OnCooldownReadyNoActionsExecuting = 3
        }
        
        public string name;
        
        public ReloadCooldownType cooldownType = ReloadCooldownType.IfNoExecuting;
        public ResetCooldownType resetCooldownType = ResetCooldownType.None;

        public bool cooldownReloadDisabled;
        
        public bool isReady => cooldown.IsReady && isLoaded;
        public bool hasTargets => abilityTargets.Count > 0;

        public bool isExecuting;
        public bool isLoaded => (totalCharges == 0 || currentCharges > 0);
        public bool isFullyLoaded => totalCharges == 0 || currentCharges == totalCharges;

        public AutoTargetType autoTargetType;
        // public ITargeting targeting;

        public TargetingFilter targeting;
        
        public bool pendingExecution;
        // public int completedTimes;

        public Cooldown cooldown;
        
        // optional, to be used as charge attack or similar, like ability is running but doing something before real 
        // execution.
        public Cooldown startTime;

        public Cooldown duration;

        public bool hasDuration => duration.Total > 0f;

        // we could also have a duration or something like that, to be able to check for autostop, useful for some
        // abilities that execute for some time.
        
        public Vector3 center;
        public Vector3 direction;
        
        public int player;
        public int playerBitmask => 1 << player;
        public int alliedPlayersBitmask => PlayerAllianceExtensions.GetAlliedPlayers(player);

        public List<AbilityTarget> abilityTargets = new List<AbilityTarget>();
        public bool targetsLocked;

        public int currentCharges;
        public int totalCharges;

        public int currentCharge => totalCharges - currentCharges;

        public int executedTimes;

        public float executionTime;
        public float totalExecutionTime;

        public int maxTargets;

        public void Start()
        {
            isExecuting = true;
            pendingExecution = false;
            
            if (totalCharges > 0)
            {
                currentCharges--;
            }

            executedTimes++;
            executionTime = 0;
            
            duration.Reset();
        }

        public void Stop(StopType stopType)
        {
            // if (stopType == StopType.Completed)
            // {
            //     completedTimes++;
            // }
            
            cooldown.Reset();
            isExecuting = false;
            
            // abilityTargets.Clear();
            // targetsLocked = false;
        }

        public void LoseTargets()
        {
            abilityTargets.Clear();
        }
        
        public void CopyTarget(Target target, bool clear = true)
        {
            if (clear)
            {
                abilityTargets.Clear();
            }
            
            abilityTargets.Add(new AbilityTarget
            {
                position = target.position,
                target = target,
                valid = true
            });
        }
        
        public void CopyTarget(AbilityTarget abilityTarget, bool clear = true)
        {
            if (clear)
            {
                abilityTargets.Clear();
            }
            
            abilityTargets.Add(abilityTarget);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void CopyTargets(List<Target> targets)
        {
            abilityTargets.Clear();

            var copyCount = targets.Count;
            
            if (maxTargets > 0)
            {
                copyCount = Mathf.Min(targets.Count, maxTargets);
            }
            
            for (var i = 0; i < copyCount; i++)
            {
                var target = targets[i];
                abilityTargets.Add(new AbilityTarget
                {
                    position = target.position,
                    target = target,
                    valid = true
                });
            }
        }

        public void ConsumeCharge(int charges = 1)
        {
            this.currentCharges -= charges;
        }
        
        public void Reload()
        {
            Reload(totalCharges);
        }

        public void Reload(int charges)
        {
            currentCharges += charges;
            if (currentCharges > totalCharges)
            {
                currentCharges = totalCharges;
            }
        }
        
        public void Fill()
        {
            cooldown.Fill();
            currentCharges = totalCharges;
        }
        
        public void Reset(bool resetCharges = true)
        {
            cooldown.Reset();
            
            if (resetCharges && totalCharges > 0)
            {
                currentCharges = 0;
            }
        }

        public void Delay(float time)
        {
            cooldown.Decrease(time);
        }

        public void QueueExecution()
        {
            pendingExecution = true;
        }
    }
}