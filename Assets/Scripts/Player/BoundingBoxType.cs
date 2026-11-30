using System.Collections.Generic;
using UnityEngine;
namespace Player
{
    public abstract class BoundingBoxType : ScriptableObject
    {
        /// <summary>
        /// Update the bounding box. Should be called every frame.
        /// </summary>
        public abstract void UpdateBoundingBox(Transform transform, Transform viewer, Renderer objectRenderer, List<LineRenderer> lineRenderer);

        /// <summary>
        /// Clears all line renderer positions. Use if the bounding box is no longer needed.
        /// </summary>
        /// <param name="lineRenderers"></param>
        public void ClearBoundingBox(List<LineRenderer> lineRenderers)
        {
            for (int i = 0; i < lineRenderers.Count; i++)
            {
                lineRenderers[i].positionCount = 0;
            }
        }

        /// <summary>
        /// Initialize bounding box. Use once before using it, and call again after calling ClearBoundingBox.
        /// </summary>
        /// <param name="lineRenderers"></param>
        public abstract void InitializeBoundingBox(List<LineRenderer> lineRenderers);
    }
}