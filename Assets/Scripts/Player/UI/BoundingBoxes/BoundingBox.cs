using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utilities;

namespace Player.UI.BoundingBoxes
{
    public class BoundingBox : ImprovedMonoBehaviour
    {
        protected RectTransform rectTransform;
        public RectTransform RectTransform
        {
            get
            {
                if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
                return rectTransform;
            }
        }
        [field: SerializeField] public Image BBox { get; protected set; }
        [field: SerializeField] public Image SelectionIcon { get; protected set; }
        [field: SerializeField] public TextMeshProUGUI DistanceText { get; protected set; }
        [field: SerializeField] public TextMeshProUGUI PriorityText { get; protected set; }
        public bool Hidden => !BBox.gameObject.activeSelf;

        /// <summary>
        /// Activates the main bounding box object - the child of this object.
        /// </summary>
        public void Show()
        {
            //BBox.color = new Color(1, 1, 1, 0);
            BBox.gameObject.SetActive(true);
            //SelectionIcon.enabled = true;
            // DistanceText.enabled = true;
        }

        /// <summary>
        /// Deactivates the main bounding box object - the child of this object.
        /// </summary>
        public void Hide()
        {
            //BBox.enabled = false;
            //SelectionIcon.enabled = false;
            //DistanceText.enabled = false;
            BBox.gameObject.SetActive(false);
        }
    }
}