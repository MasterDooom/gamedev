using UnityEngine;

public class HelloWorldCounter : MonoBehaviour
{
    private int secondsElapsed;

    private void Start()
    {
        Debug.Log("Hello Unity! My first game scene has started.");
        InvokeRepeating(nameof(PrintElapsedSecond), 1f, 1f);
    }

    private void PrintElapsedSecond()
    {
        secondsElapsed++;
        Debug.Log($"Seconds elapsed: {secondsElapsed}");
    }
}
