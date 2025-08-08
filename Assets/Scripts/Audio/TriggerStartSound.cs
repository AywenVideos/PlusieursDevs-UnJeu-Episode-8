using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerStartSound : MonoBehaviour
{
    public AudioSource audioToPlay;
    public bool onlyOneActivation;
    public bool isZone2;

    [Header("Zone 2")]
    public float timer;
    public float targetTime;
    
    [SerializeField] private AlienController alienController;
    
    // Update is called once per frame
    private void Update()
    {
        if (!isZone2) return;
        
        if (timer >= targetTime)
        {
            // SceneManager.LoadScene("HallucinationScene");
            alienController.StartCoroutine(alienController.Zone2Spawn());
            isZone2 = false;
        }
        else
        {
            timer += Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        audioToPlay.Play();
        isZone2 = true;
        StormController.StormEnabled = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (onlyOneActivation)
        {
            gameObject.SetActive(false);
        }
    }
}
