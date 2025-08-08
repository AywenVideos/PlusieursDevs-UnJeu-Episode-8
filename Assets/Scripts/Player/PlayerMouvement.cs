using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public enum MouvementState
{
    Idle,
    Crouch,
    Walk,
    Sprint
}

public class PlayerMouvement : MonoBehaviour
{
    [Header("Control")]
    [SerializeField] private KeyCode SprintKey;

    [SerializeField] private KeyCode CrouchKey;
    [SerializeField] private KeyCode JumpKey;

    private float _horizontalInput;
    private float _verticalInput;

    [Header("Speed")]
    [SerializeField] public float WalkSpeed;

    [SerializeField] public  float SprintSpeed;
    [SerializeField] public  float CrouchSpeed;
    [SerializeField] private float JumpForce         = 5f;
    [SerializeField] private float GravityMultiplier = 2f;

    [HideInInspector] public MouvementState state;

    [Header("Crouch settings")]
    [SerializeField] private float DefaultHeigth;

    [SerializeField] private float crouchHeight;
    [SerializeField] private float heightTransitionSpeed;

    private float _targetHeight;

    [Header("Head bob settings")]
    [SerializeField] private CinemachineBasicMultiChannelPerlin CamNoise;

    [SerializeField] private float IdleCamAmplitude,
                                   IdleCamFrequency,
                                   WalkCamAmplitude,
                                   WalkCamFrequency,
                                   SprintCamAmplitude,
                                   SprintCamFrequency,
                                   CrouchCamAmplitude,
                                   CrouchCamFrequency;

    [Header("Components")]
    [SerializeField] private LayerMask ground;

    [SerializeField] private Transform mainCamera;
    [SerializeField] private Transform playerOrientation;

    private Rigidbody _rb;

    [Header("FootStep")]
    [SerializeField] private FootStepAudioController footstep;

    [SerializeField] private float TimeBetweenStepWalk, TimeBetweenStepSprint, TimeBetweenStepCrouch;
    [SerializeField] private float PitchMulStepWalk,    PitchMulStepSprint,    PitchMulStepCrouch;

    [Header("Alien Scream")]
    [SerializeField] private AlienController alienObject;

    [SerializeField] private Transform spawnPoint;

    [Header("Teleport")]
    [SerializeField] private Transform teleportTarget;

    [Header("Hands Effect (Script Ref)")]
    [SerializeField] private HandsEffect handsEffect;

    private float _moveSpeed;
    private float _lastJumpTime = -10f;

    [SerializeField] private float jumpCooldown = 0.8f;

    private bool _isFrozen;

    private void Awake()
    {
        _rb        = GetComponent<Rigidbody>();
        _moveSpeed = WalkSpeed;
    }

    private void GetInputs()
    {
        _horizontalInput = Input.GetAxisRaw("Horizontal");
        _verticalInput   = Input.GetAxisRaw("Vertical");
    }

    private void UpdateState()
    {
        if (_rb.linearVelocity.magnitude > 0.5f)
        {
            if (Input.GetKey(CrouchKey))
                state = MouvementState.Crouch;
            else if (Input.GetKey(SprintKey))
                state = MouvementState.Sprint;
            else
                state = MouvementState.Walk;
        }
        else
        {
            state = MouvementState.Idle;
        }

        if (Input.GetKey(CrouchKey))
        {
            _moveSpeed    = CrouchSpeed;
            _targetHeight = crouchHeight;
        }
        else
        {
            _targetHeight = DefaultHeigth;

            _moveSpeed = Input.GetKey(SprintKey) ? SprintSpeed : WalkSpeed;

            if (!Input.GetKeyDown(JumpKey) || !(Time.time - _lastJumpTime >= jumpCooldown)) return;
            _rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            _lastJumpTime = Time.time;
        }
    }

    private void RotatePlayer()
    {
        playerOrientation.rotation = Quaternion.Euler(playerOrientation.rotation.x,
                                                      mainCamera.transform.rotation.eulerAngles.y,
                                                      playerOrientation.rotation.z);
    }

    private void ChangePlayerHeight()
    {
        var targetSize = new Vector3(transform.localScale.x, _targetHeight, transform.localScale.z);
        transform.localScale =
            Vector3.Lerp(transform.localScale, targetSize, (heightTransitionSpeed * Time.deltaTime) / 10);
    }

    private void CameraHeadBob()
    {
        var amplitude = IdleCamAmplitude;
        var frequency = IdleCamFrequency;
        switch (state)
        {
            case MouvementState.Crouch:
                amplitude = CrouchCamAmplitude;
                frequency = CrouchCamFrequency;
                break;
            case MouvementState.Sprint:
                amplitude = SprintCamAmplitude;
                frequency = SprintCamFrequency;
                break;
            case MouvementState.Walk:
                amplitude = WalkCamAmplitude;
                frequency = WalkCamFrequency;
                break;
        }

        CamNoise.AmplitudeGain = Mathf.Lerp(CamNoise.AmplitudeGain, amplitude, 2 * Time.deltaTime);
        CamNoise.FrequencyGain = Mathf.Lerp(CamNoise.FrequencyGain, frequency, 2 * Time.deltaTime);
    }

    private void PlayFootStep()
    {
        if (!Physics.Raycast(transform.position, Vector3.down, out var info, 3, ground.value)) return;

        var pitchMul  = 0.8f;
        var resetTime = 0.2f;
        switch (state)
        {
            case MouvementState.Crouch:
                pitchMul  = PitchMulStepCrouch;
                resetTime = TimeBetweenStepCrouch;
                break;
            case MouvementState.Sprint:
                pitchMul  = PitchMulStepSprint;
                resetTime = TimeBetweenStepSprint;
                break;
            case MouvementState.Walk:
                pitchMul  = PitchMulStepWalk;
                resetTime = TimeBetweenStepWalk;
                break;
        }

        if (new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.z).magnitude > 0.5f)
            footstep.PlayFootStepSound(info.collider.tag, pitchMul, resetTime);
    }

    private void Move()
    {
        var horizontalForce = playerOrientation.right   * _horizontalInput;
        var verticalForce   = playerOrientation.forward * _verticalInput;

        _rb.AddForce((horizontalForce + verticalForce).normalized * _moveSpeed, ForceMode.Force);
    }

    private void Update()
    {
        RotatePlayer();
        GetInputs();

        if (!_isFrozen)
        {
            UpdateState();
            ChangePlayerHeight();
            CameraHeadBob();
            PlayFootStep();

            if (_rb.linearVelocity.y < 0)
            {
                _rb.AddForce(Vector3.down * GravityMultiplier, ForceMode.Acceleration);
            }
        }
    
        // Autobus interact
        if (Input.GetKeyDown(KeyCode.E))
        {
            var ray = new Ray(mainCamera.position, mainCamera.forward);
            if (Physics.Raycast(ray, out var hit, 3f))
            {
                if (hit.collider.CompareTag("Interactable"))
                {
                    alienObject.Scream(spawnPoint.position, spawnPoint.rotation);
                    StartCoroutine(TeleportWithEffect());
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            _isFrozen = false;
        }
    }

    private IEnumerator TeleportWithEffect()
    {
        _isFrozen = true;

        if (handsEffect != null)
            handsEffect.ShowHands(3f); // fade-in 3s → noir 1s → fade-out 3s

        yield return new WaitForSeconds(4f); // Juste quand le fond noir est à fond

        transform.position = teleportTarget.position;

        yield return new WaitForSeconds(3f); // Attendre que le fade-out se termine

        _isFrozen = false;
    }

    private void FixedUpdate()
    {
        Move();
    }
}