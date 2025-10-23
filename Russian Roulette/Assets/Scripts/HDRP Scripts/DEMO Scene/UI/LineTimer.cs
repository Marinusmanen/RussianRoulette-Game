using UnityEngine;
using UnityEngine.UI;

public class LineTimer : MonoBehaviour
{
    [Header("Zet dit script op een Image!!!")]


    [Tooltip("Duration of the line timer in seconds")]
    [SerializeField] private float duration = 5f;
    private float timer;
    private bool isRunning = false;

    private RectTransform rectTransform;
    private Image image;
    private const float maxWidth = 100f;

    [Header("Colors")]
    [Tooltip("Color at the start of the timer")]
    [SerializeField] private Color startColor = Color.white;
    [Tooltip("Color at the end of the timer")]
    [SerializeField] private Color endColor = Color.red;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();

        StartTimer();
    }

    private void Update()
    {
        if (isRunning && rectTransform != null)
        {
            //size timer line from maxWidth to 0 over duration
            float t = duration > 0f ? timer / duration : 1f;
            t = Mathf.Clamp01(t);
            float width = (1f - t) * maxWidth;
            rectTransform.sizeDelta = new Vector2(width, rectTransform.sizeDelta.y);

            // Color of timer line from startColor to endColor over duration
            if (image != null)
            {
                Color color = Color.Lerp(startColor, endColor, t);
                image.color = color;
            }

            timer += Time.deltaTime;
            if (timer >= duration)
            {
                isRunning = false;
                Debug.Log("Line Timer completed.");
                StartTimer();
            }
        }
    }

    public void StartTimer()
    {
        timer = 0f;
        isRunning = true;
        if (rectTransform != null)
        {
            rectTransform.sizeDelta = new Vector2(maxWidth, rectTransform.sizeDelta.y);
        }
        if (image != null)
        {
            image.color = startColor;
        }
        Debug.Log("Line Timer started.");
    }

    public void StopTimer()
    {
        isRunning = false;
        Debug.Log("Line Timer stopped.");
    }

    public float GetElapsedTime()
    {
        return timer;
    }
}
