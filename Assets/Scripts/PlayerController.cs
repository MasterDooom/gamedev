using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField, Tooltip("Movement speed exposed in the Inspector.")] private float speed = 8f;
    [SerializeField] private Vector2 arenaLimit = new Vector2(8f, 4f);
    private Rigidbody body;
    private Vector3 input;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.freezeRotation = true;
    }

    private void Update()
    {
        input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical")).normalized;
    }

    private void FixedUpdate()
    {
        Vector3 target = body.position + input * speed * Time.fixedDeltaTime;
        target.x = Mathf.Clamp(target.x, -arenaLimit.x, arenaLimit.x);
        target.z = Mathf.Clamp(target.z, -arenaLimit.y, arenaLimit.y);
        body.MovePosition(target);
    }
}
