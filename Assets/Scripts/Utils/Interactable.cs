using System;
using UnityEngine;

[Serializable]
public class Interaction
{
    public string InteractionName;
    public int    InteractionPriority;
    public string NeededItem;
    public bool   StopCamera;
    public bool   StopMouvement;
    public bool   StopInteraction;
}

public class Interactable : MonoBehaviour
{
    [Header("Interactable")]
    public string Name;

    public Interaction[] interactions;

    public void GetInteraction(string holdedItemName, out Interaction final)
    {
        var finalInteraction = new Interaction { InteractionName = "Null", InteractionPriority = -1, NeededItem = "" };
        foreach (var interaction in interactions)
        {
            if (interaction.NeededItem != holdedItemName && interaction.NeededItem != "Any") continue;

            if (interaction.InteractionPriority > finalInteraction.InteractionPriority)
            {
                finalInteraction = interaction;
            }
        }

        final = finalInteraction;
    }

    public virtual void Interact(Interaction interaction, PlayerInteraction playerInteraction)
    {
        print(interaction.InteractionName + " with " + interaction.NeededItem);
        playerInteraction.DisableComponents(interaction.StopMouvement, interaction.StopInteraction,
                                            interaction.StopCamera);
    }


    protected virtual void StopInteract(Interaction interaction, PlayerInteraction playerInteraction)
    {
        playerInteraction.EnableComponents(interaction.StopMouvement, interaction.StopInteraction,
                                           interaction.StopCamera);
    }
}