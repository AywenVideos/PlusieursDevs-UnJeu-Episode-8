using System.Collections;
using UnityEngine;

public class AppleController : MonoBehaviour
{
    [Header("Apple Spawning/Despawning")]
    [SerializeField] private AnimationCurve SpawnCurve;

    [SerializeField] private float          spawnTime;
    [SerializeField] private AnimationCurve DespawnCurve;
    [SerializeField] private float          despawnTime;

    private bool           _canEat;
    private ParticleSystem _deathParticles;

    [Header("Apple Score")]
    [SerializeField] private int pointEarned;

    private void Start()
    {
        _deathParticles = GetComponentInChildren<ParticleSystem>();
        StartCoroutine(SpawnApple());
    }

    private IEnumerator SpawnApple()
    {
        var elapsedTime = 0.0f;
        while (elapsedTime < spawnTime)
        {
            transform.localScale =
                Vector3.Lerp(Vector3.zero, Vector3.one, SpawnCurve.Evaluate(elapsedTime / spawnTime));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.localScale = Vector3.one;

        _canEat = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && _canEat)
            EatApple();
    }

    private IEnumerator DespawnApple()
    {
        _canEat = false;
        var elapsedTime = 0.0f;
        while (elapsedTime < despawnTime)
        {
            transform.localScale =
                Vector3.Lerp(Vector3.one, Vector3.zero, DespawnCurve.Evaluate(elapsedTime / despawnTime));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.localScale = Vector3.zero;
    }

    public void DestroyApple()
    {
        _deathParticles.Play();
        StartCoroutine(DespawnApple());
        Destroy(gameObject, despawnTime + 1f);
    }

    private void EatApple()
    {
        transform.parent.GetComponent<GameBoyMinigame>().AddScore(pointEarned, gameObject);
        DestroyApple();
    }
}