using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AlienController : MonoBehaviour
{
    private Transform _player;

    public bool @static = false;

    [SerializeField] private AudioSource screamAudioSource;
    [SerializeField] private AudioClip   screamAudioClip;

    [Header("Zone 2 Spawn")]
    [SerializeField] private Transform zone2SpawnPoint;

    [SerializeField] private Light moonLight;

    private bool _isSpawning;

    private void Awake()
    {
        _player = FindAnyObjectByType<PlayerMouvement>().transform;
    }

    public void Scream(Vector3 position, Quaternion rotation)
    {
        @static            = true;
        transform.position = position;
        transform.rotation = rotation;
        AudioSource.PlayClipAtPoint(screamAudioClip, position);
        StormController.DoStormThunder();
    }

    private void Update()
    {
        if (@static)
        {
            var lookAt = _player.position;
            lookAt.y = transform.position.y; // Keep the Y position of the alien
            transform.LookAt(lookAt);
        }
        else
        {
            transform.LookAt(_player);
            transform.position = Vector3.MoveTowards(transform.position, _player.position, Time.deltaTime * 2.5f);
            if (!Physics.Raycast(transform.position, transform.forward, out var hit, 1f)) return;

            if (!hit.collider.CompareTag("Player")) return;
            
            AudioSource.PlayClipAtPoint(screamAudioClip, transform.position);
            SceneManager.LoadScene("HallucinationScene");
        }
    }

    public IEnumerator Zone2Spawn()
    {
        if (_isSpawning) yield break;
        _isSpawning = true;

        // Timeline:
        // 1. Spawn alien at zone2SpawnPoint
        // 2. Play spawn animation
        // 3. Play scream sound
        // 4. Play storm thunder sound
        // 5. Allow alien to follow the player

        @static = true;

        transform.position = zone2SpawnPoint.position;

        moonLight.intensity = 0f;
        
        yield return new WaitForSeconds(5f);
        
        StormController.Instance.MinStormIntensity = 0f;
        StormController.DoStormThunder();
        
        yield return new WaitForSeconds(1f);
        
        var start   = transform.position;
        var end     = new Vector3(start.x, 23f, start.z);
        var elapsed = 0f;
        
        // Animation de montée
        while (elapsed < 2f)
        {
            elapsed += Time.deltaTime;
            var t = Mathf.SmoothStep(0, 1, elapsed / 2f);
            transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        transform.position = end;

        AudioSource.PlayClipAtPoint(screamAudioClip, transform.position);

        @static = false;

        _isSpawning = false;
    }
}