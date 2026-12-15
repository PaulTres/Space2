using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Utilities;
using Weapons;

namespace Player.UI.BoundingBoxes
{
    public class PlayerTargetingUI : Singleton<PlayerTargetingUI>
    {
        #region Fields
        [SerializeField] protected Camera primaryCamera;
        [Header("Object tracking")]
        [SerializeField] protected BoundingBox boundingBoxPrefab;
        [SerializeField] protected Sprite unitIcon;
        [SerializeField] protected Sprite missileIcon;
        [SerializeField] protected RectTransform boundingBoxParent;
        [SerializeField] protected float minScale = .1f, maxScale = 1f;
        [Header("Materials")]
        [SerializeField] protected Material enemyMaterial;
        [SerializeField] protected Material allyMaterial;
        [SerializeField] protected Material neutralMaterial;
        protected readonly Stack<BoundingBox> boundingBoxPool = new();
        protected readonly Dictionary<EntityBase, BoundingBox> boundingBoxes = new();
        [SerializeField] protected TextMeshProUGUI targetInfoText;
        protected PlayerShipControls owner;
        protected PlayerFireControl fireControl;
        /// <summary>
        /// Target provided by the PlayerFireControl script.
        /// </summary>
        public EntityBase Target => fireControl.Target;
        [SerializeField] protected Transform currentTargetIndicator;
        [SerializeField] protected float screenMargin = 0.1f;
        #endregion

        #region Setup
        protected override void InitializeSingleton()
        {
            base.InitializeSingleton();
            if (primaryCamera == null) primaryCamera = GetComponentInChildren<Camera>();
            owner = GetComponentInParent<PlayerShipControls>();
            fireControl = GetComponentInParent<PlayerFireControl>();
        }

        protected virtual void OnEnable()
        {
            foreach (var unit in UnitManager.GetAllShips())
            {
                RegisterTarget(unit);
            }
            fireControl.OnTargetChanged += NewTargetSelected;
            GlobalUpdater.RegisterLateUpdate(PerformLateUpdate);
        }

        protected void OnDisable()
        {
            foreach (var b in boundingBoxes)
            {
                if (b.Value != null) b.Value.Hide();
            }
            boundingBoxes.Clear();
            fireControl.OnTargetChanged -= NewTargetSelected;
            GlobalUpdater.DeregisterLateUpdate(PerformLateUpdate);
        }
        #endregion

        #region Functionality
        public void PerformLateUpdate(float _)
        {
            foreach (var (target, bbox) in boundingBoxes)
            {
                ProcessTarget(target, bbox);
            }
            UpdateCurrentTargetInfo();
        }

        #region Bounding boxes
        protected bool IsOnScreen(Vector3 v)
        {
            if (float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsInfinity(v.x) || float.IsInfinity(v.y)) return false;
            if (v.z < primaryCamera.nearClipPlane) return false;
            return v.x > -screenMargin && v.x < 1 + screenMargin &&
                   v.y > -screenMargin && v.y < 1 + screenMargin;
        }

        protected Vector2 ViewportToLocal(Vector3 viewportPos)
        {
            Rect r = boundingBoxParent.rect;
            return new Vector2(
                r.xMin + viewportPos.x * r.width,
                r.yMin + viewportPos.y * r.height);
        }

        /// <summary>
        /// Handles bounding box and other UI aspects of objects.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="bbox"></param>
        protected void ProcessTarget(ImprovedMonoBehaviour target, BoundingBox bbox)
        {
            if (bbox == null) return;
            if (!target.Active())
            {
                bbox.Hide();
                return;
            }

            var directionToTarget = target.position - owner.position;
            var distance = directionToTarget.magnitude;
            Vector3 viewportPos = primaryCamera.WorldToViewportPoint(target.position);

            if (!IsOnScreen(viewportPos))
            {
                bbox.Hide();
            }
            else
            {
                bbox.RectTransform.localPosition = ViewportToLocal(viewportPos);
                bbox.Show();
                bbox.DistanceText.text = distance.ConvertToDistance();

                #region Scaling
                //scale based on distance
                float distanceToCamera = Vector3.Distance(primaryCamera.transform.position, target.position);
                var size = Mathf.Clamp(GlobalConfig.IconSizeCoefficient / (distanceToCamera + 0.00001f),
                    minScale, maxScale);
                bbox.RectTransform.localScale = Vector3.one * size;
                #endregion
            }
        }

