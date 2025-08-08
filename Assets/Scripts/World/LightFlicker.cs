using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class LightFlicker : MonoBehaviour
{
    [Header("Light")]
    [SerializeField] private Light lightSource;

    [FormerlySerializedAs("ambientFlicker")]
    [Header("Flicker Settings")]
    [SerializeField] private bool enableAmbient = true;
    [SerializeField] private float ambientMinInterval = 0.5f;
    [SerializeField] private float ambientMaxInterval = 10f;
    [SerializeField] private int ambientFlickerCount = 3;
    [SerializeField] private float ambientMinDuration = 0.1f;
    [SerializeField] private float ambientMaxDuration = 0.5f;

    [Header("Glitch Settings")]
    [SerializeField] private float glitchMinDuration = 0.1f;
    [SerializeField] private float glitchMaxDuration = 1f;

    private Coroutine ambientFlickerCoroutine;
    
    private void Awake()
    {
        if (lightSource == null)
        {
            lightSource = GetComponentInChildren<Light>();
        }
    }
    
    private void Start()
    {
        if (enableAmbient)
            ambientFlickerCoroutine = StartCoroutine(AmbientFlicker());
    }
    
    private IEnumerator AmbientFlicker()
    {
        while (true)
        {
            var interval = Random.Range(ambientMinInterval, ambientMaxInterval);
            yield return new WaitForSeconds(interval);
            yield return StartCoroutine(Flicker(ambientFlickerCount, ambientMinDuration, ambientMaxDuration));
        }
    }
    
    private IEnumerator Flicker(int flicks, float minDuration, float maxDuration)
    {
        for (var i = 0; i < flicks; i++)
        {
            lightSource.enabled = false;
            yield return new WaitForSeconds(Random.Range(minDuration, maxDuration));
            lightSource.enabled = true;
            yield return new WaitForSeconds(Random.Range(minDuration, maxDuration));
        }
    }

    public void TriggerGlitch(int flicks = 1)
    {
        StartCoroutine(Flicker(flicks, glitchMinDuration, glitchMaxDuration));
    }
    
    public void StopAmbientFlicker()
    {
        if (ambientFlickerCoroutine == null) return;
        
        StopCoroutine(ambientFlickerCoroutine);
        ambientFlickerCoroutine = null;
    }
    
    public void ResumeAmbientFlicker()
    {
        if (ambientFlickerCoroutine != null) return;
        
        ambientFlickerCoroutine = StartCoroutine(AmbientFlicker());
    }
}