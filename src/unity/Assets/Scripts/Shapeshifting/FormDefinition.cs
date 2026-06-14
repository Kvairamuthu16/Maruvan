using System;
using System.Collections.Generic;
using UnityEngine;

namespace Maruvan.Shapeshifting
{
    [CreateAssetMenu(fileName = "FormDefinition", menuName = "Maruvan/Shapeshifting/Form Definition")]
    public class FormDefinition : ScriptableObject
    {
        [Header("Identity")]
        public AnimalForm FormType;
        public string FormName;
        [TextArea(2, 4)] public string FormDescription;
        public string TamilName;
        public Sprite FormIcon;
        public Color FormColor = Color.white;

        [Header("Unlock")]
        public int ChapterUnlocked;
        public string UnlockCondition;

        [Header("Energy")]
        [Range(0, 50)] public float TransformationCost = 20f;
        [Range(0, 10)] public float MaintenanceCostPerSecond = 3f;

        [Header("Form Root")]
        public GameObject FormRoot;
        public RuntimeAnimatorController AnimatorController;

        [Header("Movement")]
        public float MoveSpeed = 6f;
        public float JumpHeight = 1.5f;
        public bool CanFly;
        public float FlySpeed = 12f;
        public bool CanSwim;
        public float SwimSpeed = 5f;

        [Header("Combat")]
        public float AttackDamageMultiplier = 1f;
        public float DefenseMultiplier = 1f;
        public float StealthMultiplier = 1f;

        [Header("Stat Modifiers")]
        public FormStatModifiers StatModifiers;

        [Header("Abilities")]
        public List<FormAbility> Abilities;
        public List<FormAbility> UnlockedByMastery;

        [Header("Visual Effects")]
        public ParticleSystem ActiveAura;
        public Material[] FormMaterials;

        [Header("Audio")]
        public AudioClip IdleSound;
        public AudioClip MovementSound;
        public AudioClip AttackSound;
        public AudioClip[] VocalSounds;

        [Header("AI Reactions")]
        public bool CiviliansFleeOnSight;
        public bool WildAnimalsFleeSight;
        public float DetectionRadiusModifier = 1f;
        public bool HasTempleBlend;
    }

    [Serializable]
    public struct FormStatModifiers
    {
        public float SpeedMultiplier;
        public float HealthMultiplier;
        public float DamageMultiplier;
        public float StealthMultiplier;
        public float JumpMultiplier;
        public bool ImmuneToFall;
        public bool CanBreachWalls;
        public bool CanPassThroughSmallSpaces;
        public bool HasThermalVision;
        public bool HasScentTracking;
        public bool HasEcholocation;
    }

    [Serializable]
    public class FormAbility
    {
        public string AbilityId;
        public string AbilityName;
        [TextArea(1, 3)] public string Description;
        public Sprite Icon;
        public float Cooldown;
        public float ShiftEnergyCost;
        public int MasteryLevelRequired;
        public KeyCode InputKey;
    }
}
