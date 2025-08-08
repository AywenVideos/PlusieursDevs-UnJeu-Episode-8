using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

public class CameraInputAxis : InputAxisControllerBase<CameraInputAxis.CameraInputReader>
{
    private void Update()
    {
        if (Application.isPlaying)
            UpdateControllers();
    }

    [Serializable]
    public class CameraInputReader : IInputAxisReader
    {
        [Header("Component")]
        [SerializeField] private CameraController cameraController;

        [SerializeField] private InputActionReference mouseLookAction;

        public float GetValue(Object context, IInputAxisOwner.AxisDescriptor.Hints hint)
        {
            if (mouseLookAction == null)
            {
                Debug.LogError("Mouse Look Action is not assigned");
                return 0f;
            }

            var mouseDelta  = mouseLookAction.action.ReadValue<Vector2>();
            var sensitivity = cameraController.MouseSensitivity;

            return hint switch
            {
                IInputAxisOwner.AxisDescriptor.Hints.X => mouseDelta.x  * sensitivity,
                IInputAxisOwner.AxisDescriptor.Hints.Y => -mouseDelta.y * sensitivity,
                _                                      => 0f
            };
        }
    }
}