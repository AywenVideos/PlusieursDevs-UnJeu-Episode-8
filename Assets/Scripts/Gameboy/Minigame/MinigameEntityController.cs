using UnityEngine;
using System.Collections;


public class MinigameEntityController : MonoBehaviour
{
    [SerializeField] private float Speed;
    [SerializeField] private float TimeBeforeRun;

    [HideInInspector] public GameObject      Player;
    [HideInInspector] public GameBoyMinigame Minigame;
    [HideInInspector] public AudioSource musicSource;

    [SerializeField] private float TimeBetweenSprites;
    [SerializeField] private Sprite Forward, WalkForward, Backward, WalkBackward, Left, WalkLeft, Rigth, WalkRigth;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private SpriteRenderer shadowSpriteRenderer;

    private bool      _canRun;
    private bool      _walkSprite = true;
    private Vector2   _vel;
    private Coroutine _walkSpriteCoroutine;

    private void Start()
    {
        _walkSprite = true;
        StartCoroutine(SetRun(TimeBeforeRun));
        musicSource.pitch = Random.Range(0.3f, 0.5f);
    }
    
    private void OnDestroy()
    {
        musicSource.pitch = 1f;
    }

    private void Update()
    {
        if (!_canRun) return;

        _vel = (Player.transform.position - transform.position).normalized;

        transform.position += new Vector3(_vel.x, _vel.y, 0) * Speed;
        ChangeSprite();
    }

    private void ChangeSprite()
    {
        var targetSprite     = Forward;
        var targetSpriteWalk = WalkForward;

        if (Mathf.Abs(_vel.x) > Mathf.Abs(_vel.y))
        {
            switch (_vel.x)
            {
                case < 0:
                    targetSprite     = Rigth;
                    targetSpriteWalk = WalkRigth;
                    break;
                case > 0:
                    targetSprite     = Left;
                    targetSpriteWalk = WalkLeft;
                    break;
                default:
                {
                    switch (_vel.y)
                    {
                        case < 0:
                            targetSprite     = Forward;
                            targetSpriteWalk = WalkForward;
                            break;
                        case > 0:
                            targetSprite     = Backward;
                            targetSpriteWalk = WalkBackward;
                            break;
                    }

                    break;
                }
            }
        }
        else
        {
            switch (_vel.y)
            {
                case < 0:
                    targetSprite     = Forward;
                    targetSpriteWalk = WalkForward;
                    break;
                case > 0:
                    targetSprite     = Backward;
                    targetSpriteWalk = WalkBackward;
                    break;
                default:
                {
                    switch (_vel.x)
                    {
                        case < 0:
                            targetSprite     = Rigth;
                            targetSpriteWalk = WalkRigth;
                            break;
                        case > 0:
                            targetSprite     = Left;
                            targetSpriteWalk = WalkLeft;
                            break;
                    }

                    break;
                }
            }
        }


        if (_vel.x != 0 || _vel.y != 0)
        {
            if (!_walkSprite) return;

            _walkSprite          = false;
            _walkSpriteCoroutine = StartCoroutine(WalkSpriteCoroutine(targetSprite, targetSpriteWalk));
        }
        else
        {
            spriteRenderer.sprite       = targetSprite;
            shadowSpriteRenderer.sprite = targetSprite;
        }
    }

    private IEnumerator WalkSpriteCoroutine(Sprite targetSprite, Sprite targetSpriteWalk)
    {
        spriteRenderer.sprite       = targetSprite;
        shadowSpriteRenderer.sprite = targetSprite;
        yield return new WaitForSeconds(TimeBetweenSprites);
        spriteRenderer.sprite       = targetSpriteWalk;
        shadowSpriteRenderer.sprite = targetSpriteWalk;
        yield return new WaitForSeconds(TimeBetweenSprites);
        _walkSprite = true;
    }

    private IEnumerator SetRun(float time)
    {
        var elapsedTime = 0.0f;
        while (elapsedTime < (time / 3))
        {
            transform.localScale =  Vector3.Lerp(Vector3.zero, Vector3.one * 2, (elapsedTime / (time / 3)));
            elapsedTime          += Time.deltaTime;
            yield return null;
        }

        transform.localScale = Vector3.one * 2;
        yield return new WaitForSeconds((time * 2) / 3);
        _canRun = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Minigame.StopMiniGame(true);
        }
    }
}