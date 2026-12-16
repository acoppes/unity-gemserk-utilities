using Game.Components;
using Game.Components.Abilities;
using Leopotam.EcsLite.UnityEditor;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Editor
{
    public static class DebugForComponents
    {
        sealed class AbilitiesComponentInspector : EcsComponentInspectorTyped<AbilitiesComponent>
        {
            private bool foldout;
            
            public override bool OnGuiTyped (string label, ref AbilitiesComponent abilities, EcsEntityDebugView entityView) {
                
                if (entityView != null)
                {
                    EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
                }
                
                EditorGUI.indentLevel++;
                foreach (var ability in abilities.abilities)
                {
                    EditorGUILayout.LabelField(ability.name);
                    EditorGUI.indentLevel++;
                    
                    EditorGUILayout.Toggle("Is Ready", ability.isReady);
                    // EditorGUILayout.Toggle("Has Targets", ability.hasTargets);

                    EditorGUILayout.Toggle("Running", ability.isExecuting);
                    
                    ability.pendingExecution = EditorGUILayout.Toggle("Pending", ability.pendingExecution);
                    
                    EditorGUILayout.LabelField("Charges", $"{ability.currentCharges} / {ability.totalCharges}");

                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField("Cooldown",$"{ability.cooldown.current:0.0}/{ability.cooldown.Total:0.0}");
                    if (GUILayout.Button("Fill"))
                    {
                        ability.cooldown.Fill();
                    }
                    EditorGUILayout.EndHorizontal();
                    
                    EditorGUILayout.LabelField("ExecutedTimes", $"{ability.executedTimes}");
                    
                    ability.maxTargets = EditorGUILayout.IntField("Max Targets", ability.maxTargets);
                    
                    EditorGUILayout.Toggle("Targets Locked", ability.targetsLocked);

                    if (ability.hasDuration)
                    {
                        EditorGUILayout.LabelField("Duration",$"{ability.duration.current:0.0}/{ability.duration.Total:0.0}");
                    }

                    if (ability.autoTargetType != Ability.AutoTargetType.None)
                    {
                        foldout = EditorGUILayout.Foldout(foldout, "Targeting");
                        if (foldout)
                        {
                            EditorGUILayout.EnumFlagsField("Filter", ability.targeting.targetTypes);
                            EditorGUILayout.Vector2Field("Range", new Vector2(ability.targeting.range.Min, ability.targeting.range.Max));
                        }
                    }

                    if (ability.hasTargets)
                    {
                        EditorGUILayout.LabelField("-- Targets --");
                        EditorGUI.indentLevel++;
                        foreach (var abilityTarget in ability.abilityTargets)
                        {
                            EditorGUILayout.LabelField(abilityTarget.ToString());
                        }
                        EditorGUI.indentLevel--;
                    }
                    
                    EditorGUI.indentLevel--;
                }
                EditorGUI.indentLevel--;
                
                return true;
            }
        }
        
        sealed class ControlComponentInspector : EcsComponentInspectorTyped<InputComponent> {
            public override bool OnGuiTyped (string label, ref InputComponent inputComponent, EcsEntityDebugView entityView)
            {
                if (entityView != null)
                {
                    EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
                }
                
                EditorGUI.indentLevel++;

                // Vector2 val = EditorGUILayout.Vector2Field("direction", 
                //     inputComponent.direction().vector2);
                // inputComponent.direction().vector2 = val;

                var buttons = inputComponent.actions;
                foreach (var buttonName in buttons.Keys)
                {
                    var button = buttons[buttonName];
                    EditorGUILayout.BeginHorizontal();

                    if (button.type == InputActionType.Button)
                    {
                        button.isPressed = EditorGUILayout.Toggle(buttonName, button.isPressed);
                    } else if (button.type == 0)
                    {
                        button.vector2 = EditorGUILayout.Vector2Field(buttonName, button.vector2);
                    }
                    
                    // EditorGUILayout.Toggle("wasPressed", button.wasPressed);
                    EditorGUILayout.EndHorizontal();
                }

                // EditorGUI.BeginDisabledGroup(true);
                // EditorGUILayout.Toggle(nameof(ControlComponent.forward), controlComponent.forward.isPressed);
                // EditorGUILayout.Toggle(nameof(ControlComponent.backward), controlComponent.backward.isPressed);
                // EditorGUI.EndDisabledGroup();

                EditorGUI.indentLevel--;
                
                return true;
            }
        }
        
        sealed class BufferedInputComponentInspector : EcsComponentInspectorTyped<BufferedInputComponent> {
            public override bool OnGuiTyped (string label, ref BufferedInputComponent bufferedInput, EcsEntityDebugView entityView)
            {
                if (entityView != null)
                {
                    EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
                }
                
                EditorGUI.indentLevel++;
                foreach (var action in bufferedInput.buffer)
                {
                    EditorGUILayout.LabelField(action);
                }
                EditorGUI.indentLevel--;
                return true;
            }
        }
        
        sealed class AttachPointsComponentInspector : EcsComponentInspectorTyped<AttachPointsComponent> {
            public override bool OnGuiTyped (string label, ref AttachPointsComponent attachPoints, EcsEntityDebugView entityView)
            {
                if (entityView != null)
                {
                    EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
                }
                
                EditorGUI.indentLevel++;

                foreach (var key in attachPoints.attachPoints.Keys)
                {
                    var attachPoint = attachPoints.attachPoints[key];
                    
                    EditorGUILayout.LabelField(key);
                    EditorGUI.indentLevel++;
                    
                    // EditorGUILayout.BeginHorizontal();
                    attachPoint.localPosition = EditorGUILayout.Vector3Field("offset", attachPoint.localPosition);
                    EditorGUI.BeginDisabledGroup(true);
                    EditorGUILayout.Vector3Field("position", attachPoint.position);
                    EditorGUI.EndDisabledGroup();
                    // EditorGUILayout.Toggle("wasPressed", button.wasPressed);
                    // EditorGUILayout.EndHorizontal();
                    
                    EditorGUI.indentLevel--;
                }

                EditorGUI.indentLevel--;
                
                return true;
            }
        }
        
        sealed class TypesComponentInspector : EcsComponentInspectorTyped<TypesComponent> {
            public override bool OnGuiTyped (string label, ref TypesComponent types, EcsEntityDebugView entityView)
            {
                if (entityView != null)
                {
                    EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
                }
                
                EditorGUI.indentLevel++;

                foreach (var type in types.types)
                {
                    EditorGUILayout.LabelField(type);
                }

                EditorGUI.indentLevel--;
                
                return true;
            }
        }
    }
    
    sealed class DirectionalAnimationDataInspector : EcsComponentInspectorTyped<DirectionalAnimationData> {
        public override bool OnGuiTyped (string label, ref DirectionalAnimationData value, EcsEntityDebugView entityView) {
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.LabelField("AnimationName", value.animationName);
            EditorGUILayout.IntField("Index", value.animationIndex);
            EditorGUILayout.IntField("Direction", value.direction);
            EditorGUI.EndDisabledGroup();
            return false;
        }
    }
    
    sealed class AnimationDefinitionInspector : EcsComponentInspectorTyped<AnimationDefinition> {
        public override bool OnGuiTyped (string label, ref AnimationDefinition value, EcsEntityDebugView entityView) {
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.LabelField("Name", value.name);
            EditorGUILayout.IntField("Frames", value.TotalFrames);
            EditorGUILayout.FloatField("Duration", value.duration);
            EditorGUI.EndDisabledGroup();
            return false;
        }
    }
    
    sealed class TargetComponentInspector : EcsComponentInspectorTyped<TargetComponent> {
        public override bool OnGuiTyped (string label, ref TargetComponent targetComponent, EcsEntityDebugView entityView) {
            
            if (entityView)
            {
                EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
            }
            
            EditorGUI.indentLevel++;

            var target = targetComponent.target;
            
            EditorGUILayout.IntField("Player", target.player);
            EditorGUILayout.IntField("TargetType", target.targetType);
            EditorGUILayout.EnumPopup("AliveType", target.aliveType);
            EditorGUILayout.Toggle("Targeted", target.targeted);
            
            EditorGUI.indentLevel--;
            
            return true;
        }
        
         sealed class StatsComponentInspector : EcsComponentInspectorTyped<StatsComponent>
        {
            public override bool OnGuiTyped(string label, ref StatsComponent stats,
                EcsEntityDebugView entityView)
            {
                if (entityView)
                {
                    EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
                }

                var total = 0;
                
                for (var i = 0; i < stats.stats.Length; i++)
                {
                    var stat = stats.stats[i];
                    
                    if (!stat.hasStat)
                        continue;

                    total++;
                }
                
                EditorGUILayout.IntField("Total", total);
                
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("", GUILayout.MaxWidth(250));
                EditorGUILayout.LabelField("B", GUILayout.MaxWidth(50));
                EditorGUILayout.LabelField("A", GUILayout.MaxWidth(50));
                EditorGUILayout.LabelField("M", GUILayout.MaxWidth(50));
                EditorGUILayout.LabelField("V", GUILayout.MaxWidth(50));
                EditorGUILayout.EndHorizontal();
                
                for (var i = 0; i < stats.stats.Length; i++)
                {
                    var stat = stats.stats[i];
                    
                    if (!stat.hasStat)
                        continue;

                    EditorGUILayout.BeginHorizontal();
                    EditorGUILayout.LabelField(RegisteredStats.StatToName(i), GUILayout.MaxWidth(250));
                    // EditorGUI.indentLevel++
                    // EditorGUILayout.BeginHorizontal();
                    
                    EditorGUI.BeginChangeCheck();
                    stat.baseValue = EditorGUILayout.FloatField(stat.baseValue, GUILayout.MaxWidth(50));
                    if (EditorGUI.EndChangeCheck())
                    {
                        stats.stats[i] = stat;
                    }
                    
                    EditorGUI.BeginDisabledGroup(true);

                    EditorGUILayout.FloatField(stat.add, GUILayout.MaxWidth(50));
                    EditorGUILayout.FloatField(stat.mult, GUILayout.MaxWidth(50));
                    EditorGUILayout.FloatField(stat.value, GUILayout.MaxWidth(50));
                    EditorGUI.EndDisabledGroup();
                    
                    EditorGUILayout.EndHorizontal();
                    
                    // EditorGUILayout.EndHorizontal();
                    // EditorGUI.indentLevel--;
                }

                return true;
            }
        }
        
        sealed class StatsModifiersComponentInspector : EcsComponentInspectorTyped<StatsModifiersComponent>
        {
            public override bool OnGuiTyped(string label, ref StatsModifiersComponent statsModifiers,
                EcsEntityDebugView entityView)
            {
                if (entityView)
                {
                    EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
                }

                var total = 0;

                for (var i = 0; i < statsModifiers.statsModifiers.Length; i++)
                {
                    var statsModifier = statsModifiers.statsModifiers[i];

                    if (statsModifier.type == StatsModifier.Undefined)
                    {
                        continue;
                    } 

                    total++;
                }
                
                EditorGUILayout.IntField("Total", total);

                for (var i = 0; i < statsModifiers.statsModifiers.Length; i++)
                {
                    var statsModifier = statsModifiers.statsModifiers[i];

                    if (statsModifier.type == StatsModifier.Undefined)
                    {
                        continue;
                    }

                    EditorGUILayout.LabelField(statsModifier.name);
                    EditorGUI.indentLevel++;
                    // EditorGUILayout.BeginHorizontal();
                    EditorGUI.BeginDisabledGroup(true);
                    EditorGUILayout.EnumPopup("STATE", statsModifier.state);
                    EditorGUILayout.FloatField("DURATION", statsModifier.time);
                    EditorGUILayout.FloatField("CURRENT", statsModifier.currentTime);
                    EditorGUILayout.FloatField("ACTIVE", statsModifier.activeTime);
                    EditorGUI.EndDisabledGroup();
                    EditorGUI.indentLevel++;

                    EditorGUI.BeginChangeCheck();
                    
                    for (var j = 0; j < statsModifier.modifiers.Count; j++)
                    {
                        var modifier = statsModifier.modifiers[j];
                        
                        EditorGUILayout.LabelField("STAT", modifier.name);
                        modifier.add = EditorGUILayout.FloatField("ADD", modifier.add);
                        modifier.mult = EditorGUILayout.FloatField("MULT", modifier.mult);
                        statsModifier.modifiers[j] = modifier;
                    }

                    EditorGUI.indentLevel--;
                    
                    if (EditorGUI.EndChangeCheck())
                    {
                        statsModifiers.statsModifiers[i] = statsModifier;
                        statsModifiers.pendingRecalculateStats = true;
                    }
                    // EditorGUILayout.EndHorizontal();

                    if (GUILayout.Button("Remove"))
                    {
                        statsModifiers.statsModifiers[i].remove = true;
                    }
                    
                    EditorGUI.indentLevel--;
                }

                return true;
            }
        }

        sealed class TimerComponentInspector : EcsComponentInspectorTyped<TimerComponent>
        {
            public override bool OnGuiTyped(string label, ref TimerComponent timer, EcsEntityDebugView entityView)
            {

                if (entityView)
                {
                    EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
                }

                EditorGUI.indentLevel++;

                EditorGUI.BeginDisabledGroup(true);
                EditorGUILayout.LabelField("Timer", timer.timer.ToString());
                // EditorGUILayout.Toggle("Was Ready", timer.wasReady);
                EditorGUI.EndDisabledGroup();

                if (GUILayout.Button("Fill"))
                {
                    timer.timer.Fill();
                }
                
                timer.paused = EditorGUILayout.Toggle("Paused", timer.paused);
                
                EditorGUI.indentLevel--;

                return true;
            }
        }
    }
}