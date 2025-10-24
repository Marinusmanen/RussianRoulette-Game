using UnityEngine;
using UnityEngine.UI;

public class Dodge : MonoBehaviour
{
    [SerializeField] CanvasGroup UseDodgeChoice;

    private LineTimer lineTimer;

    private void Start()
    {
        UseDodgeChoice.gameObject.SetActive(false);
        lineTimer = UseDodgeChoice.GetComponentInChildren<LineTimer>();
    }

    public void ChanceToUseDodge()
    {
        UseDodgeChoice.gameObject.SetActive(true);
        lineTimer.StartTimer();
    }

    public void DisableDodgeChoice()
    {
        UseDodgeChoice.gameObject.SetActive(false);
        lineTimer.StopTimer();
    }
}