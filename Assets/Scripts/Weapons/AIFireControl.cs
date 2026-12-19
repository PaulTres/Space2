using System.Collections.Generic;
using Timers;
using UnityEngine;
using Utilities;

namespace Weapons
{
    public class AIFireControl : FireControl
    {
        #region Fields
        [SerializeField] protected AIFireControlParameters @params;
        protected Unit unit;
        [SerializeField] protected FireControl substitute;
        /// <summary>
        /// If this is set, the AIFireControl will use the substitute's firing state and targeting data instead of its own.<br/> 
        /// Currently only used for player control of AI weapons.
        /// </summary>
        public FireControl Substitute
        {
            get => substitute;
            set
            {
                if (substitute == value) return;
                if (substitute.Active()) Target = null;
                substitute = value;
            }
        }
        public override bool Firing
        {
            get => Substitute.Active() ? Substitute.Firing : Target.Active();
            set => throw new System.NotImplementedException();
        }
        public override Vector3 TargetPoint
        {
            get
            {
                if (Substitute.Active()) return Substitute.TargetPoint;
                if (!Target.Active()) return Transform.position + Transform.forward * 10f;
                return ComputeTargetingPosition(Target);
            }
        }
        public override EntityBase Target
        {
            get => Substitute.Active() ? Substitute.Target : base.Target;
        }
        protected CountdownTimer shotCooldownTimer;
        protected bool shouldShoot => shotCooldownTimer != null && !shotCooldownTimer.IsRunning;
        [SerializeField] protected float currentShotCooldown;
        [SerializeField] protected float currentErrorAngle;
        [SerializeField] protected float readinessValue = -1;
        public bool TargetProjectiles => @params.TargetProjectiles;

        [SerializeField] protected List<WeaponBase> weapons = new();
        protected int burstCount;
        /// <summary>
        /// This is the index of the last weapon that was fired. It is used to determine which weapon to fire next if burst firing is used..
        /// </summary>
        protected int lastIndex;
        [SerializeField] protected bool targetUnits;
        [field: SerializeField] public Sprite Icon { get; protected set; }
        #endregion

        #region Setup
        protected virtual void OnValidate()
        {
            if (weapons.IsEmpty())
            {
                weapons = new(GetComponentsInChildren<WeaponBase>());
            }
            if (unit == null) unit = GetComponentInParent<Unit>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            targetUnits = @params.TargetUnits | GetComponentInParent<PlayerFireControl>() == null;
            if (Application.isEditor && !targetUnits) Log($"Flag targetUnits set to false.");
            readinessValue = 0;
            lastIndex = 0;
            shotCooldownTimer ??= new(@params.MaxShotCooldown);
            shotCooldownTimer.Reset(@params.MaxShotCooldown);
            if (!@params.FireImmediately) shotCooldownTimer.Start();
            if (@params.BurstCount <= 0) burstCount = weapons.Count;
            else burstCount = Mathf.Min(@params.BurstCount, weapons.Count);
            currentErrorAngle = @params.MaxErrorAngle;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Substitute = null;
            shotCooldownTimer?.Stop();
            Target = null;
        }

        protected void OnDestroy()
        {
            shotCooldownTimer?.Dispose();
        }
        #endregion

        #region Functionality
        public bool Shoot(bool substituteActive)
        {
            bool result = false;
            if (substituteActive)
            {
                for (int i = 0; i < weapons.Count; i++)
                {
                    result |= weapons[i].Shoot(TargetPoint, Target);
                }
            }
            else
            {
                var point = TargetPoint;
                for (int i = 0; i < burstCount; i++)
                {
                    var weapon = weapons[lastIndex];
                    result |= weapon.Shoot(point, Target);
                    lastIndex = (lastIndex + 1) % weapons.Count;
                }
            }
            return result;
        }

        protected override void PerformUpdate(float dt)
        {
            if (Substitute.Active())
            {
                if (Substitute.Firing) Shoot(true);
                return;
            }
            UpdateTarget();
            if (Target.Active())
            {
                IncreaseReadiness(dt);
                if (!shouldShoot) return;
                if (Shoot(false))
                {
                    currentShotCooldown = @params.GetShotCooldown(readinessValue);
                    shotCooldownTimer.Reset(currentShotCooldown);
                    shotCooldownTimer.Start();
                }
            }
            else DecreaseReadiness(dt);
        }

        /// <summary>
        /// Increases weapon rate of fire.
        /// </summary>
        /// <param name="deltaTime"></param>
        public virtual void IncreaseReadiness(float deltaTime)
        {
            if (@params.ReadinessRampUp > 0)
            {
                readinessValue = Mathf.Min(1, readinessValue + deltaTime * @params.ReadinessRampUp);
            }
        }

