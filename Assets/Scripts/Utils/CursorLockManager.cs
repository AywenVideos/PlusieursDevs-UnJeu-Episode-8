using UnityEngine;

public class CursorLockManager : MonoBehaviour
{
    public bool locked;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        SetCursorLock(locked);
    }

    public static void SetCursorLock(bool lockCursor)
    {
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
