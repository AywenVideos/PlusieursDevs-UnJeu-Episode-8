using System;
using UnityEngine;

public class ExitDoor : GameEventManager

{
    [Header("Paramètres")]
    public bool EnableAnimator;

    public bool played;

    [SerializeField] private AudioClip    exitSound;
    [SerializeField] private AudioSource  audioSource;
    [SerializeField] private GameObject   AmbientSound;
    [SerializeField] public  GameObject[] ToEnable;
    [SerializeField] private Animator     LightAnim;

    private const string _TRIGGER_KEY = "ExitDoorTriggered";

    [Header("GameEvents")]
    [SerializeField] private GameEvent Listen_OnTalkToCassie;

    private Action<GameEventParam> ActionOnTalkToCassie => OnTalkToCassie;

    private void OnTalkToCassie(GameEventParam param)
    {
        EnableAnimator = true;
        GameManager.Singleton.SetTriggerState(_TRIGGER_KEY, true);
        foreach (var obj in ToEnable)
        {
            obj.SetActive(true);
        }
    }

    protected override void InitEvents() // les gameEventsManager implémentent la méthode InitEvents to créer les listeners à l'event
    {
        Events.Add(Listen_OnTalkToCassie, ActionOnTalkToCassie); //puis ajoutez l'event a listen et la fonction à faire
    }


    protected override void Start() // Les GameEventsManager doivent toujours avoir la méthode Start protected override si vous la redéfinnisez et ajoutez lui donc la base.Start() (si vous définissez pas Start, c pas necessaire)
    {
        base.Start();
        EnableAnimator = GameManager.Singleton.GetTriggerState(_TRIGGER_KEY);
        foreach (var obj in ToEnable)
        {
            obj.SetActive(EnableAnimator);
        }
    }

    public void PlayAmbientSound()
    {
        if (!EnableAnimator) return;
        AmbientSound.SetActive(true);
        AmbientSound.GetComponent<AudioSource>().mute = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!EnableAnimator) return;

        if (!other.CompareTag("Player")) return;

        if (audioSource == null || exitSound == null || played) return;
        
        played = true;
        audioSource.PlayOneShot(exitSound);
        LightAnim.SetTrigger("hasTalkedToCassie");
    }
}