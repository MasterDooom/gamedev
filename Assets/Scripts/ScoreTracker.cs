using UnityEngine;
using UnityEngine.UI;

public class ScoreTracker : MonoBehaviour
{
    public static ScoreTracker Instance { get; private set; }
    private int score;
    private Text label;

    private void Awake()
    {
        Instance = this;
        label = GetComponent<Text>();
        Refresh();
    }

    public void AddPoint()
    {
        score++;
        Debug.Log($"Collectible picked up! Score: {score}");
        Refresh();
    }

    private void Refresh()
    {
        if (label != null) label.text = $"COLLECTIBLES: {score}\nWASD / ARROWS to move\nSPACE changes the spinner colour";
    }
}
