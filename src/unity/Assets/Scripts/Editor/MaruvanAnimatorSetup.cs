#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Maruvan.Editor
{
    /// <summary>
    /// Run via: Unity menu → Maruvan → Create Warrior Animator Controller
    /// Creates WarriorAnimator.controller at Assets/Art/Characters/Animations/
    /// with every parameter already used by PlayerController, ShapeshiftingSystem,
    /// CombatController, and StealthSystem pre-wired.
    /// Assign animation clips in the Animator window after importing Mixamo FBX files.
    /// </summary>
    public static class MaruvanAnimatorSetup
    {
        const string ControllerPath = "Assets/Art/Characters/Animations/WarriorAnimator.controller";

        [MenuItem("Maruvan/Create Warrior Animator Controller")]
        public static void Create()
        {
            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

            AddParameters(ctrl);
            BuildStateMachine(ctrl.layers[0].stateMachine);

            EditorUtility.SetDirty(ctrl);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject = ctrl;
            Debug.Log("[Maruvan] WarriorAnimator.controller created. Assign Mixamo clips in the Animator window.");
        }

        // ── Parameters ────────────────────────────────────────────────────────

        static void AddParameters(AnimatorController ctrl)
        {
            // Locomotion — set by PlayerController.UpdateAnimator()
            ctrl.AddParameter("Speed",       AnimatorControllerParameterType.Float);
            ctrl.AddParameter("Grounded",    AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("Crouching",   AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("FreeFall",    AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("WallRunning", AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("Hanging",     AnimatorControllerParameterType.Bool);

            // Parkour triggers — set by PlayerController
            ctrl.AddParameter("Jump",    AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("ClimbUp", AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Vault",   AnimatorControllerParameterType.Trigger);

            // Shapeshifting — set by ShapeshiftingSystem.PerformTransition()
            ctrl.AddParameter("TransformStart",    AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("TransformComplete", AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("TargetForm",        AnimatorControllerParameterType.Int);
            ctrl.AddParameter("CurrentForm",       AnimatorControllerParameterType.Int);

            // Combat — to be called by CombatController
            ctrl.AddParameter("AttackLight", AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("AttackHeavy", AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Dodge",       AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Parry",       AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Hit",         AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("Death",       AnimatorControllerParameterType.Trigger);

            // Stealth — to be called by StealthSystem
            ctrl.AddParameter("Sneaking", AnimatorControllerParameterType.Bool);
        }

        // ── State machine ─────────────────────────────────────────────────────

        static void BuildStateMachine(AnimatorStateMachine sm)
        {
            // Layout positions for readability in the Animator window
            // ── Locomotion ────────────────────────────────────────────────
            var idle       = State(sm, "Idle",        new Vector3(-500,   0));
            var walk       = State(sm, "Walk",        new Vector3(-500,  80));
            var run        = State(sm, "Run",         new Vector3(-500, 160));
            var crouchIdle = State(sm, "Crouch_Idle", new Vector3(-250,   0));
            var crouchWalk = State(sm, "Crouch_Walk", new Vector3(-250,  80));
            var sneakIdle  = State(sm, "Sneak_Idle",  new Vector3(-250, 160));
            var sneakWalk  = State(sm, "Sneak_Walk",  new Vector3(-250, 240));

            // ── Airborne ──────────────────────────────────────────────────
            var jumpState = State(sm, "Jump",     new Vector3(0,   0));
            var freeFall  = State(sm, "FreeFall", new Vector3(0,  80));
            var land      = State(sm, "Land",     new Vector3(0, 160));

            // ── Parkour ───────────────────────────────────────────────────
            var wallRun = State(sm, "WallRun",  new Vector3(250,   0));
            var hang    = State(sm, "Hang",     new Vector3(250,  80));
            var climbUp = State(sm, "ClimbUp",  new Vector3(250, 160));
            var vault   = State(sm, "Vault",    new Vector3(250, 240));

            // ── Combat ────────────────────────────────────────────────────
            var atk1   = State(sm, "Attack_Light_1", new Vector3(500,   0));
            var atk2   = State(sm, "Attack_Light_2", new Vector3(500,  80));
            var atk3   = State(sm, "Attack_Light_3", new Vector3(500, 160));
            var atkHvy = State(sm, "Attack_Heavy",   new Vector3(500, 240));
            var dodge  = State(sm, "Dodge",          new Vector3(500, 320));
            var parry  = State(sm, "Parry",          new Vector3(500, 400));

            // ── Reactions ─────────────────────────────────────────────────
            var hit   = State(sm, "Hit_React", new Vector3(750,   0));
            var death = State(sm, "Death",     new Vector3(750,  80));

            // ── Transformation ────────────────────────────────────────────
            var txStart = State(sm, "Transform_Start", new Vector3(750, 200));
            var txEnd   = State(sm, "Transform_End",   new Vector3(750, 280));

            sm.defaultState = idle;

            // ────────────────────────────────────────────────────────────────
            // LOCOMOTION TRANSITIONS
            // ────────────────────────────────────────────────────────────────

            Transition(idle, walk, 0.15f,
                (AnimatorConditionMode.Greater, 0.1f, "Speed"),
                (AnimatorConditionMode.IfNot,   0f,   "Crouching"),
                (AnimatorConditionMode.IfNot,   0f,   "Sneaking"));

            Transition(walk, run, 0.15f,
                (AnimatorConditionMode.Greater, 4.0f, "Speed"),
                (AnimatorConditionMode.IfNot,   0f,   "Crouching"));

            Transition(run, walk, 0.15f,
                (AnimatorConditionMode.Less,    4.0f, "Speed"),
                (AnimatorConditionMode.Greater, 0.1f, "Speed"));

            Transition(walk, idle, 0.2f,
                (AnimatorConditionMode.Less, 0.1f, "Speed"));

            Transition(run, idle, 0.2f,
                (AnimatorConditionMode.Less, 0.1f, "Speed"));

            // Crouch
            Transition(idle, crouchIdle, 0.1f,
                (AnimatorConditionMode.If,    0f, "Crouching"),
                (AnimatorConditionMode.IfNot, 0f, "Sneaking"));
            Transition(walk, crouchWalk, 0.1f,
                (AnimatorConditionMode.If,    0f, "Crouching"),
                (AnimatorConditionMode.IfNot, 0f, "Sneaking"));
            Transition(crouchIdle, idle,     0.1f, (AnimatorConditionMode.IfNot, 0f, "Crouching"));
            Transition(crouchWalk, crouchIdle, 0.1f, (AnimatorConditionMode.Less, 0.1f, "Speed"));
            Transition(crouchIdle, crouchWalk, 0.1f, (AnimatorConditionMode.Greater, 0.1f, "Speed"));

            // Sneak
            Transition(idle, sneakIdle, 0.1f,
                (AnimatorConditionMode.If,    0f, "Sneaking"),
                (AnimatorConditionMode.IfNot, 0f, "Crouching"));
            Transition(sneakIdle, idle,     0.1f, (AnimatorConditionMode.IfNot, 0f, "Sneaking"));
            Transition(sneakIdle, sneakWalk, 0.1f, (AnimatorConditionMode.Greater, 0.1f, "Speed"));
            Transition(sneakWalk, sneakIdle, 0.1f, (AnimatorConditionMode.Less,    0.1f, "Speed"));

            // ────────────────────────────────────────────────────────────────
            // AIRBORNE TRANSITIONS
            // ────────────────────────────────────────────────────────────────

            AnyTransition(sm, jumpState, 0.1f,
                canTransitionToSelf: false,
                (AnimatorConditionMode.If, 0f, "Jump"));

            ExitTimeTransition(jumpState, freeFall, 0.6f, 0.15f);

            // Fall from ledge (no jump)
            foreach (var groundState in new[] { idle, walk, run })
                Transition(groundState, freeFall, 0.05f,
                    (AnimatorConditionMode.If,    0f, "FreeFall"),
                    (AnimatorConditionMode.IfNot, 0f, "Grounded"));

            Transition(freeFall, land, 0.1f,
                (AnimatorConditionMode.If,    0f, "Grounded"),
                (AnimatorConditionMode.IfNot, 0f, "FreeFall"));

            ExitTimeTransition(land, idle, 0.75f, 0.15f);

            // ────────────────────────────────────────────────────────────────
            // PARKOUR TRANSITIONS
            // ────────────────────────────────────────────────────────────────

            AnyTransition(sm, wallRun, 0.1f, false,
                (AnimatorConditionMode.If, 0f, "WallRunning"));
            Transition(wallRun, freeFall, 0.1f,
                (AnimatorConditionMode.IfNot, 0f, "WallRunning"));

            AnyTransition(sm, hang, 0.15f, false,
                (AnimatorConditionMode.If, 0f, "Hanging"));
            AnyTransition(sm, climbUp, 0.1f, false,
                (AnimatorConditionMode.If, 0f, "ClimbUp"));
            ExitTimeTransition(climbUp, idle, 0.9f, 0.2f);

            AnyTransition(sm, vault, 0.05f, false,
                (AnimatorConditionMode.If, 0f, "Vault"));
            ExitTimeTransition(vault, run, 0.8f, 0.1f);

            // ────────────────────────────────────────────────────────────────
            // COMBAT TRANSITIONS
            // ────────────────────────────────────────────────────────────────

            // Light combo chain: Any → atk1 → atk2 → atk3 → idle
            AnyTransition(sm, atk1, 0.05f, false,
                (AnimatorConditionMode.If, 0f, "AttackLight"));
            Transition(atk1, atk2, 0.1f,
                (AnimatorConditionMode.If, 0f, "AttackLight"));
            ExitTimeTransition(atk1, idle, 0.85f, 0.15f);
            Transition(atk2, atk3, 0.1f,
                (AnimatorConditionMode.If, 0f, "AttackLight"));
            ExitTimeTransition(atk2, idle, 0.85f, 0.15f);
            ExitTimeTransition(atk3, idle, 0.9f, 0.2f);

            // Heavy
            AnyTransition(sm, atkHvy, 0.05f, false,
                (AnimatorConditionMode.If, 0f, "AttackHeavy"));
            ExitTimeTransition(atkHvy, idle, 0.9f, 0.2f);

            // Dodge
            AnyTransition(sm, dodge, 0.05f, false,
                (AnimatorConditionMode.If, 0f, "Dodge"));
            ExitTimeTransition(dodge, idle, 0.8f, 0.15f);

            // Parry
            AnyTransition(sm, parry, 0.05f, false,
                (AnimatorConditionMode.If, 0f, "Parry"));
            ExitTimeTransition(parry, idle, 0.75f, 0.15f);

            // ────────────────────────────────────────────────────────────────
            // REACTION TRANSITIONS
            // ────────────────────────────────────────────────────────────────

            AnyTransition(sm, hit, 0.05f, false,
                (AnimatorConditionMode.If, 0f, "Hit"));
            ExitTimeTransition(hit, idle, 0.7f, 0.15f);

            // Death is terminal — no exit
            AnyTransition(sm, death, 0.1f, false,
                (AnimatorConditionMode.If, 0f, "Death"));

            // ────────────────────────────────────────────────────────────────
            // TRANSFORMATION TRANSITIONS
            // ────────────────────────────────────────────────────────────────

            AnyTransition(sm, txStart, 0.1f, false,
                (AnimatorConditionMode.If, 0f, "TransformStart"));

            // Mid-transition (timed, not triggered — ShapeshiftingSystem waits transitionTime * 0.5f)
            ExitTimeTransition(txStart, txEnd, 0.5f, 0.15f);

            // TransformComplete trigger fires from ShapeshiftingSystem after full transition
            Transition(txEnd, idle, 0.2f,
                (AnimatorConditionMode.If, 0f, "TransformComplete"));

            // Fallback exit time in case TransformComplete isn't fired
            ExitTimeTransition(txEnd, idle, 0.95f, 0.2f);
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        static AnimatorState State(AnimatorStateMachine sm, string name, Vector3 pos)
        {
            var s = sm.AddState(name, pos);
            s.writeDefaultValues = false;
            return s;
        }

        static void Transition(AnimatorState from, AnimatorState to, float duration,
            params (AnimatorConditionMode mode, float threshold, string param)[] conditions)
        {
            var t = from.AddTransition(to);
            t.hasExitTime = false;
            t.duration = duration;
            foreach (var (mode, threshold, param) in conditions)
                t.AddCondition(mode, threshold, param);
        }

        static void ExitTimeTransition(AnimatorState from, AnimatorState to, float exitTime, float duration)
        {
            var t = from.AddTransition(to);
            t.hasExitTime = true;
            t.exitTime = exitTime;
            t.duration = duration;
        }

        static void AnyTransition(AnimatorStateMachine sm, AnimatorState to, float duration,
            bool canTransitionToSelf,
            params (AnimatorConditionMode mode, float threshold, string param)[] conditions)
        {
            var t = sm.AddAnyStateTransition(to);
            t.duration = duration;
            t.canTransitionToSelf = canTransitionToSelf;
            t.hasExitTime = false;
            foreach (var (mode, threshold, param) in conditions)
                t.AddCondition(mode, threshold, param);
        }
    }
}
#endif
