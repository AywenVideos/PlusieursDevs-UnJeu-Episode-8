using UnityEngine;

public class ThunderController : MonoBehaviour
{
    [SerializeField] private float cooldownTime = 7f;
    
    private float _cooldownTimer;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ActivateThunder();
        }
    }
    
    private void Update()
    {
        if (_cooldownTimer > 0)
        {
            _cooldownTimer -= Time.deltaTime;
        }
    }
    
    private void ActivateThunder()
    {
        if (!(_cooldownTimer <= 0)) return;
        StormController.DoStormThunder();

        // Reset cooldown timer
        _cooldownTimer = cooldownTime;
    }
}
