using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsHandler : MonoBehaviour
{
    public Toggle vSyncToggle;
    public TMP_Text limitFPSText;

    public int maxFPS = 200;
    private int currentVSync;
    private int currentFPS;

    private void Awake()
    {
        if (!PlayerPrefs.HasKey("VSync")) PlayerPrefs.SetInt("VSync", 0);
        if (!PlayerPrefs.HasKey("FPS Limit")) PlayerPrefs.SetInt("FPS Limit", -1);
        
        currentFPS = PlayerPrefs.GetInt("FPS Limit");
        currentVSync = PlayerPrefs.GetInt("VSync");

        QualitySettings.vSyncCount = currentVSync;
        Application.targetFrameRate = currentFPS;
        
        if (vSyncToggle != null)
        {
            if (currentVSync == 0) vSyncToggle.isOn = false;
            else vSyncToggle.isOn = true;
        }

        if (limitFPSText != null)
        {
            if (currentFPS == -1) limitFPSText.text = $"Limit FPS: Unlimited";
            else limitFPSText.text = $"Limit FPS: {currentFPS}";
        }
    }

    public void SetVSyncMode(bool isOn)
    {
        if (isOn)
        {
            QualitySettings.vSyncCount = 1;
            PlayerPrefs.SetInt("VSync", 1);
        }
        else
        {
            QualitySettings.vSyncCount = 0;
            PlayerPrefs.SetInt("VSync", 0);
        }
    }

    public void SetFPS(float value)
    {
        int fps = (int)(maxFPS * value);
        
        if (fps == 0)
        {
            fps = -1;
            Application.targetFrameRate = fps;
            PlayerPrefs.SetInt("FPS Limit", fps);
            if (limitFPSText != null) limitFPSText.text = $"Limit FPS: Unlimited";
            return;
        }
        
        if (fps < 30)  fps = 30;
        Application.targetFrameRate = fps;
        PlayerPrefs.SetInt("FPS Limit", fps);
        if (limitFPSText != null) limitFPSText.text = $"Limit FPS: {fps}";
    }
}
