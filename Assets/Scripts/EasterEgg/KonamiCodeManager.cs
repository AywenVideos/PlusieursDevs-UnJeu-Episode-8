using UnityEngine;
using UnityEngine.SceneManagement;

public class KonamiCodeManager : MonoBehaviour
{
    public AudioSource screamerSound;
    public AudioSource music;

    private readonly KeyCode[] _konamiCode = new KeyCode[]
    {
        KeyCode.UpArrow, KeyCode.UpArrow,
        KeyCode.DownArrow, KeyCode.DownArrow,
        KeyCode.LeftArrow, KeyCode.RightArrow,
        KeyCode.LeftArrow, KeyCode.RightArrow,
        KeyCode.B, KeyCode.Q
    };

    private int _index;

    private void Update()
    {
        if (!Input.anyKeyDown) return;
        if (Input.GetKeyDown(_konamiCode[_index]))
        {
            _index++;
            if (_index != _konamiCode.Length) return;

            Activate();
            _index = 0;
        }
        else if (Input.anyKeyDown)
        {
            _index = 0;
        }
    }


    private void Activate()
    {
        music.Stop();
        SceneManager.LoadScene("EasterEgg");
    }
}