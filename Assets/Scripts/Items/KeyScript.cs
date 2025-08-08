using UnityEngine;

public class KeyScript : MonoBehaviour
{
    [Header("Item")]
    public string itemName = "Clé";
    public GameObject promptUI;

    [Header("Pickup Settings")]
    public KeyCode pickupKey = KeyCode.E;
    public float pickupRadius = 3f;
    // On va désactiver le mur invisible
    [SerializeField] public GameObject trigger;

    private Transform _player;
    private bool _playerInRange;

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (promptUI != null)
            promptUI.SetActive(false);
    }

    private void Update()
    {
        if (_player == null) return;

        var dist = Vector3.Distance(_player.position, transform.position);
        _playerInRange = dist <= pickupRadius;

        if (_playerInRange)
        {
            if (promptUI != null)
            {
                promptUI.SetActive(true);
            }

            if (Input.GetKeyDown(pickupKey))
            {
                Pickup();
            }
        }
        else
        {
            if (promptUI != null)
                promptUI.SetActive(false);
        }
    }

    private void Pickup()
    {
        Debug.Log($"{itemName} ramassé !");
        if (promptUI != null)
            promptUI.SetActive(false);

        Destroy(gameObject);
        trigger.SetActive(false);
    }
}
