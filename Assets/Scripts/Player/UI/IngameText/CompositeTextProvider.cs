using UnityEngine;
namespace Player.UI
{
    [CreateAssetMenu(fileName = "CompositeText", menuName = "ScriptableObjects/CompositeTextProvider")]
    public class CompositeTextProvider : TextProvider
    {
        [SerializeField] protected TextProvider[] textProviders;
        public override string Text
        {
            get
            {
                string text = "";
                foreach (var provider in textProviders)
                {
                    text += provider.Text + " ";
                }
                return text.Trim();
            }
        }
    }
}
