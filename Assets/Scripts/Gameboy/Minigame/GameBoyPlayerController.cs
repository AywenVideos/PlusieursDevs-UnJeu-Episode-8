using System.Collections;
using UnityEngine;

public class GameBoyPlayerController : MonoBehaviour
{
    [Header("Mouvement")]
    [SerializeField] private float Speed;

    [Header("Sprites")]
    [SerializeField] private float TimeBetweenSprite;

    [SerializeField] private Sprite Forward, WalkForward, Backward, WalkBackward, Left, WalkLeft, Rigth, WalkRigth;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private SpriteRenderer shadowSpriteRenderer;


    private Rigidbody2D _rb;
    private float       _horizontalInput;
    private float       _verticalInput;
    private Coroutine   _walkSpriteCoroutine;
    private bool        _walkSprite = true;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void GetInputs()
    {
        _horizontalInput = Input.GetAxisRaw("HorizontalGameboy");
        _verticalInput   = Input.GetAxisRaw("VerticalGameboy");
    }

    private void ChangeSprite()
    {
        var targetSprite     = Forward;
        var targetSpriteWalk = WalkForward;
        switch (_verticalInput)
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
                switch (_horizontalInput)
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

        if (_horizontalInput != 0 || _verticalInput != 0)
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
        yield return new WaitForSeconds(TimeBetweenSprite);
        spriteRenderer.sprite       = targetSpriteWalk;
        shadowSpriteRenderer.sprite = targetSpriteWalk;
        yield return new WaitForSeconds(TimeBetweenSprite);
        _walkSprite = true;
    }

    private void Update()
    {
        GetInputs();
        ChangeSprite();
    }

    private void FixedUpdate()
    {
        var vel = new Vector2(_horizontalInput, _verticalInput);
        _rb.AddForce(vel.normalized * Speed, ForceMode2D.Force);
    }
}