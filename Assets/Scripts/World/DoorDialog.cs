using UnityEngine;

public class DoorDialog : CharacterController
{
    public override void Interact(Interaction interaction, PlayerInteraction playerInteraction)
    {
        GetComponent<AudioSource>().Play();

        base.Interact(interaction, playerInteraction);
    }
}
