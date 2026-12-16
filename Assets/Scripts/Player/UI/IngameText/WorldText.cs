using TMPro;
using UnityEngine;
namespace Player.UI
{
    public class WorldText : MonoBehaviour
    {
        protected TextMeshProUGUI textComponent;
        public TextMeshProUGUI TextComponent
        {
            get
            {
                if (textComponent == null) textComponent = GetComponentInChildren<TextMeshProUGUI>(true);
                return textComponent;
            }
        }
        [SerializeField] protected TextProvider textProvider;

        protected void OnValidate()
        {
            if (textProvider != null) TextComponent.text = textProvider.Text;
        }

        protected void OnEnable()
        {
            TextComponent.text = textProvider.Text;
        }
    }
}
