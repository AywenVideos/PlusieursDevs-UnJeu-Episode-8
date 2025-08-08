using UnityEngine;

public class CreatureFootprintBehaviour : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float footprintTimeToLive = 10f; // Durée de vie des empreintes

    [HideInInspector] public bool IsActive;

    private void Update()
    {
        if (!(IsActive & footprintTimeToLive > 0)) return;

        footprintTimeToLive -= Time.deltaTime;
        if (footprintTimeToLive <= 0)
        {
            Destroy(gameObject); // Détruire l'empreinte après la durée de vie
        }
    }
}