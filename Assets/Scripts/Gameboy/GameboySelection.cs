using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public enum GameboyMode
{
    SelectionScreen = 4,
    Minigame        = 0,
    Radar           = 1,
    Flash           = 2,
    NightVision     = 3
}

public class GameboySelection : MonoBehaviour
{
    [Header("UI Component")]
    [SerializeField] private Image Background;

    [SerializeField] public Image[] Icons;

    // [Header("GameEvent")]
    // [SerializeField]
    // GameEvent Listen_GameboyOnBatteryNull;

    [Header("Selection Settings")]
    [SerializeField] private KeyCode SelectKeycode;

    [SerializeField] private KeyCode EscapeKeycode;
    [SerializeField] private float   SelectedSizeMul;
    [SerializeField] private Color   DefaultColor,   SelectedColor;
    [SerializeField] private float   ColorLerpSpeed, SizeLerpSpeed;

    private readonly Vector3[]  _defaultSizes = new Vector3[4];
    private          int        _index;
    private          Vector2Int _selectionPos;

    [Header("Selection")]
    public GameboyMode gameboyMode;

    [SerializeField] private float           TimeToChangeScreen;
    [SerializeField] private float           TimeToDisapearScreen;
    [SerializeField] private GameObject      SelectionGameObject;
    [SerializeField] private GameObject[]    GameboyScreens;
    [SerializeField] private MinigameEntity  minigameEntity;
    [SerializeField] private GameBoyMinigame minigame;
    [SerializeField] private GameObject      minigameParent;

    private CanvasGroup _selectionCanvasGroup;
    public  bool        CanSelect       = true;
    public  bool        CanChangeScreen = true;

    private void Awake()
    {
        _selectionCanvasGroup = SelectionGameObject.GetComponent<CanvasGroup>();
        for (var i = 0; i < Icons.Length; i++)
        {
            _defaultSizes[i] = Icons[i].rectTransform.localScale;
        }
    }

    private void ChangeSelectionPos()
    {
        var horizontalInput = Input.GetAxisRaw("HorizontalGameboy");
        var verticalInput   = Input.GetAxisRaw("VerticalGameboy");
        _selectionPos = new Vector2Int(Mathf.RoundToInt(Mathf.Clamp01(_selectionPos.x + horizontalInput)),
                                       Mathf.RoundToInt(Mathf.Clamp01(_selectionPos.y + verticalInput)));
        _index = _selectionPos.x switch
        {
            0 when _selectionPos.y == 1 => 2,
            1 when _selectionPos.y == 0 => 1,
            _ => _selectionPos.x switch
            {
                1 when _selectionPos.y == 1 => 3,
                0 when _selectionPos.y == 0 => 0,
                _                           => _index
            }
        };
    }

    private void ChangeSelectionIcons()
    {
        Icons[_index].color = Color.Lerp(Icons[_index].color, SelectedColor, ColorLerpSpeed * Time.deltaTime);
        Icons[_index].rectTransform.localScale = Vector3.Lerp(Icons[_index].transform.localScale,
                                                              _defaultSizes[_index] * SelectedSizeMul,
                                                              SizeLerpSpeed         * Time.deltaTime);

        for (var i = 0; i < 4; i++)
        {
            if (i == _index)
                continue;
            Icons[i].color = Color.Lerp(Icons[i].color, DefaultColor, ColorLerpSpeed * Time.deltaTime);
            Icons[i].rectTransform.localScale =
                Vector3.Lerp(Icons[i].transform.localScale, _defaultSizes[i], SizeLerpSpeed * Time.deltaTime);
        }
    }


    private void ManageGameMode()
    {
        //Rejouer au minijeux
        if (CanChangeScreen && Input.GetKeyDown(SelectKeycode) && gameboyMode == GameboyMode.Minigame &&
            !minigame.IsMinigamePlaying)
            SetUpMiniGame();

        //aller dans un mod 
        if (CanChangeScreen && CanSelect && Input.GetKeyDown(SelectKeycode) &&
            gameboyMode == GameboyMode.SelectionScreen)
        {
            ChangeScreen();
        }

        //revenir au menu
        if (CanChangeScreen && Input.GetKeyDown(EscapeKeycode) && gameboyMode != GameboyMode.SelectionScreen)
        {
            GetBackToMenu(true);
        }
    }

    private void ChangeScreen()
    {
        if (_index == 0)
        {
            // Lancer la scène avec le mini jeu ici, en sauvegardant la position du joueur
            // GBAToLife.Singleton.StartMinigame(FindFirstObjectByType<PlayerMouvement>().transform);
            Invoke(nameof(SetUpMiniGame), TimeToChangeScreen);
        }

        CanSelect       = false;
        CanChangeScreen = false;
        gameboyMode     = (GameboyMode)_index;

        StartCoroutine(ChangeScreen(GameboyScreens[_index]));
    }

    public void GetBackToMenu(bool canSelectAfter)
    {
        gameboyMode     = GameboyMode.SelectionScreen;
        CanChangeScreen = false;
        StartCoroutine(GetToSelectionScreen(canSelectAfter));
    }

    private void SetUpMiniGame()
    {
        minigame.InitialiseMiniGame();
        minigameEntity.ResetSpawn();
        minigameParent.SetActive(true);
    }

    private IEnumerator ChangeScreen(GameObject targetScreen)
    {
        var elapsedTime = 0.0f;
        while (elapsedTime < TimeToDisapearScreen)
        {
            _selectionCanvasGroup.alpha =  Mathf.Lerp(1.0f, 0.0f, elapsedTime / TimeToDisapearScreen);
            elapsedTime                 += Time.deltaTime;
            yield return null;
        }

        _selectionCanvasGroup.alpha = 0;

        yield return new WaitForSeconds(TimeToChangeScreen);

        SelectionGameObject.SetActive(false);
        targetScreen.SetActive(true);
        CanChangeScreen = true;
    }

    private IEnumerator GetToSelectionScreen(bool canSelectAfter)
    {
        for (var i = 0; i < 4; i++)
        {
            GameboyScreens[i].SetActive(false);
        }

        SelectionGameObject.SetActive(true);

        yield return new WaitForSeconds(TimeToChangeScreen);

        var elapsedTime = 0.0f;
        while (elapsedTime < TimeToDisapearScreen)
        {
            _selectionCanvasGroup.alpha =  Mathf.Lerp(0.0f, 1.0f, elapsedTime / TimeToDisapearScreen);
            elapsedTime                 += Time.deltaTime;
            yield return null;
        }

        _selectionCanvasGroup.alpha = 1;
        CanChangeScreen             = canSelectAfter;
        CanSelect                   = canSelectAfter;
    }

    private void Update()
    {
        if (CanSelect)
        {
            ChangeSelectionPos();
            ChangeSelectionIcons();
        }

        ManageGameMode();
    }
}