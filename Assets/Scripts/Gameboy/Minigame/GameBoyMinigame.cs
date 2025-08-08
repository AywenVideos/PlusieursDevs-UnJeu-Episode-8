using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBoyMinigame : MonoBehaviour
{
    [Header("Minigame Settings")]
    [SerializeField] private GameObject ApplePrefab;

    [SerializeField] private GameObject GoldenApplePrefab;
    [SerializeField] private Vector2    MapMin, MapMax;
    [SerializeField] private float      TimeBeforeNewApple;
    [SerializeField] private int        MinigameDuration;
    [SerializeField] private float      MinigameElapsedTime;
    [SerializeField] private int        MaxAppleInMap      = 10;
    [SerializeField] private int        minScoreToSpawnKey = 150;

    [Header("Prefabs")]
    public bool hasSpawnedKey;

    [SerializeField] private GameObject keyPrefab;

    private List<GameObject> _apples        = new();
    private bool             _canSpawnApple = true;

    [HideInInspector] public bool IsMinigamePlaying = true;

    [Header("Score")]
    public int Score;

    [SerializeField] private TextMeshProUGUI ScoreText, ScoreShadow, ScoreFinal, TimeText, TimeShadow;
    [SerializeField] private GameObject BackGroundOver, TextOver, ScoreParent, TimeParent, ReplayButton, QuitButton;
    [SerializeField] private GameBoyPlayerController playerController;
    [SerializeField] private bool InizilizeOnStart = true;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip appleSound, gameoverSound, entityGameOverSound;
    [SerializeField] private GameObject GameOverScreen;
    [SerializeField] private GameObject EntityGameOverScreen;

    private Coroutine _resetCoroutine;

    private void Start()
    {
        if (InizilizeOnStart) InitialiseMiniGame();
    }

    public void InitialiseMiniGame()
    {
        // hasSpawnedKey = GBAToLife.Singleton.hasGottenKeyGBA;
        _resetCoroutine = null;
        StopAllCoroutines();
        Score             = 0;
        _apples           = new List<GameObject>();
        IsMinigamePlaying = true;
        _canSpawnApple    = true;
        for (var i = 0; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }

        GameOverScreen.SetActive(false);
        EntityGameOverScreen.SetActive(false);

        ScoreParent.gameObject.SetActive(true);
        TimeParent.gameObject.SetActive(true);

        _resetCoroutine = StartCoroutine(MiniGameTimer());
    }

    public void StopMiniGame(bool entity = false)
    {
        foreach (var apple in _apples)
        {
            apple.GetComponent<AppleController>().DestroyApple();
        }

        IsMinigamePlaying = false;

        GameOverScreen.SetActive(true);
        ScoreParent.gameObject.SetActive(false);
        TimeParent.gameObject.SetActive(false);
        playerController.enabled = false;

        if (entity) // si l'entité touche le joueur
        {
            StartCoroutine(HandleEntityGameOver());
        }
    }

    private IEnumerator HandleEntityGameOver()
    {
        EntityGameOverScreen.SetActive(true);
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.PlayOneShot(entityGameOverSound);
        yield return new WaitForSeconds(2f);
        // GBAToLife.Singleton.SetEntityGameOverBool();
    }


    public void AddScore(int points, GameObject apple) // ajout d'un score quand une pomme est ramassée
    {
        audioSource.PlayOneShot(appleSound);
        _apples.Remove(apple);
        Score += points;
    }

    private void UpdateScore()
    {
        var elapsedTimeUI = Mathf.RoundToInt(MinigameElapsedTime);
        ScoreText.text   = Score.ToString();
        ScoreFinal.text  = Score.ToString();
        ScoreShadow.text = Score.ToString();
        TimeText.text    = elapsedTimeUI.ToString();
        TimeShadow.text  = elapsedTimeUI.ToString();
    }


    private void Update()
    {
        UpdateScore(); // maj de l'UI du jeu (score et timer)

        if (_canSpawnApple && _apples.Count <= MaxAppleInMap && IsMinigamePlaying) // spawn des pommes
        {
            var rand   = Random.Range(0, 8);
            var prefab = rand > 6 ? GoldenApplePrefab : ApplePrefab;

            var position = new Vector3(Random.Range(MapMin.x, MapMax.x), Random.Range(MapMin.y, MapMax.y), 0) +
                           transform.position;
            var apple = Instantiate(prefab, position, Quaternion.identity, transform);
            _apples.Add(apple);
            _canSpawnApple  = false;
            _resetCoroutine = StartCoroutine(ResetSpawn(TimeBeforeNewApple));
        }

        if (Score >= minScoreToSpawnKey && !hasSpawnedKey) // ce code est dégueu sorry mdr
        {
            var position = new Vector3(Random.Range(MapMin.x, MapMax.x), Random.Range(MapMin.y, MapMax.y), 0) +
                               transform.position;
            var key = Instantiate(keyPrefab, position, Quaternion.identity, transform);
            hasSpawnedKey = true;
        }

        if (!IsMinigamePlaying) // si le jeu ne tourne pas
        {
            if (_resetCoroutine != null)
                StopCoroutine(_resetCoroutine);
            _resetCoroutine = null;
        }

        _apples.RemoveAll(x => !x);
    }

    private IEnumerator ResetSpawn(float time)
    {
        yield return new WaitForSeconds(time);
        if (IsMinigamePlaying) _canSpawnApple = true;
    }

    private IEnumerator MiniGameTimer() // Timer pour le jeu 
    {
        yield return StartCoroutine(HandleTimerUI());
        StopMiniGame();
    }

    private IEnumerator HandleTimerUI()
    {
        MinigameElapsedTime = MinigameDuration;

        while (MinigameElapsedTime > 0)
        {
            MinigameElapsedTime -= Time.deltaTime;
            yield return null;
        }
    }

    public void ReplayGame()
    {
        // GBAToLife.Singleton.IncreaseNumberOfTries();
        SceneManager.LoadScene("MinigameScene");
    }
}