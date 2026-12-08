using UnityEngine;
using UnityEngine.UIElements;

namespace HaulHop.UI
{
    /// <summary>Builds the element for one <see cref="PromptIcon"/>: its picture, or the blank key with the control's name on it.</summary>
    internal static class PromptIconView
    {
        /// <param name="iconClass">USS class of the picture (its size and margin).</param>
        /// <param name="capClass">Extra class when there is no picture and the blank key is drawn.</param>
        /// <param name="capTextClass">USS class of the name on the blank key.</param>
        public static VisualElement Create(PromptIcon icon, Sprite blankKey, string iconClass, string capClass, string capTextClass)
        {
            if (icon.Sprite != null)
            {
                var image = new Image { sprite = icon.Sprite, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
                image.AddToClassList(iconClass);
                return image;
            }

            // No picture for this control: the blank key with its name on it.
            var cap = new Image { sprite = blankKey, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            cap.AddToClassList(iconClass);
            cap.AddToClassList(capClass);
            var text = new Label(icon.Text) { pickingMode = PickingMode.Ignore };
            text.AddToClassList(capTextClass);
            cap.Add(text);
            return cap;
        }
    }
}
