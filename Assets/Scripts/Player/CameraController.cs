using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class CameraController : MonoBehaviour
{
    [Header("Component")]
    [SerializeField] private CinemachineCamera cmCamera;

    [SerializeField] private CinemachineBasicMultiChannelPerlin cmNoise;
    [SerializeField] private CinemachinePanTilt   cmAxis;
    [SerializeField] private InputActionReference mouseLookAction;

    [SerializeField] private Camera mainCamera;

    [SerializeField] private float defaultFov              = 60f;
    [SerializeField] private float defaultMouseSensitivity = 1f;
    [SerializeField] private bool stopShakeOnStart;
    
    [SerializeField] private bool lockCameraOnStart;

    public float Fov
    {
        get => cmCamera.Lens.FieldOfView;
        set
        {
            if (cmCamera == null)
            {
                Debug.LogWarning("CinemachineCamera component is not assigned.");
                return;
            }
            cmCamera.Lens.FieldOfView = Mathf.Clamp(value, -90f, 90f);
        }
    }

    private float _mouseSensitivity = 1f;

    public float MouseSensitivity
    {
        get => _mouseSensitivity;
        set => _mouseSensitivity = Mathf.Clamp(value, 0.1f, 5f);
    }
    
    private Vector2 _cameraAxis;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        if (cmCamera == null || cmAxis == null)
            return;
        
        Fov              = defaultFov;
        MouseSensitivity = defaultMouseSensitivity;
        
        if (stopShakeOnStart)
            ResetCameraShake();
        
        if (lockCameraOnStart)
            LockCamera(true);
    }

    public void LockCamera(bool lockCam, bool withCursor = true)
    {
        if (cmAxis == null)
        {
            Debug.LogWarning("CinemachinePanTilt component is not assigned.");
            return;
        }
        
        if (lockCam)
        {
            _cameraAxis.x    = cmAxis.PanAxis.Value;
            _cameraAxis.y    = cmAxis.TiltAxis.Value;

            cmAxis.enabled   = false;
            if (withCursor)
            {
                CursorLockManager.SetCursorLock(true);
            }
        }
        else
        {
            cmAxis.PanAxis.Value  = _cameraAxis.x;
            cmAxis.TiltAxis.Value = _cameraAxis.y;
            cmAxis.enabled        = true;
            
            if (withCursor)
            {
                CursorLockManager.SetCursorLock(false);
            }
        }
    }
    
    public void ResetCameraShake()
    {
        if (cmNoise == null) return;

        cmNoise.AmplitudeGain = 1f;
        cmNoise.FrequencyGain = 1f;
    }
}