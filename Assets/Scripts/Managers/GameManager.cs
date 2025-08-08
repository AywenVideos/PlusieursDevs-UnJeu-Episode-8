using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : GameEventManager
{
    [Header("GameEvents")]
    [SerializeField] private GameEvent Listen_GameboyOnBatteryNull;

    private Action<GameEventParam> ActionGameboyOnBatteryNull => GameboyOnBatteryNull;

    private void GameboyOnBatteryNull(GameEventParam param)
    {
        GameboyState = EGameboyState.NoBattery;
    }

    [SerializeField] private GameEvent Listen_GameboyOnBatteryFull;

    private Action<GameEventParam> ActionGameboyOnBatteryFull => GameboyOnBatteryFull;

    private void GameboyOnBatteryFull(GameEventParam param)
    {
        GameboyState = EGameboyState.On;
    }

    [SerializeField] private GameEvent Listen_DialogueOnFirstMaxDialogue;

    private Action<GameEventParam> ActionDialogueOnFirstMaxDialogue => DialogueOnFirstMaxDialogue;

    private void DialogueOnFirstMaxDialogue(GameEventParam param)
    {
        GameState = EGameState.MortDesAdultes;
    }

    [SerializeField] private GameEvent Listen_DialogueOnKeyPickUp;

    private Action<GameEventParam> ActionDialogueOnKeyPickUp => DialogueOnKeyPickUp;

    private void DialogueOnKeyPickUp(GameEventParam param)
    {
        GameState = EGameState.CleRecupGba;
    }


    [Header("GameStates")]
    public EGameboyState GameboyState;

    public EGameState GameState;


    protected override void InitEvents()
    {
        Events.Add(Listen_GameboyOnBatteryFull,       ActionGameboyOnBatteryFull);
        Events.Add(Listen_GameboyOnBatteryNull,       ActionGameboyOnBatteryNull);
        Events.Add(Listen_DialogueOnFirstMaxDialogue, ActionDialogueOnFirstMaxDialogue);
        Events.Add(Listen_DialogueOnKeyPickUp,        ActionDialogueOnKeyPickUp);
    }

    protected override void Start()
    {
        base.Start();
        GameboyState = EGameboyState.On;
        GameState    = EGameState.RienEstArrive;
    }

    //SINGLETON PATTERN
    public static GameManager Singleton { get; private set; }

    private readonly Dictionary<string, bool> _triggerStates = new();

    private void Awake()
    {
        if (Singleton != null && Singleton != this)
        {
            Destroy(this);
        }
        else
        {
            Singleton = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }

    public void SetTriggerState(string triggerKey, bool state)
    {
        _triggerStates[triggerKey] = state;
    }

    public bool GetTriggerState(string triggerKey)
    {
        return _triggerStates.ContainsKey(triggerKey) && _triggerStates[triggerKey];
    }
}

public enum EGameState
{
    RienEstArrive,
    MortDesAdultes,
    CleRecupGba
}

public enum EGameboyState
{
    On,
    NoBattery,
}