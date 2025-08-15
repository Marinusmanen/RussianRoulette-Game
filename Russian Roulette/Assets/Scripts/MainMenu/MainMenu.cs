using UnityEngine;

public class MainMenu : MonoBehaviour
{

    public Light mainlight;
    private int lightState = 0;

    void Start()
    {
        
    }
    void Update()
    {
        lightState = Random.Range(0, 30);

        if(lightState == 0)
        {
            mainlight.intensity = 0;
        }
        else if (lightState > 0)
        {
            mainlight.intensity = 10;
        }
    }
}
