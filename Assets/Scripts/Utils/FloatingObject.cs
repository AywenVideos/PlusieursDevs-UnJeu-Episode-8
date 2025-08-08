using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    public float floatSpeed    = 1.0f;  // Vitesse de flottement
    public float rotationSpeed = 30.0f; // Vitesse de rotation
    public float floatHeight   = 1.0f;  // Hauteur de flottement

    private Vector3 _startPosition;
    private float   _randomOffset;

    private void Start()
    {
        _startPosition = transform.position;
        _randomOffset  = Random.Range(0f, 2f * Mathf.PI);
    }

    private void Update()
    {
        var newY = _startPosition.y + Mathf.Sin((Time.time + _randomOffset) * floatSpeed) * floatHeight;
        transform.position = new Vector3(_startPosition.x, newY, _startPosition.z);
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}