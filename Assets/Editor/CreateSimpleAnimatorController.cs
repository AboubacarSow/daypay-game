using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public static class CreateSimpleAnimatorController
{
    [MenuItem("Tools/DayPay/Create Simple Animator Controller")]
    public static void CreateController()
    {
        // Ensure folder
        string animFolder = "Assets/Animations/Player";
        if (!System.IO.Directory.Exists(animFolder))
            System.IO.Directory.CreateDirectory(animFolder);

        AssetDatabase.Refresh();

        // Create animator controller
        string controllerPath = animFolder + "/PlayerAnimatorController.controller";
        var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

        // Parameters needed by CharacterAnimationController
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsRunning", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsJumping", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsAiming", AnimatorControllerParameterType.Bool);
        controller.AddParameter("IsShooting", AnimatorControllerParameterType.Bool);
        controller.AddParameter("ShootTrigger", AnimatorControllerParameterType.Trigger);

        // Create simple animation clips
        string idlePath = animFolder + "/Idle.anim";
        string walkPath = animFolder + "/Walk.anim";
        string runPath = animFolder + "/Run.anim";
        string jumpPath = animFolder + "/Jump.anim";

        AnimationClip idle = new AnimationClip();
        AnimationClip walk = new AnimationClip();
        AnimationClip run = new AnimationClip();
        AnimationClip jump = new AnimationClip();

        AssetDatabase.CreateAsset(idle, idlePath);
        AssetDatabase.CreateAsset(walk, walkPath);
        AssetDatabase.CreateAsset(run, runPath);
        AssetDatabase.CreateAsset(jump, jumpPath);

        // Add states
        var rootStateMachine = controller.layers[0].stateMachine;

        var idleState = rootStateMachine.AddState("Idle");
        idleState.motion = idle;

        var walkState = rootStateMachine.AddState("Walk");
        walkState.motion = walk;

        var runState = rootStateMachine.AddState("Run");
        runState.motion = run;

        var jumpState = rootStateMachine.AddState("Jump");
        jumpState.motion = jump;

        // Set Idle as default
        rootStateMachine.defaultState = idleState;

        // Simple transitions: Idle -> Walk based on Speed > 0.1, Walk -> Run if IsRunning true, any -> Jump if IsJumping true
        var transIdleToWalk = idleState.AddTransition(walkState);
        transIdleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        transIdleToWalk.hasExitTime = false;

        var transWalkToIdle = walkState.AddTransition(idleState);
        transWalkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        transWalkToIdle.hasExitTime = false;

        var transWalkToRun = walkState.AddTransition(runState);
        transWalkToRun.AddCondition(AnimatorConditionMode.If, 0, "IsRunning");
        transWalkToRun.hasExitTime = false;

        var transRunToWalk = runState.AddTransition(walkState);
        transRunToWalk.AddCondition(AnimatorConditionMode.NotEqual, 1, "IsRunning");
        transRunToWalk.hasExitTime = false;

        // Jump transitions
        var anyState = rootStateMachine.AddState("AnyTemp");
        // We'll instead add transitions from states to jump
        var t1 = idleState.AddTransition(jumpState);
        t1.AddCondition(AnimatorConditionMode.If, 0, "IsJumping");
        t1.hasExitTime = false;

        var t2 = walkState.AddTransition(jumpState);
        t2.AddCondition(AnimatorConditionMode.If, 0, "IsJumping");
        t2.hasExitTime = false;

        var t3 = runState.AddTransition(jumpState);
        t3.AddCondition(AnimatorConditionMode.If, 0, "IsJumping");
        t3.hasExitTime = false;

        // Jump -> Idle (when IsGrounded true)
        var jt = jumpState.AddTransition(idleState);
        jt.AddCondition(AnimatorConditionMode.If, 0, "IsGrounded");
        jt.hasExitTime = false;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Animator Created", "PlayerAnimatorController + placeholder clips created at: " + animFolder, "OK");
    }
}
