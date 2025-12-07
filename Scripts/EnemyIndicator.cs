using UnityEngine;
using System.Collections;

public class EnemyIndicator : MonoBehaviour
{
    private Renderer rend;
    private Coroutine colorRoutine;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        rend.material.color = Color.green; // default
    }

    public void StartColorTransition(float duration)
    {
        // Stop any previous transition
        if (colorRoutine != null)
            StopCoroutine(colorRoutine);

        colorRoutine = StartCoroutine(ColorTransitionRoutine(duration));
    }

    public void ResetColor()
    {
        if (colorRoutine != null)
        {
            StopCoroutine(colorRoutine);
            colorRoutine = null;
        }
        rend.material.color = Color.green;
    }

    private IEnumerator ColorTransitionRoutine(float duration)
    {
        // First half: green → yellow
        float halfDuration = duration / 2f;
        float t = 0f;
        while (t < halfDuration)
        {
            t += Time.deltaTime;
            float lerp = t / halfDuration;
            rend.material.color = Color.Lerp(Color.green, Color.yellow, lerp);
            yield return null;
        }

        // Second half: yellow → red
        t = 0f;
        while (t < halfDuration)
        {
            t += Time.deltaTime;
            float lerp = t / halfDuration;
            rend.material.color = Color.Lerp(Color.yellow, Color.red, lerp);
            yield return null;
        }
    }
}