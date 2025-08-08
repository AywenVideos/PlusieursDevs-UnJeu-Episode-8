using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IntroductionController : MonoBehaviour
{
    private CanvasGroup _cv;

    [SerializeField] private float            TimeBeforeDesapear;
    [SerializeField] private Transform        loadingImg;
    [SerializeField] private Button           Continue;
    [SerializeField] private GameObject       Loadingtxt;
    [SerializeField] private TextMeshProUGUI  LoadingText;
    [SerializeField] private CameraController cameraController;

    private Coroutine   _textAnimationCoroutine;
    private bool        _isLoading;
    private AudioSource _audioSource;

    [SerializeField] private AudioClip clicksound;
    private                  Animator  _animator;

    public bool IsFinished;

    private void Awake()
    {
        _cv       = GetComponent<CanvasGroup>();
        _animator = GetComponent<Animator>();

        cameraController.LockCamera(true, false);
    }

    public void Start()
    {
        if (GBAToLife.Singleton.isFirstLaunchDone) return;

        _audioSource = GetComponent<AudioSource>();
        _animator.SetBool("isFirstLaunchNotDone", true);
        StartCoroutine(AnimateLoading());
        _textAnimationCoroutine = StartCoroutine(AnimateLoadingText(TimeBeforeDesapear));
        Continue.gameObject.SetActive(false);
        Loadingtxt.SetActive(true);
    }

    private IEnumerator RemoveText()
    {
        var elapsedTime = 0.0f;
        while (elapsedTime < 2f)
        {
            _cv.alpha   =  Mathf.Lerp(1f, 0f, elapsedTime / 2f);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        _cv.alpha = 0;
    }

    private IEnumerator AnimateLoading()
    {
        _isLoading = true;
        var initialScale = loadingImg.localScale;
        loadingImg.localScale = new Vector3(0f, initialScale.y, initialScale.z);

        var elapsedTime = 0.0f;
        while (elapsedTime < TimeBeforeDesapear)
        {
            var scaleX = Mathf.Lerp(0f, 1f, elapsedTime / TimeBeforeDesapear);
            loadingImg.localScale = new Vector3(scaleX, initialScale.y, initialScale.z);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        loadingImg.localScale = new Vector3(1f, initialScale.y, initialScale.z);

        if (_textAnimationCoroutine != null)
        {
            StopCoroutine(_textAnimationCoroutine);
            if (LoadingText != null) LoadingText.text = "";
        }

        _isLoading = false;
        LoadingDone();
    }

    private IEnumerator AnimateLoadingText(float duration)
    {
        if (LoadingText == null) yield break;

        string[] loadingStrings = { "Chargement.", "Chargement..", "Chargement..." };
        var      index          = 0;

        while (_isLoading)
        {
            LoadingText.text = loadingStrings[index];
            index            = (index + 1) % loadingStrings.Length;
            yield return new WaitForSeconds(1f);
        }
    }

    private void LoadingDone()
    {
        Loadingtxt.SetActive(false);
        Continue.gameObject.SetActive(true);
    }

    public void Fadeout()
    {
        IsFinished = true;
        cameraController.LockCamera(false);
        CursorLockManager.SetCursorLock(true);
        _audioSource.PlayOneShot(clicksound);
        Continue.interactable = false;
        StartCoroutine(RemoveText());
        GBAToLife.Singleton.SetFirstLaunch();
    }
}