using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnManager : MonoBehaviour
{
    public float timer;
    public float targetTime;

    // Update is called once per frame
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= targetTime)
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}