using System.Collections;
using UnityEngine;

public class BoomboxController : Interactable
{
    [SerializeField] private AudioSource Music;
    [SerializeField] private AudioClip   radioStaticSound;

    private bool _isMusicPlaying = true;

    private void Awake()
    {
        Music.Play();
    }

    public override void Interact(Interaction interaction, PlayerInteraction playerInteraction)
    {
        base.Interact(interaction, playerInteraction);
        _isMusicPlaying = !_isMusicPlaying;
        StartCoroutine(ResetMusicPlaying(interaction, playerInteraction));
    }

    private IEnumerator ResetMusicPlaying(Interaction interaction, PlayerInteraction playerInteraction)
    {
        yield return new WaitForSeconds(1f);
        StopInteract(interaction, playerInteraction);
    }

    private void Update()
    {
        switch (_isMusicPlaying)
        {
            case true when !Music.isPlaying:
                Music.Play();
                break;
            case false when Music.isPlaying:
                Music.Stop();
                break;
        }

        if (GameManager.Singleton.GameState == EGameState.RienEstArrive) return;
        
        Music.clip = radioStaticSound;
        Music.Play();
    }
}