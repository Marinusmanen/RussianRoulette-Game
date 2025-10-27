using UnityEngine;
using TMPro;
using UnityEngine.InputSystem.Android;

public class TimeCounterSecCam : MonoBehaviour
{
    public TextMeshProUGUI timestampText;

    //Start tijd
    public int year = 1967;
    public int month = 07;
    public int day = 6;
    public int hour = 23;
    public int minute = 33;
    public int second = 12;

    private System.DateTime currentTime;


    void Start()
    {
        currentTime = new System.DateTime(year, month, day, hour, minute, second);
        UpdateTimestamp();
        InvokeRepeating(nameof(Tick), 1f, 1f);
    }

    void Tick()
    {
        currentTime = currentTime.AddSeconds(1);
        UpdateTimestamp();
    }

    void UpdateTimestamp()
    {
        timestampText.text = currentTime.ToString("yyyy-MM-dd   HH:mm:ss");
    }
}
