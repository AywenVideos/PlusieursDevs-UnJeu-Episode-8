using UnityEngine;

public class SpriteBillboard : MonoBehaviour
{
    [SerializeField] private bool freezeXZAxis = true;

    private void LateUpdate()
    {
        transform.rotation = freezeXZAxis ? 
            Quaternion.Euler(0f, Camera.main!.transform.rotation.eulerAngles.y, 0f) 
            : Camera.main!.transform.rotation;
    }
}
