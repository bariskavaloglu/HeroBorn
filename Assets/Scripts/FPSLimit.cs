using UnityEngine;

public class FPSLimit : MonoBehaviour
{
    private void Awake()
    {
        Application.targetFrameRate = 240;
        QualitySettings.vSyncCount = 0;
    }
}