        /// <summary>
        /// Decreases weapon rate of fire.
        /// </summary>
        /// <param name="deltaTime"></param>
        public virtual void DecreaseReadiness(float deltaTime)
        {
            if (@params.ReadinessRampDown > 0)
            {
                readinessValue = Mathf.Max(0, readinessValue - deltaTime * @params.ReadinessRampDown);
            }
        }

        #region Targeting
        /// <summary>
        /// Returns whether a given target is valid for the turret to aim at. 
        /// Checks for obstructions, if the target is active, within range, 
        /// and within the turret's angle limits.
        /// </summary>
        /// <param name="target">The target to check.</param>
        /// <returns>True if the target is valid, false otherwise.</returns>
        protected bool IsTargetValid(EntityBase target)
        {
            if (!target.Active() || target.Untargetable) return false;

            if (Physics.Linecast(Transform.position, target.Transform.position,
                GlobalConfig.GetTurretObstructionMask(unit.Team)))
            {
                if (Application.isEditor) Log($"Obstructed!");
                return false;
            }
            return true;
        }

        protected override void UpdateTarget()
        {
            EntityBase bestTarget = null;
            float bestTargetScore = -@params.MinUtilityDelta;

            #region Point defence
            if (TargetProjectiles)
            {
                (var count, var missiles) = unit.GetMissiles();
                if (count > 0)
                {
                    if (Application.isEditor) Log($"{unit} has {count} missiles in range.");

                    var currentM = Target.Active() ? Target as Missile : null;
                    bool targetIsAimedAtOwner = currentM != null && currentM.Target.
                        IsEqual(unit);

                    for (int i = 0; i < count; i++)
                    {
                        if (missiles[i] == null || !missiles[i].gameObject.activeSelf) continue;
                        var m = missiles[i].transform.GetComponentViaRegister<Missile>();
                        if (!IsTargetValid(m)) continue;
                        var newScore = @params.TargetEvaluation.Evaluate(unit, m);
                        if (newScore <= 0) continue;
                        if (!bestTarget.Active())
                        {
                            targetIsAimedAtOwner = m.Target.IsEqual(unit);
                            bestTarget = m;
                            bestTargetScore = newScore;
                        }
                        else
                        {
                            if (targetIsAimedAtOwner)
                            {
                                if (m.Target.IsEqual(unit) && newScore > bestTargetScore)
                                {
                                    bestTargetScore = newScore;
                                    bestTarget = m;
                                }
                            }
                            else
                            {
                                if (m.Target.IsEqual(unit))
                                {
                                    bestTargetScore = newScore;
                                    bestTarget = m;
                                    targetIsAimedAtOwner = true;
                                }
                                else if (newScore > bestTargetScore)
                                {
                                    bestTargetScore = newScore;
                                    bestTarget = m;
                                }
                            }
                        }
                    }
                    Target = bestTarget;
                    if (targetIsAimedAtOwner) return;
                }
            }
            #endregion

            if (!targetUnits) return;

            #region Targeting units
            foreach (var target in unit.GetTargets())
            {
                if (!target.Active()) continue;
                var score = @params.TargetEvaluation.Evaluate(unit, target);
                if (score > bestTargetScore + @params.MinUtilityDelta)
                {
                    bestTarget = target;
                    bestTargetScore = score;
                }
            }
            Target = bestTarget;
            #endregion
        }

        /// <summary>
        /// Computes the position to aim at for a given target, taking into account the 
        /// target's movement and the projectile speed. Induces accuracy penalty.
        /// </summary>
        /// <param name="target">The target to aim at.</param>
        /// <returns>The position to aim at.</returns>
        public Vector3 ComputeTargetingPosition(ImprovedMonoBehaviour target)
        {
            if (!weapons[0].AimAtTarget)
            {
                //if the weapon does not rotate to aim, the math below is a waste of CPU
                return target.position;
            }
            float timeToHit = 0;
            var m = weapons[0].BulletData as ProjectileData;
            var dir = (target.position - position).normalized;
            var distance = (target.position - position).magnitude;
            if (m != null) timeToHit = distance / (m.Speed + Mathf.Epsilon);

            var futureTargetPos = target.position + target.LinearVelocity * timeToHit;

            var errorAngle = @params.GetErrorAngle(readinessValue);
            if (errorAngle > 0)
            {
                var errorRadius = Mathf.Tan(errorAngle * Mathf.Deg2Rad) * distance;
                var circle = Extensions.GetRandomPointOnCircle();
                var look = Quaternion.LookRotation(dir);
                var up = look * Vector3.up;
                var right = look * Vector3.right;
                futureTargetPos += (up * circle.y + right * circle.x) * errorRadius;
            }

            return futureTargetPos;
        }
        #endregion
        #endregion
    }
}