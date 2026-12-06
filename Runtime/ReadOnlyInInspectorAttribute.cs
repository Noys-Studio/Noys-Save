using UnityEngine;

namespace Noys.Save
{
    /// <summary>
    /// Shows a field greyed out in the Inspector, so it can be seen but not edited by hand.
    /// Drawn by ReadOnlyInInspectorDrawer (Editor folder).
    /// Not called "ReadOnly" on purpose, so it doesn't clash with other packages' ReadOnly attributes.
    /// </summary>
    public class ReadOnlyInInspectorAttribute : PropertyAttribute { }
}
