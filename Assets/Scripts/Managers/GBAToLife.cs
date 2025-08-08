using UnityEngine;
using UnityEngine.SceneManagement;
using System;

// Description class : 
// Singleton + DontDestroyOnLoad (vit entre les scènes)
// Gère le lien entre la "vraie" vie et le jeu sur Game Boy
// Quand le joueur atteint un score de 150 : une clé apparait
// Quand le joueur attrape la clé, elle apparait dans la forêt
// Quand le joueur se fait attrapé par l'entité, screamer, on retourne dans la scène principale, et la GameBoy s'eteint
// Quand le joueur fait trop d'essais, on retourne dans la scène principale, et la GameBoy s'éteint

// Note : j'ai tenté de suivre le modèle du GameEventManager, mais au vu du temps donné, c'est vraiment pas évident de se l'approprier mdr

// TO DO 
// Actuellement, mise en place seulement quand le joueur récupère la clé.

// Quand on revient dans la scène principale, garder en tête le GameState, l'intro déjà vue, 
// la position du joueur, le spawn (ou non) de la clé, la musique activée ou non, le spawn (ou non)
// de la créature, et ce pour toutes les façons dont le jeu est quitté.


internal class GBAToLife : GameEventManager
{
    //SINGLETON PATTERN
    public static GBAToLife Singleton { get; private set; }

    [Header("Parameters")]
    public int numberOfTries = 3;

    public int  currentNumberOfTries;
    public bool hasGottenKeyGBA;
    public bool isEntityGameOver;

    [Header("Scene info")]
    private Transform storedPlayerTransform;

    private float          _batteryLevel;
    private GameboyBattery _gameboyBattery;

    public bool isFirstLaunchDone;

    [SerializeField] private GameObject KeyObject;
    [SerializeField] private GameObject ToulaCharacter;
    [SerializeField] private GameObject AmbientMusic;

    [Header("GameEvent")]
    [SerializeField] private GameEvent Game_OnKeyPickupGBA;

    private Action<GameEventParam> ActionOnKeyPickupGba => OnKeyPickupGBA;

    private void OnKeyPickupGBA(GameEventParam param)
    {
        var hasKeyGba = param.BoolValue;
        if (GameManager.Singleton.GameState != EGameState.CleRecupGba) return;

        if (!hasKeyGba) return;
        
        Debug.Log("Has key GBA");
        // Transform currentPlayerTransform = FindFirstObjectByType<PlayerMouvement>().transform; // téléporter le joueur où il était, pour l'instant marche po
        // currentPlayerTransform = storedPlayerTransform;


        // Spawn de la clé sur la map
        var keyObject = FindFirstObjectByType<KeyScript>();
        keyObject.gameObject.SetActive(true);
        // Spawn ennemi

        // Désactivation scène d'intro
        var intro = FindFirstObjectByType<IntroductionController>().gameObject;
        intro.SetActive(false);

        // Spawn de Toula à côté de la clé
        var toula = Instantiate(ToulaCharacter, transform);
        toula.transform.position = new Vector3(-1014, -90, 121);
        ToulaCharacter.GetComponent<Animator>().SetBool("hasFoundKey", true);
    }

    protected override void InitEvents()
    {
        Events.Add(Game_OnKeyPickupGBA, ActionOnKeyPickupGba);
    }

    private void Awake()
    {
        if (Singleton != null && Singleton != this)
        {
            Destroy(this);
        }
        else
        {
            Singleton       = this;
            _gameboyBattery = FindFirstObjectByType<GameboyBattery>();
            DontDestroyOnLoad(gameObject);
        }
    }

    public void Update()
    {
        if (currentNumberOfTries > 2)
        {
            FailShutDown();
        }
    }

    private void FailShutDown()
    {
        SceneManager.LoadScene("MainScene");
        // Désactivation scène d'intro
        var intro = FindFirstObjectByType<IntroductionController>().gameObject;
        intro.SetActive(false);
        ResetParameters();
        var currentPlayerTransform = FindFirstObjectByType<PlayerMouvement>().transform;
        currentPlayerTransform = storedPlayerTransform;
        _gameboyBattery.ShutdownGameBoy();
    }

    public void StartMinigame(Transform currentPlayerTransform)
    {
        SetPlayerCoordinates(currentPlayerTransform);
        SceneManager.LoadScene("MinigameScene");
    }

    public void IncreaseNumberOfTries()
    {
        currentNumberOfTries++;
    }

    public void SetFirstLaunch()
    {
        isFirstLaunchDone = true;
    }

    public void SetKeyBool()
    {
        SceneManager.LoadScene("MainScene");
        hasGottenKeyGBA = true;
        Game_OnKeyPickupGBA.Invoke(new GameEventParam(hasGottenKeyGBA));
        ResetParameters();
    }


    public void SetEntityGameOverBool() // Retour à la scène principale, plus de batterie
    {
        isEntityGameOver = true;
        SceneManager.LoadScene("MainScene");
        _gameboyBattery.ShutdownGameBoy();
    }

    private void SetPlayerCoordinates(Transform pT)
    {
        storedPlayerTransform = pT;
    }

    public void SetBatteryLevel(float bL)
    {
        _batteryLevel = bL;
    }

    public void ResetAllParameters() // après un essai, quand le joueur n'arrive pas à attraper la clé
    {
        hasGottenKeyGBA      = false;
        isEntityGameOver     = false;
        currentNumberOfTries = 0;
    }

    private void ResetParameters() // après avoir récupérer la clé, pour pouvoir rejouer si on a envie, mais plus possibilité de récupérer la clé
    {
        isEntityGameOver     = false;
        currentNumberOfTries = 0;
    }
}