        protected BoundingBox GetBoundingBox()
        {
            if (boundingBoxPool.Count == 0)
            {
                return Instantiate(boundingBoxPrefab, boundingBoxParent);
            }
            return boundingBoxPool.Pop();
        }

        public void RegisterTarget(EntityBase target)
        {
            if (!target.Active() || target.Transform == Transform.root || boundingBoxes.ContainsKey(target)) return;

            Debug.Log($"{target} registered");
            var bbox = GetBoundingBox();
            bbox.SelectionIcon.enabled = false;
            if (target is Missile) bbox.BBox.sprite = missileIcon;
            else bbox.BBox.sprite = unitIcon;
            bbox.Hide();
            if (target.Team == GlobalConfig.PlayerTeam)
            {
                bbox.BBox.material = allyMaterial;
            }
            else if (target.Team == GlobalConfig.EnemyTeam)
            {
                bbox.BBox.material = enemyMaterial;
            }
            else
            {
                bbox.BBox.material = neutralMaterial;
            }
            bbox.PriorityText.enabled = target.CriticalObjective;
            //bbox.BBox.SetAllDirty();
            bbox.gameObject.SetActive(true);
            boundingBoxes.Add(target, bbox);
        }

        public void UnregisterTarget(EntityBase target)
        {
            if (boundingBoxes.TryGetValue(target, out var bbox))
            {
                //Debug.Log($"{target} unregistered");
                bbox.Hide();
                bbox.gameObject.SetActive(false);
                boundingBoxes.Remove(target);
                boundingBoxPool.Push(bbox);
            }
        }
        #endregion

        #region Current target
        public void NewTargetSelected(EntityBase oldTarget, EntityBase newTarget)
        {
            if (oldTarget.Active() && boundingBoxes.TryGetValue(oldTarget, out var oldBbox))
            {
                oldBbox.SelectionIcon.enabled = false;
            }
            if (boundingBoxes.TryGetValue(newTarget, out var newBbox))
            {
                newBbox.SelectionIcon.enabled = true;
            }
        }

        protected void UpdateCurrentTargetInfo()
        {
            if (!Target.Active())
            {
                if (currentTargetIndicator != null) currentTargetIndicator.gameObject.SetActive(false);
                fireControl.CycleTargets();
                if (targetInfoText != null) targetInfoText.text = "";
                return;
            }

            var dirToTarget = Target.position - Transform.root.position;
            var distance = dirToTarget.magnitude;

            #region Target indicator
            if (currentTargetIndicator != null)
            {
                //only activate the indicator when the target is off-screen or far away
                currentTargetIndicator.gameObject.SetActive(
                    distance > 200 ||
                    (boundingBoxes.TryGetValue(Target, out var bbox) && bbox.Hidden) ||
                    Vector3.Dot(primaryCamera.transform.forward, dirToTarget) < 0.25f);
                //currentTargetIndicator.gameObject.SetActive()
                currentTargetIndicator.LookAt(Target.position);
            }
            #endregion

            #region Text
            if (targetInfoText != null)
            {
                string enemyTarget = Target.Target == null ? "None" :
                    Target == GameManager.Player ? "You" :
                    Target.Target.Transform.name.Replace("(Clone)", "");
                targetInfoText.text = $"{Target.name.Replace("(Clone)", "")}: {distance.ConvertToDistance()}\nTarget: {enemyTarget}";
                if (Target.TryGetHP(out var hp, true))
                {
                    targetInfoText.text += $"\nHull: {hp * 100:0}%";
                }
            }
            #endregion
        }
        #endregion

        #endregion
    }
}