using UnityEngine;

namespace KayipAdaKasifleri
{
    /// <summary>Applies conservative defaults for a smooth mobile prototype.</summary>
    public class MobileGameSettings : MonoBehaviour
    {
        [SerializeField, Range(30, 120)] private int targetFrameRate = 60;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFrameRate;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}
