using UnityEngine;

public class AnimationEvents : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip   Clip;
    [SerializeField] private AudioClip   BulbClip;

    public void Tousse()
    {
        audioSource.PlayOneShot(Clip);
    }

    public void BulbCLing()
    {
        audioSource.PlayOneShot(BulbClip);
    }
}