using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Component")]
    [SerializeField] private PlayerInventory inventory;

    [SerializeField] private PlayerMouvement    mouvement;
    [SerializeField] private CinemachinePanTilt cmAxis;

    [SerializeField] private Transform        Camera;
    [SerializeField] private CameraController cameraController;

    [SerializeField] private GameboySelection gameboySelection;
    [SerializeField] private LayerMask        InteractableLayerMask;

    [Header("Interaction Property")]
    [SerializeField] private float InteractionMaxDistance;

    [SerializeField] private float   InteractionRaduis;
    [SerializeField] private KeyCode InteractionKeyCode;

    public bool canInteract = true;

    public bool canDetectInteraction = true;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI interactionText;

    [SerializeField] private TextMeshProUGUI interactionTextShadow;
    [SerializeField] private CanvasGroup     InteractionBox;


    private void CheckForInteraction()
    {
        var interaction = new Interaction
            { InteractionName = "Null", InteractionPriority = -1, NeededItem = "" };
        Interactable interactable = null;

        var ray = new Ray(Camera.position, Camera.forward);
        if (Physics.SphereCast(ray, InteractionRaduis, out var info, InteractionMaxDistance,
                               InteractableLayerMask.value))
        {
            if (info.collider.gameObject.TryGetComponent(out Interactable inter))
            {
                inter.GetInteraction(inventory.Items[inventory.ItemIndex].Name, out interaction);
                interactable = inter;
            }
        }

        if (canInteract && interaction.InteractionPriority != -1 && interactable != null)
        {
            InteractionBox.alpha       = Mathf.Lerp(InteractionBox.alpha, 1, Time.deltaTime * 4f);
            interactionText.text       = "Presser [E] pour " + interaction.InteractionName;
            interactionTextShadow.text = "Presser [E] pour " + interaction.InteractionName;

            if (!canDetectInteraction || !Input.GetKeyUp(InteractionKeyCode)) return;

            interactable.Interact(interaction, this);
            canDetectInteraction = false;
            Invoke(nameof(ResetDetection), 1f);
        }
        else
        {
            InteractionBox.alpha = Mathf.Lerp(InteractionBox.alpha, 0, Time.deltaTime * 15f);
        }
    }

    private void ResetDetection()
    {
        canDetectInteraction = true;
    }

    public void DisableComponents(bool move, bool interaction, bool cameraFix)
    {
        if (gameboySelection != null) gameboySelection.enabled = false;
        if (move)
        {
            mouvement.enabled = false;
            cameraController.ResetCameraShake();
        }

        if (interaction)
            canInteract = false;

        if (!cameraFix) return;

        cameraController.LockCamera(true, false);
    }

    public void EnableComponents(bool move, bool interaction, bool cameraFix)
    {
        if (gameboySelection != null) gameboySelection.enabled = true;
        if (move)
            mouvement.enabled = true;

        if (interaction)
            canInteract = true;

        if (!cameraFix) return;

        cameraController.LockCamera(false, false);
    }

    private void Update()
    {
        CheckForInteraction();
    }
}