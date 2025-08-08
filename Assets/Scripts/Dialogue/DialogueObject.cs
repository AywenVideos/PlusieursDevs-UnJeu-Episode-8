using UnityEngine;

[System.Serializable]
public class Replique
{
    public string Character;
    public Color color;
    public string Line;
    public AudioClip Sound;
}

[CreateAssetMenu(fileName = "DialogueObject", menuName = "Scriptable Objects/DialogueObject")]
public class DialogueObject : ScriptableObject
{
    public string DialogueName;
    public string Description;
    public EDialogueCondition DialogueCondition;
    public GameEvent EventTriggeredAtEndDiscussion;
    public Replique[] Replicas;
}

public enum EDialogueCondition
{
    RienEstArrive,
    MortDesAdultes,
    BatterieFaible,
    CleRecupGba
}
