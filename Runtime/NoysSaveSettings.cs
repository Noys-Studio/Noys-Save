using UnityEngine;

namespace Noys.Save
{
    [CreateAssetMenu(fileName = "NoysSaveSettings", menuName = "NoysSave/NoysSaveSettings")]
    public class NoysSaveSettings : ScriptableObject
    {
        [Tooltip("Compress save files in release builds, so they are smaller and not readable in a text editor. " +
            "The editor and development builds always write plain JSON, for easy debugging. " +
            "This is obfuscation, not security.")]
        public bool CompressInReleaseBuilds = true;
    }
}
