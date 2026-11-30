using System.Collections.Generic;
using UnityEngine;
namespace Player
{
    [CreateAssetMenu(menuName = "UI/Rectangle", fileName = "Rectangle")]
    public class RectangleBoundingBox : BoundingBoxType
    {
        [Tooltip("Padding around the bounding box of the object.")]
        [SerializeField] protected float boxPadding = 1;

        public override void InitializeBoundingBox(List<LineRenderer> lineRenderers)
        {
            if (lineRenderers[0].positionCount != 5) lineRenderers[0].positionCount = 5;
        }

        public override void UpdateBoundingBox(Transform lineRendererParent, Transform viewer, Renderer objectRenderer, List<LineRenderer> lineRenderers)
        {
            var lineRenderer = lineRenderers[0];

            var topLeft = objectRenderer.bounds.ClosestPoint(objectRenderer.bounds.center - lineRendererParent.right + lineRendererParent.up);
            var topRight = objectRenderer.bounds.ClosestPoint(objectRenderer.bounds.center + lineRendererParent.right + lineRendererParent.up);
            var bottomLeft = objectRenderer.bounds.ClosestPoint(objectRenderer.bounds.center - lineRendererParent.right - lineRendererParent.up);
            var bottomRight = objectRenderer.bounds.ClosestPoint(objectRenderer.bounds.center + lineRendererParent.right - lineRendererParent.up);
            topLeft += boxPadding * (topLeft - objectRenderer.bounds.center);
            topRight += boxPadding * (topRight - objectRenderer.bounds.center);
            bottomLeft += boxPadding * (bottomLeft - objectRenderer.bounds.center);
            bottomRight += boxPadding * (bottomRight - objectRenderer.bounds.center);

            lineRenderer.SetPosition(0, topLeft);
            lineRenderer.SetPosition(1, topRight);
            lineRenderer.SetPosition(2, bottomRight);
            lineRenderer.SetPosition(3, bottomLeft);
            lineRenderer.SetPosition(4, topLeft);
        }
    }
}