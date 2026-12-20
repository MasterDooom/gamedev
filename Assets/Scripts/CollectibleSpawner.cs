using UnityEngine;

public class CollectibleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject collectiblePrefab;
    [SerializeField] private float spawnEverySeconds = 2f;
    [SerializeField] private Vector2 arenaLimit = new Vector2(7.5f, 3.5f);

    private void Start() => InvokeRepeating(nameof(Spawn), 1f, spawnEverySeconds);

    private void Spawn()
    {
        Vector3 position = new Vector3(Random.Range(-arenaLimit.x, arenaLimit.x), 0.65f, Random.Range(-arenaLimit.y, arenaLimit.y));
        Instantiate(collectiblePrefab, position, Quaternion.Euler(0f, 45f, 0f));
    }
}
