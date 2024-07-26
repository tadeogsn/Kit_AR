using UnityEngine;
using Vuforia;

public class CameraFocus : MonoBehaviour
{

    private VuforiaARController vuforiaController;

    void Start()
    {
        vuforiaController = VuforiaARController.Instance;

        if (vuforiaController != null)
        {
            vuforiaController.RegisterVuforiaStartedCallback(OnVuforiaStarted);
            vuforiaController.RegisterOnPauseCallback(OnPaused);
        }
    }

    private void OnVuforiaStarted()
    {
        SetCameraFocusMode();
    }

    private void OnPaused(bool paused)
    {
        if (!paused) // Resume
        {
            SetCameraFocusMode();
        }
    }

    private void SetCameraFocusMode()
    {
        if (CameraDevice.Instance.SetFocusMode(CameraDevice.FocusMode.FOCUS_MODE_CONTINUOUSAUTO))
        {
            Debug.Log("Enfoque continuo automático establecido correctamente.");
        }
        else
        {
            Debug.LogWarning("El enfoque continuo automático no está soportado en este dispositivo.");
        }
    }
}
