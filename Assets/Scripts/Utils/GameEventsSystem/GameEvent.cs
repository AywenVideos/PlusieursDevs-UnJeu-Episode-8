using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameEvent", menuName = "GameEvent", order = 0)]
public class GameEvent : ScriptableObject
{
    //SCRIPTABLE OBJECTS 
    // CREE UN DANS LE PROJECT FOLDER SCRIPTABLE OBJECTS, ET GLISSE LE DANS LE SCRIPT QUI L'ECOUTE ET L'INVOQUE

    public List<GameEventManager> Managers = new();

    public void Invoke(GameEventParam param)
    {
        foreach (var manager in Managers)
        {
            manager.Trigger(this, param);
        }
    }

    public void AddListener(GameEventManager manager)
    {
        Managers.Add(manager);
    }

    public void RemoveListener(GameEventManager manager)
    {
        Managers.Remove(manager);
    }
}