using AI;
using UnityEngine;

namespace Weapons
{
    [CreateAssetMenu(menuName = "AI/Fire control parameters", fileName = "AI fire control")]
    public class AIFireControlParameters : ScriptableObject
    {
        [Tooltip("If true, the AI will check for projectiles around itself using its parent EntityBase GetMissiles method.")]
        [field: SerializeField] public bool TargetProjectiles { get; protected set; } = false;
        [Tooltip("If false, the AI will only target units on its own if there isn't a PlayerFireControl present in the hierarchy.")]
        [field: SerializeField] public bool TargetUnits { get; protected set; } = true;
        [field: SerializeField] public TargetEvaluation TargetEvaluation { get; protected set; }
        [Tooltip("The utility of  a new target must be higher than the current target's utility by at least this amount for the AI to switch targets.")]
        [field: SerializeField] public float MinUtilityDelta { get; protected set; } = 0;

        #region Readiness
        [Tooltip("How quickly the rate of fire of this Weapons increases when continuously firing.")]
        [field: SerializeField] public float ReadinessRampUp { get; protected set; } = 0.1f;
        [Tooltip("How quickly the rate of fire of this Weapons decreases when not continuously firing.")]
        [field: SerializeField] public float ReadinessRampDown { get; protected set; } = 1f;
        [SerializeField]
        protected AnimationCurve rateOfFireCurve = new(
                new Keyframe(0f, 1f),
                new Keyframe(1f, 0f)
            );
        [SerializeField]
        protected AnimationCurve accuracyCurve = new(
                new Keyframe(0f, 1f),
                new Keyframe(1f, 0f)
            );
        [Tooltip("Editor only. Will reset the value of the curve to a downward slope.")]
        [SerializeField] protected bool resetCurves;

        protected virtual void OnValidate()
        {
            rateOfFireCurve ??= new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(1f, 0f)
            );
            if (resetCurves)
            {
                resetCurves = false;
                rateOfFireCurve = new AnimationCurve(
                    new Keyframe(0f, 1f),
                    new Keyframe(1f, 0f)
                );
                accuracyCurve = new AnimationCurve(
                    new Keyframe(0f, 1f),
                    new Keyframe(1f, 0f)
                );
            }
            MinShotCooldown = Mathf.Min(MinShotCooldown, MaxShotCooldown);
        }

        public float GetShotCooldown(float value) => Mathf.Lerp(MinShotCooldown, MaxShotCooldown, Mathf.Clamp01(rateOfFireCurve.Evaluate(value)));

        public float GetErrorAngle(float value) => Mathf.Lerp(MinErrorAngle, MaxErrorAngle, Mathf.Clamp01(accuracyCurve.Evaluate(value)));

        #region Rate of fire
        [Header("Rate of fire")]
        [Tooltip("If set to a value greater than 0, the AI will fire BurstCount weapons each cycle.")]
        [field: SerializeField] public int BurstCount { get; protected set; } = -1;
        [Tooltip("If true, the AI fire control's cooldown will kick in after the first shot taken.")]
        [field: SerializeField] public bool FireImmediately { get; protected set; } = true;
        [Tooltip("Maximum cooldown between shots. The shot cooldown starts at this value.")]
        [field: SerializeField] public float MaxShotCooldown { get; protected set; } = 5;
        [Tooltip("Minimum shot cooldown.")]
        [field: SerializeField] public float MinShotCooldown { get; protected set; } = 1;
        #endregion

        #region Accuracy
        [field: SerializeField] public float MaxErrorAngle { get; protected set; } = 5;
        [field: SerializeField] public float MinErrorAngle { get; protected set; } = 0;
        #endregion
        #endregion
    }
}