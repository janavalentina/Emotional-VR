using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class NoVRFallback : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // Check if VR devices are present 
        if (!XRSettings.isDeviceActive)
        {
            // Change render mode to screen space overlay
            GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        }
    }
}
