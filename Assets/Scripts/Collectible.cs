using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 140f;

    private void Update() => transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        ScoreTracker.Instance.AddPoint();
        Destroy(gameObject);
    }
}
