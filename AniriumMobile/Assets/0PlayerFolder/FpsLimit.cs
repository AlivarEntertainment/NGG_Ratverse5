using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FpsLimit : MonoBehaviour
{
    public int targetFPS = 60;

    void Awake()
    {
        // 1. Disable VSync (VSync overrides targetFrameRate)
        QualitySettings.vSyncCount = 0;

        // 2. Set the target frame rate
        Application.targetFrameRate = targetFPS;
    }
}
