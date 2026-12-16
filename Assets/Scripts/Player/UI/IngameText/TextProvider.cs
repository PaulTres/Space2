using UnityEngine;
namespace Player.UI
{
    public abstract class TextProvider : ScriptableObject
    {
        public abstract string Text { get; }
    }
}
