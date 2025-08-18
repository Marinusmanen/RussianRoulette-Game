using System.Threading;
using UnityEngine;

public class Timers : MonoBehaviour
{
    public float Timer = 0;
    private float Limit = 0;
    public bool Activate = false;
    public bool IsActive = false;

    public void Update()
    {
        if (IsActive == true)
        {
            Timer -= Time.deltaTime;

            if (Timer <= Limit)
            {
                Activate = true;
                IsActive = false;
            }
        }
        else
        {
            Activate = false;
            IsActive = false;
            Timer = 0;
        }
    }
}
