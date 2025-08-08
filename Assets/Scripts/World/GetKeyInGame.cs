using System;
using UnityEngine;

public class GetKeyInGame : GameEventManager

{
    [Header("Paramètres")]
    public bool EnableAnimator;

    public bool played;

    [SerializeField] private AudioSource  audioSource;
    [SerializeField] private GameObject   AmbientSound;
    [SerializeField] public  GameObject[] ToEnable;

    [Header("GameEvents")]
    [SerializeField] private GameEvent Listen_OnKeyPickUpGBA;

    private Action<GameEventParam> ActionOnKeyPickUpGba => OnKeyPickUpGBA;

    private void OnKeyPickUpGBA(GameEventParam param)
    {
        EnableAnimator = true;
        foreach (var obj in ToEnable)
        {
            obj.SetActive(true);
        }
    }

    protected override void InitEvents() // les gameEventsManager implémentent la méthode InitEvents to créer les listeners à l'event
    {
        Events.Add(Listen_OnKeyPickUpGBA, ActionOnKeyPickUpGba); //puis ajoutez l'event a listen et la fonction à faire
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

    public void PlayAmbientSound()
    {
        if (!EnableAnimator) return;
        AmbientSound.SetActive(true);
        AmbientSound.GetComponent<AudioSource>().mute = false;
    }
}