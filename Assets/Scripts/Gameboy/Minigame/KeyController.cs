using System.Collections;
using UnityEngine;

// Même script que AppleController, j'ai juste changé les noms des méthodes pour pouvoir mieux le lire
// Problème : à faire disparaitre quand ramassé
public class KeyController : MonoBehaviour
{
    [Header("Key Spawning/Despawning")]
    [SerializeField] private AnimationCurve SpawnCurve;

    [SerializeField] private float          spawnTime;
    [SerializeField] private AnimationCurve DespawnCurve;
    [SerializeField] private float          despawnTime;

    private bool           _canPickup;
    private ParticleSystem _deathParticles;
    private GameObject     _busKeys;

    private void Awake()
    {
        _busKeys = FindFirstObjectByType<KeyScript>().gameObject;
    }

    private void Start()
    {
        _deathParticles = GetComponentInChildren<ParticleSystem>();
        StartCoroutine(SpawnKey());
    }

    private IEnumerator SpawnKey()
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
        _canPickup           = true;
    }

    private void OnCollisionEnter2D(Collision2D collision) // Quand le joueur attrape la clé
    {
        if (collision.collider.CompareTag("Player") && _canPickup)
        {
            //GBAToLife.Singleton.SetKeyBool(); // setup pour mettre le jeu dans une autre scène
            _busKeys.SetActive(true);
        }
    }

    private IEnumerator DespawnKey()
    {
        _canPickup = false;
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

    private void DestroyKey()
    {
        _deathParticles.Play();
        StartCoroutine(DespawnKey());
        Destroy(gameObject, despawnTime + 1f);
    }

    private void GetKey()
    {
        DestroyKey();
    }
}