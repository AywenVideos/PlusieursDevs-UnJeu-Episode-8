using System.Collections.Generic;
using UnityEngine;

public class CharacterController : Interactable
{
    [Header("Dialogue")]
    [SerializeField] private DialogueSystem dialogueSystem;

    [SerializeField] private List<DialogueObject> PossiblesDialogues = new();

    private                  Animator _animator;
    [SerializeField] private string   AnimationDefaultName;

    // int dialogueIndex;
    private bool InDialogue;

    private                  Interaction       _dialogueInteraction;
    private                  PlayerInteraction _playerInteraction;
    private                  Quaternion        _defaultRot;
    [SerializeField] private bool              playanim = true;

    [Header("Dog properties")]
    [SerializeField] private bool isDog;

    private void Awake()
    {
        _defaultRot = transform.rotation;
        // dialogueIndex = 0;
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (AnimationDefaultName != null && playanim)
        {
            _animator.SetBool(AnimationDefaultName, true);
        }
    }

    private List<DialogueObject> SelectDialogue()
    {
        var dialogueObjects = new List<DialogueObject>();
        if (GameManager.Singleton.GameboyState == EGameboyState.NoBattery)
        {
            dialogueObjects =
                PossiblesDialogues.FindAll(dialog => dialog.DialogueCondition == EDialogueCondition.BatterieFaible);
        }

        if (dialogueObjects.Count > 0)
        {
            return dialogueObjects;
        }

        switch (GameManager.Singleton.GameState)
        {
            case EGameState.RienEstArrive:
                return PossiblesDialogues.FindAll(
                    dialog => dialog.DialogueCondition == EDialogueCondition.RienEstArrive);
            case EGameState.MortDesAdultes:
                return PossiblesDialogues.FindAll(
                    dialog => dialog.DialogueCondition == EDialogueCondition.MortDesAdultes);
            default:
                Debug.Log("okokokok?.?");
                return dialogueObjects;
        }
    }

    public override void Interact(Interaction interaction, PlayerInteraction playerInteraction)
    {
        Debug.Log("Interact");
        var dialogues = SelectDialogue();
        Debug.Log(dialogues.Count);
        var indexDialog = Random.Range(0, dialogues.Count - 1);
        if (indexDialog < 0 || indexDialog >= dialogues.Count)
        {
            Debug.LogWarning("Index out of range for dialogues list.");
            return;
        }

        base.Interact(interaction, playerInteraction);
        dialogueSystem.PlayDialogue(dialogues[indexDialog], out InDialogue);

        // if(InDialogue) dialogueIndex++;
        _dialogueInteraction = interaction;

        if (isDog) BarkSound();

        if (playanim)
        {
            _animator.SetBool("IsTalking", true);
        }

        this._playerInteraction = playerInteraction;
    }

    private void Update()
    {
        if (InDialogue && !dialogueSystem.isPlayingDialogue)
        {
            if (playanim)
            {
                _animator.SetBool("IsTalking", false);

                _animator.SetBool(AnimationDefaultName, true);
            }

            InDialogue = false;
            StopInteract(_dialogueInteraction, _playerInteraction);
        }

        if (InDialogue)
        {
            if (_playerInteraction == null || !playanim) return;

            var targetRot = Quaternion.LookRotation(_playerInteraction.transform.position - transform.position);
            targetRot.eulerAngles.Set(transform.rotation.eulerAngles.x, targetRot.eulerAngles.y,
                                      transform.rotation.eulerAngles.z);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, 8 * Time.deltaTime);
        }
        else if (playanim)
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, _defaultRot, 8 * Time.deltaTime);
        }

        // dialogueIndex = Mathf.Clamp(dialogueIndex,0, PossiblesDialogues.Length - 1);
    }

    protected override void StopInteract(Interaction interaction, PlayerInteraction playerInteraction)
    {
        base.StopInteract(interaction, playerInteraction);
    }

    // Fonction spécifique à Toula
    public void BarkSound()
    {
        GetComponent<AudioSource>().Play();
    }
}