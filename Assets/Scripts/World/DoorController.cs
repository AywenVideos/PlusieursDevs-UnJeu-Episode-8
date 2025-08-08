using System.Collections;
using UnityEngine;

public class DoorController : Interactable
{
    private Animator _animator;
    private bool     _canUse = true;
    private bool     _isOpen;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public override void Interact(Interaction interaction, PlayerInteraction playerInteraction)
    {
        if (!_canUse) return;

        base.Interact(interaction, playerInteraction);

        _isOpen = !_isOpen;
        _canUse = false;
        StartCoroutine(ResetUsage(interaction, playerInteraction));
    }

    private void Update()
    {
        _animator.SetBool("IsOpen", _isOpen);
    }

    private IEnumerator ResetUsage(Interaction interaction, PlayerInteraction playerInteraction)
    {
        yield return new WaitForSeconds(0.5f);
        _canUse = true;
        StopInteract(interaction, playerInteraction);
    }
}