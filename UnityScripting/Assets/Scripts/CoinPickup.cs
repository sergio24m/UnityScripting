using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 180.0f;

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerController _))
        {
            return;
        }

        CoinCounter.RegisterPickup();
        Destroy(gameObject);
    }
}
