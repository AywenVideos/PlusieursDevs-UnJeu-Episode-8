using UnityEngine;

public class ProfilePictureManager : MonoBehaviour
{
    public GameObject player;

    // Update is called once per frame
    private void Update()
    {
        transform.LookAt(player.transform.position);
        transform.Rotate(new Vector3(90, 0, 0));
    }
}