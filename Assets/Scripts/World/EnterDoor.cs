using UnityEngine;

public class EnterDoor : MonoBehaviour
{
    [Header("GameEvent")]
    [SerializeField] private GameEvent Cottage_OnTraverseDoor;

    [Header("References")]
    [SerializeField] private CreatureSpawner CreatureSpawner;

    private bool _isInside;

    public void OnTrigger()
    {
        _isInside = !_isInside;
        Cottage_OnTraverseDoor.Invoke(new GameEventParam(_isInside));
    }
}