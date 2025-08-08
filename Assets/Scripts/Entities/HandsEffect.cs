using System.Collections;
using UnityEngine;

public class HandsEffect : MonoBehaviour
{
    [SerializeField] private CanvasGroup handsCanvasGroup;
    [SerializeField] private CanvasGroup blackScreenCanvasGroup;
    
    [SerializeField] private AudioClip handsAudioClip;

    public void ShowHands(float fadeDuration)
    {
        StartCoroutine(PlaySequence(fadeDuration));
    }

    private IEnumerator PlaySequence(float fadeInTime)
    {
        gameObject.SetActive(true);

        handsCanvasGroup.alpha = 0f;
        handsCanvasGroup.gameObject.SetActive(true);
        blackScreenCanvasGroup.alpha = 0f;
        blackScreenCanvasGroup.gameObject.SetActive(false);

        // Lecture du son des mains
        if (handsAudioClip != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(handsAudioClip, Camera.main.transform.position);
        }

        // Fade In des mains
        var timer = 0f;
        while (timer < fadeInTime)
        {
            timer                  += Time.deltaTime;
            handsCanvasGroup.alpha =  Mathf.Clamp01(timer / fadeInTime);
            yield return null;
        }

        handsCanvasGroup.gameObject.SetActive(false);

        // Affiche écran noir 1s
        blackScreenCanvasGroup.alpha = 1f;
        blackScreenCanvasGroup.gameObject.SetActive(true);
        yield return new WaitForSeconds(1f);

        // Fade out écran noir
        var         fadeOutTimer    = 0f;
        const float FADE_OUT_DURATION = 3f;
        while (fadeOutTimer < FADE_OUT_DURATION)
        {
            fadeOutTimer                 += Time.deltaTime;
            blackScreenCanvasGroup.alpha =  Mathf.Clamp01(1f - (fadeOutTimer / FADE_OUT_DURATION));
            yield return null;
        }

        blackScreenCanvasGroup.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }
}