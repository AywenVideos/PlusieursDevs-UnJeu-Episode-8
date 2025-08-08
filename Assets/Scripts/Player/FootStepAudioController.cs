using System.Linq;
using UnityEngine;

[System.Serializable]
public class FootStepSoundEffect
{
    public string      name;
    public string      matTag;
    public AudioClip[] sounds;
}

public class FootStepAudioController : MonoBehaviour
{
    [Header("Settings/Components")]
    [SerializeField] private AudioSource FootStepSource;

    [SerializeField] private Vector2 RandomPitchRange;
    [SerializeField] private float   Volume;

    [Header("Sounds")]
    [SerializeField] private FootStepSoundEffect[] stepSounds;

    private bool _canPlay = true;

    public void PlayFootStepSound(string tag, float pitchMul, float resetTime)
    {
        if (FootStepSource.isPlaying || !_canPlay) return;
        
        var soundEffect = stepSounds.FirstOrDefault(t => t.matTag == tag);


        _canPlay = false;
        if (soundEffect != null)
        {
            var soundIndex = Random.Range(0, soundEffect.sounds.Length);
            FootStepSource.pitch = Random.Range(RandomPitchRange.x, RandomPitchRange.y) * pitchMul;
            FootStepSource.PlayOneShot(soundEffect.sounds[soundIndex], Volume);
        }

        Invoke(nameof(ResetCanPlay), resetTime);
    }

    public void ResetCanPlay()
    {
        _canPlay = true;
    }

    public void StopFootStepSound()
    {
        FootStepSource.Stop();
    }
}