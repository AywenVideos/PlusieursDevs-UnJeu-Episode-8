using UnityEngine;

public class PositionGuardian : MonoBehaviour
{
    [SerializeField] private float checkInterval     = 20f;   // Intervalle de vérification en secondes
    [SerializeField] private float positionThreshold = 0.01f; // Seuil de tolérance pour la position

    private Vector3    _initialPosition;
    private Quaternion _initialRotation;
    private float      _timer;

    private void Start()
    {
        // Sauvegarder la position et rotation initiales
        _initialPosition = transform.position;
        _initialRotation = transform.rotation;
        _timer           = checkInterval;
    }

    private void Update()
    {
        _timer -= Time.deltaTime;

        if (!(_timer <= 0f)) return;

        CheckPosition();
        _timer = checkInterval;
    }

    private void CheckPosition()
    {
        // Vérifier si la position ou la rotation a changé significativement
        var positionChanged = Vector3.Distance(transform.position, _initialPosition) > positionThreshold;
        var rotationChanged = Quaternion.Angle(transform.rotation, _initialRotation) > positionThreshold;

        if (!positionChanged && !rotationChanged) return;

        Debug.Log($"PositionGuardian: Correction de la position de {gameObject.name}");
        transform.position = _initialPosition;
        transform.rotation = _initialRotation;
    }

    // Méthode pour réinitialiser manuellement la position de référence
    public void ResetReferencePosition()
    {
        _initialPosition = transform.position;
        _initialRotation = transform.rotation;
    }
}