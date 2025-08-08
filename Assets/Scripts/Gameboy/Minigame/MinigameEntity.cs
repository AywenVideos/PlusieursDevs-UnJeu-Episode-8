using UnityEngine;
using System.Collections;

public class MinigameEntity : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private GameBoyMinigame minigame;

    [SerializeField] private GameObject entityPrefab;
    [SerializeField] private GameObject Player;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip   jumpScareAudio;

    [Header("Settings")]
    [SerializeField] private float AparitionDuration = 8f;

    [SerializeField] private float   MinSpawnDistance = 5f;
    [SerializeField] private Vector2 MapMin, MapMax;
    [SerializeField] private Vector2 RandomTimeBewtweenAparition;
    [SerializeField] private bool    InizilizeOnStart = true;

    private Coroutine _resetCoroutine;

    public bool canAppear;

    private void Start()
    {
        if (InizilizeOnStart) ResetSpawn();
    }

    public void ResetSpawn()
    {
        _resetCoroutine = null;
        StartCoroutine(ResetCanAppear(Random.Range(RandomTimeBewtweenAparition.x, RandomTimeBewtweenAparition.x)));
    }

    private Vector3 GetEntityPos()
    {
        var position = new Vector3(Random.Range(MapMin.x, MapMax.x), Random.Range(MapMin.y, MapMax.y), 0) +
                       transform.position;
        var iter = 0;
        while (Vector2.Distance(position, Player.transform.position) < MinSpawnDistance || iter < 20)
        {
            position = new Vector3(Random.Range(MapMin.x, MapMax.x), Random.Range(MapMin.y, MapMax.y), 0) +
                       transform.position;
            iter++;
        }

        return position;
    }

    private void Update()
    {
        if (canAppear && minigame.IsMinigamePlaying)
        {
            var entity = Instantiate(entityPrefab, GetEntityPos(), Quaternion.identity, transform);
            entity.GetComponent<MinigameEntityController>().Player   = Player;
            entity.GetComponent<MinigameEntityController>().Minigame = minigame;
            entity.GetComponent<MinigameEntityController>().musicSource = musicSource;

            canAppear = false;
            Destroy(entity, AparitionDuration);
            _resetCoroutine =
                StartCoroutine(
                    ResetCanAppear(Random.Range(RandomTimeBewtweenAparition.x, RandomTimeBewtweenAparition.x)));
            if (audioSource != null && jumpScareAudio != null)
            {
                audioSource.PlayOneShot(jumpScareAudio);
            }
        }

        if (minigame.IsMinigamePlaying) return;

        if (_resetCoroutine != null)
            StopCoroutine(_resetCoroutine);

        _resetCoroutine = null;
    }

    private IEnumerator ResetCanAppear(float time)
    {
        yield return new WaitForSeconds(time);
        if (minigame.IsMinigamePlaying) canAppear = true;
    }
}