using UnityEngine;

namespace IfOnly.Core
{
    public class RuntimeAppSettings : MonoBehaviour
    {
        [SerializeField] private int targetFrameRate = 30;
        [SerializeField] private bool preventScreenSleep = true;
        [SerializeField] private bool flipPortraitForSimulator;

        private void Awake()
        {
            Screen.orientation = flipPortraitForSimulator ? ScreenOrientation.PortraitUpsideDown : ScreenOrientation.Portrait;
            Application.targetFrameRate = targetFrameRate;
            QualitySettings.vSyncCount = 0;

            if (preventScreenSleep)
            {
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
            }
        }
    }
}
