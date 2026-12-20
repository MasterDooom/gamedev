using UnityEngine;

public class SpinnerColorChanger : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 150f;
    [SerializeField] private KeyCode colourKey = KeyCode.Space;
    [SerializeField] private Color[] colours = { Color.cyan, Color.magenta, Color.yellow, Color.green };
    private Renderer objectRenderer;
    private int colourIndex;

    private void Awake() => objectRenderer = GetComponent<Renderer>();

    private void Update()
    {
        transform.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime, Space.World);
        if (Input.GetKeyDown(colourKey) && objectRenderer != null)
        {
            colourIndex = (colourIndex + 1) % colours.Length;
            objectRenderer.material.color = colours[colourIndex];
            Debug.Log("Spinner colour changed!");
        }
    }
}
