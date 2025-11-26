using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Management;

public class NoVRFallback : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var xrManager = XRGeneralSettings.Instance?.Manager;
        // Check if VR devices are present 
        if (xrManager == null || xrManager.activeLoader == null)
        {
            // Change render mode to screen space overlay
            GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        }
    }
}
