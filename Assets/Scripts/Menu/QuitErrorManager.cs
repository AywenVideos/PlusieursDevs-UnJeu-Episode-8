using UnityEngine;

public class QuitErrorManager : MonoBehaviour
{
    public void OpenMessage()
    {
        gameObject.SetActive(true);
    }

    public void CloseMessage()
    {
        gameObject.SetActive(false);
    }
}