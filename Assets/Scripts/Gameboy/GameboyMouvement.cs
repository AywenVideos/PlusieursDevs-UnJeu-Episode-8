using UnityEngine;

public class GameboyMouvement : MonoBehaviour
{
    [Header("Componants")]
    [SerializeField] private Transform gameboyIdleTransform;

    [SerializeField] private Transform gameboyFocusTransform;
    [SerializeField] private Transform Player;

    [SerializeField] private CameraController cameraController;

    [Header("Settings")]
    [SerializeField] private KeyCode FocusKey;

    [SerializeField] private float IdlePositionSpeed,  IdleRotationSpeed;
    [SerializeField] private float FocusPositionSpeed, FocusRotationSpeed;

    private bool _isFocusing;


    private void GetInputs()
    {
        if (!Input.GetKeyDown(FocusKey)) return;

        _isFocusing = !_isFocusing;

        if (!_isFocusing) return;

        cameraController.ResetCameraShake();
    }

    private void Update()
    {
        var posSpeed = _isFocusing ? FocusPositionSpeed : IdlePositionSpeed;
        var tFollow  = _isFocusing ? gameboyFocusTransform : gameboyIdleTransform;
        var localPos = Player.InverseTransformPoint(tFollow.position);

        transform.position = Player.position +
                             Vector3.Lerp(transform.position - Player.position, localPos, posSpeed * Time.deltaTime);
    }

    private void LateUpdate()
    {
        GetInputs();

        var rotSpeed = _isFocusing ? FocusRotationSpeed : IdleRotationSpeed;
        var tFollow  = _isFocusing ? gameboyFocusTransform : gameboyIdleTransform;
        transform.rotation = Quaternion.Lerp(transform.rotation, tFollow.rotation, rotSpeed * Time.deltaTime);
    }
}