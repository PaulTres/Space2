using System.Collections.Generic;
using UnityEngine;
using Utilities;
namespace Player
{
    public class BoundingBoxDrawer : ImprovedMonoBehaviour, IRegisterableComponent
    {
        public Transform Viewer => GameManager.PlayerCamera != null ? GameManager.PlayerCamera.transform : null;
        [SerializeField] protected Renderer objectRenderer;
        [SerializeField] protected List<LineRenderer> lineRenderers = new(), selectionLineRenderers = new();
        [SerializeField] protected BoundingBoxType regularBox, selectionBox;
        [SerializeField] protected bool selected;
        public bool Selected
        {
            get => selected;
            set
            {
                if (selected != value)
                {
                    selected = value;
                    if (!selected) selectionBox.ClearBoundingBox(selectionLineRenderers);
                    else selectionBox.InitializeBoundingBox(selectionLineRenderers);
                }
            }
        }
        [SerializeField] protected EntityBase entity;

        protected void OnValidate()
        {
            if (entity == null) entity = GetComponentInParent<EntityBase>();
            if (!lineRenderers.IsEmpty())
            {
                foreach (var l in lineRenderers) l.positionCount = 0;
            }
            if (!selectionLineRenderers.IsEmpty())
            {
                foreach (var l in selectionLineRenderers) l.positionCount = 0;
            }
        }

        protected void OnEnable()
        {
            Selected = false;
            if (objectRenderer == null || lineRenderers.IsEmpty()) return;
            regularBox.InitializeBoundingBox(lineRenderers);
            ComponentRegister<BoundingBoxDrawer>.Register(entity.Transform, this);
            GlobalUpdater.RegisterUpdate(PerformUpdate);
        }

        protected void OnDisable()
        {
            GlobalUpdater.DeregisterUpdate(PerformUpdate);
            ComponentRegister<BoundingBoxDrawer>.Unregister(entity.Transform);
        }

        /// <summary>
        /// Rotates the transform to have look rotation parallel to viewer look rotation.
        /// Calls UpdateBoundingBox on the regular box.
        /// Calls UpdateBoundingBox on the selection box if the selection flag is true.
        /// </summary>
        /// <param name="_"></param>
        protected void PerformUpdate(float _)
        {
            if (objectRenderer == null || lineRenderers.IsEmpty() || Viewer == null) return;
            Transform.rotation = Quaternion.LookRotation(-Viewer.forward, Transform.up);
            regularBox.UpdateBoundingBox(Transform, Viewer, objectRenderer, lineRenderers);
            if (selected) selectionBox.UpdateBoundingBox(Transform, Viewer, objectRenderer, selectionLineRenderers);
        }
    }
}