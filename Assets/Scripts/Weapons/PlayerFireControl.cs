using UnityEngine;
using Utilities;

namespace Weapons
{
    public class PlayerFireControl : FireControl
    {
        #region Fields
        [SerializeField] protected LayerMask targetMask;
        [SerializeField] protected float maxDistance = 100f;
        [SerializeField] protected float checkRadius = .3f;
        protected Vector3 targetPoint;
        public override Vector3 TargetPoint => targetPoint;
        [SerializeField] protected Transform currentTargetIndicator;
        protected bool firing;
        public override bool Firing
        {
            get => firing;
            set => firing = value;
        }
        [SerializeField] protected Transform castOrigin;
        /// <summary>
        /// Fires when a new target has been selected. The first parameter is the new target, the second is the old target.
        /// </summary>
        public event System.Action<EntityBase, EntityBase> OnTargetChanged = delegate { };
        #endregion

        #region Setup
        protected override void OnEnable()
        {
            base.OnEnable();
            if (!castOrigin)
            {
                Debug.LogWarning($"{this} has no set cast origin, using transform!");
                castOrigin = Transform;
            }
            Firing = false;
        }

        protected void OnDestroy()
        {
            OnTargetChanged = null;
        }
        #endregion

        #region Functionality
        protected override void PerformUpdate(float _)
        {
            UpdateTargetInfo();
            if (Firing) UpdateTargetPoint();
        }

        /// <summary>
        /// Updates the currentTargetIndicator object(if active) to point towards the current target, and activates it if the target is off-screen or far away.
        /// </summary>
        protected void UpdateTargetInfo()
        {
            if (!Target.Active())
            {
                if (currentTargetIndicator != null) currentTargetIndicator.gameObject.SetActive(false);
                UpdateTarget();
                return;
            }

            if (currentTargetIndicator != null)
            {
                //only activate the indicator when the target is off-screen or far away
                var dirToTarget = Target.position - Transform.root.position;
                var distance = dirToTarget.magnitude;
                currentTargetIndicator.gameObject.SetActive(
                    distance > 200 ||
                    Vector3.Dot(castOrigin.forward, dirToTarget) < 0.25f);
                //currentTargetIndicator.gameObject.SetActive()
                currentTargetIndicator.LookAt(Target.position);
            }
        }

        /// <summary>
        /// Uses a spherecast to find the point on the target that is closest to the player's crosshair.<br/>
        /// If no target is found, sets targetPoint to a point in front of the player at maxDistance.
        /// </summary>
        protected void UpdateTargetPoint()
        {
            if (Physics.SphereCast(castOrigin.position, checkRadius, castOrigin.forward, out RaycastHit hitInfo, maxDistance, targetMask))
            {
                targetPoint = hitInfo.point;
            }
            else
            {
                targetPoint = castOrigin.position + castOrigin.forward * maxDistance;
            }
        }

        #region Targeting
        /// <summary>
        /// Calls UpdateTarget.
        /// </summary>
        public void CycleTargets() => UpdateTarget();

        /// <summary>
        /// Iterates through all of the player's targets and selects the best one based on distance and angle.
        /// </summary>
        protected override void UpdateTarget()
        {
            if (GameManager.Player == null || Time.timeScale == 0) return;
            var targets = GameManager.Player.GetTargets();
            EntityBase bestCandidate = null;
            float bestScore = float.MinValue;
            bool targetInFov = false;
            foreach (var target in targets)
            {
                //compute a score for all of these
                if (!target.Active() || target.Untargetable || target.IsEqual(Target)) continue;
                var score = EvaluateTarget(target, out var inFov);
                if (!inFov && targetInFov) continue;
                if (score > bestScore)
                {
                    targetInFov = inFov;
                    bestCandidate = target;
                    bestScore = score;
                }
            }
            if (!Target.Active()) TargetSelected(bestCandidate);
            else TargetSelected(bestCandidate.Active() && targetInFov ? bestCandidate : Target);
        }

        /// <summary>
        /// Used to evaluate a target for selection.<br/> 
        /// Takes into account distance and angle.<br/>
        /// The inFov output parameter indicates whether the target is within the player's field of view.
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public float EvaluateTarget(EntityBase target, out bool inFov)
        {
            inFov = false;
            if (!GameManager.Player.Active() || !target.Active()) return float.MinValue;

            var direction = target.position - GameManager.Player.position;
            var distance = direction.magnitude;
            var angleScore = Vector3.Dot(direction.normalized, castOrigin.forward);
            inFov = angleScore > 0.1f;
            var distanceScore = (GlobalConfig.PlayerTargetMaxDistance - distance) /
                GlobalConfig.PlayerTargetMaxDistance;
            return angleScore * GlobalConfig.PlayerTargetAngleWeight + distanceScore *
                GlobalConfig.PlayerTargetDistanceWeight;
        }

        /// <summary>
        /// Fires when a new target has been selected.<br/>
        /// Invokes the OnTargetChanged event.<br/> 
        /// Logs the new target to console if GlobalConfig.Debug is true.
        /// </summary>
        /// <param name="newTarget"></param>
        protected void TargetSelected(EntityBase newTarget)
        {
            if (newTarget.IsEqual(Target)) return;
            OnTargetChanged?.Invoke(Target, newTarget);
            if (Application.isEditor) Debug.Log($"New target selected: {Target}.");
        }
        #endregion
        #endregion
    }
}