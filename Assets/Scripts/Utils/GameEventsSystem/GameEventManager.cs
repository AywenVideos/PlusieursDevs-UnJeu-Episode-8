using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class GameEventManager : MonoBehaviour
{
    //MONO BEHAVIOUR
    //PERMET DE TRIGGER LES EVENTS QUI LUI SONT LIEE
    //remplace MonoBehavioru par GameEventManager puis ajoute les fonctions Start (ou base start si deja present)
    // et la fonction InitEnvets dans laquelle tu ajoutes dans la Dict Events le GameEvent et l'action à faire
    // un exemple dans GameBoyBattery.cs


    protected readonly Dictionary<GameEvent, Action<GameEventParam>> Events = new();


    protected abstract void InitEvents();

    protected virtual void Start()
    {
        InitEvents();
        foreach (var value in Events)
        {
            value.Key.AddListener(this);
        }
    }

    private void OnDisable()
    {
        foreach (var value in Events)
        {
            value.Key.RemoveListener(this);
        }
    }

    public void Trigger(GameEvent gameEvent, GameEventParam param)
    {
        Events[gameEvent].Invoke(param);
    }
}