using UnityEngine;

public class AutoMover : MonoBehaviour
{
    [SerializeField, Tooltip("Units moved every second.")] private float speed = 2.5f;
    [SerializeField] private float distance = 3.5f;
    private Vector3 origin;

    private void Start() => origin = transform.position;

    private void Update()
    {
        transform.position = origin + Vector3.right * Mathf.PingPong(Time.time * speed, distance);
    }
}
