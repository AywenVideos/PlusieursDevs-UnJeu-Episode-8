using System.Collections;
using UnityEngine;

public class StormController : MonoBehaviour
{
    public static StormController Instance { get; private set; }
    
    [SerializeField] private AudioClip[] stormSounds;
    [SerializeField] private AudioClip thunderSound;
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AnimationCurve stormCurve;
    
    [SerializeField] private Light moonLight;
    
    [SerializeField] private float stormDuration = 10f;
    [SerializeField] private float stormIntensity = 30f;
    [SerializeField] private float minStormIntensity = 2f;
    
    public static bool StormEnabled = true;
    
    public float MinStormIntensity
    {
        get => minStormIntensity;
        set => minStormIntensity = value;
    }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        if (Mathf.Approximately(minStormIntensity, -1f))
            minStormIntensity = moonLight.intensity;
        
        if (StormEnabled)
        {
            StartCoroutine(StartStorm());
        }
    }

    public static void DoStormThunder()
    {
        // start the coroutine to play storm sounds
        Instance.StartCoroutine(Instance.StartStorm(false, true));
    }

    private IEnumerator StartStorm(bool loop = true, bool playThunder = false)
    {
        if (!StormEnabled && loop) yield break;
        
        if (playThunder)
        {
            audioSource.panStereo = Random.Range(-1f, 1f);
            audioSource.volume = Random.Range(0.5f, 0.8f);
            audioSource.PlayOneShot(thunderSound);
        } else
        {
            var index = Random.Range(0, stormSounds.Length);
            audioSource.panStereo = Random.Range(-1f, 1f);
            audioSource.volume = Random.Range(0.5f, 0.8f);
            audioSource.pitch = Random.Range(0.8f, 1.2f);
            audioSource.PlayOneShot(stormSounds[index]);
        }

        var startTime = Time.time;
        var endTime   = startTime + stormDuration;
        while (Time.time < endTime)
        {
            var time      = (Time.time - startTime) / stormDuration;
            var intensity = stormCurve.Evaluate(time);
            moonLight.intensity = Mathf.Max(intensity * stormIntensity, minStormIntensity);
            yield return null;
        }
        
        moonLight.intensity = minStormIntensity;
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.ambientLight = Color.white;
        
        var delay = Random.Range(6f, 15f);
        yield return new WaitForSeconds(delay);

        if (loop)
            StartCoroutine(StartStorm());
    }
}
