using UnityEngine;

public class GameBoyRadarPing : MonoBehaviour
{
    [Header("Ping Settings")]
    [SerializeField] private SpriteRenderer spriteRenderer;


    private float _pingDuration = 1f;
    private Color _pingColor    = Color.red;

    private float _disappearTimer;

    private void Start()
    {
        _disappearTimer = 0f;
    }

    private void Update()
    {
        _disappearTimer += Time.deltaTime;

        _pingColor.a         = Mathf.Lerp(_pingDuration, 0f, _disappearTimer / _pingDuration);
        spriteRenderer.color = _pingColor;

        if (_disappearTimer >= _pingDuration)
        {
            Destroy(gameObject);
        }
    }

    public void SetColor(Color color)
    {
        _pingColor = color;
    }

    public void SetPingDuration(float duration)
    {
        _pingDuration   = duration;
        _disappearTimer = 0f; // Reset the timer when setting a new duration
    }
}