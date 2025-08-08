using System;
using UnityEngine;

public class KeyPickUp : GameEventManager

{
    [Header("Paramètres")]
    public bool EnableAnimator;

    public bool played;

    [SerializeField] private AudioClip    keyPickedUp;
    [SerializeField] private AudioSource  audioSource;
    [SerializeField] public  GameObject[] ToEnable;
    [SerializeField] private Animator     LightAnim;

    [Header("GameEvents")]
    [SerializeField] private GameEvent Listen_OnKeyPickUp;

    private Action<GameEventParam> ActionDialogueOnKeyPickUp => OnTalkToCassie;

    private void OnTalkToCassie(GameEventParam param)
    {
        EnableAnimator = true;
        foreach (var obj in ToEnable)
        {
            obj.SetActive(true);
        }
    }

    protected override void InitEvents() // les gameEventsManager implémentent la méthode InitEvents to créer les listeners à l'event
    {
        Events.Add(Listen_OnKeyPickUp,
                   ActionDialogueOnKeyPickUp); //puis ajoutez l'event a listen et la fonction à faire
    }


    protected override void Start() // Les GameEventsManager doivent toujours avoir la méthode Start protected override si vous la redéfinnisez et ajoutez lui donc la base.Start() (si vous définissez pas Start, c pas necessaire)
    {
        base.Start();
        EnableAnimator = false;
        foreach (var obj in ToEnable)
        {
            obj.SetActive(false);
        }
    }

    private void Reset()
    {
        audioSource = GetComponent<AudioSource>();
    }
}