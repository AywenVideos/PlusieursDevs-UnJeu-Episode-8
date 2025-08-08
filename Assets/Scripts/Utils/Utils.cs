using UnityEngine;
using UnityEngine.SceneManagement;

public class Utils : MonoBehaviour
{
    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    
    public void Thunder()
    {
        StormController.DoStormThunder();
    }

    public void IntroEffect()
    {
        Thunder();
        CursorLockManager.SetCursorLock(false);
    }
}
