using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public static class FixAnimatorConditions
{
    [MenuItem("Tools/DayPay/Fix Animator Conditions")]
    public static void Fix()
    {
        string path = "Assets/Animations/Player/PlayerAnimatorController.controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null)
        {
            EditorUtility.DisplayDialog("Fix Animator Conditions", "AnimatorController not found at: " + path, "OK");
            return;
        }

        int fixedCount = 0;
        foreach (var layer in controller.layers)
        {
            var sm = layer.stateMachine;
            var states = sm.states;
            for (int i = 0; i < states.Length; i++)
            {
                var state = states[i].state;
                // Copy transitions to avoid modifying collection while iterating
                var transitions = state.transitions;
                for (int t = 0; t < transitions.Length; t++)
                {
                    var trans = transitions[t];
                    if (trans == null) continue;

                    // Copy existing data we need BEFORE removing
                    var destState = trans.destinationState;
                    var oldConditions = trans.conditions;
                    bool needsChange = false;
                    for (int c = 0; c < oldConditions.Length; c++)
                    {
                        var cond = oldConditions[c];
                        if (cond.parameter == "IsRunning" && cond.mode == AnimatorConditionMode.NotEqual)
                        {
                            cond.mode = AnimatorConditionMode.IfNot;
                            oldConditions[c] = cond;
                            needsChange = true;
                        }
                    }

                    if (needsChange)
                    {
                        // Remove old transition and create a new one with modified conditions
                        state.RemoveTransition(trans);
                        var newTrans = state.AddTransition(destState);
                        // Preserve some transition properties where possible
                        newTrans.hasExitTime = trans.hasExitTime;
                        newTrans.duration = trans.duration;
                        newTrans.offset = trans.offset;
                        newTrans.exitTime = trans.exitTime;
                        // Assign modified conditions
                        newTrans.conditions = oldConditions;
                        fixedCount++;
                    }
                }
            }
        }

        // A simpler approach: re-create controller using our CreateSimpleAnimatorController script
        // but we keep this helper to notify user
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Fix Animator Conditions", "Attempted fix. Conditions changed: " + fixedCount, "OK");
    }
}
