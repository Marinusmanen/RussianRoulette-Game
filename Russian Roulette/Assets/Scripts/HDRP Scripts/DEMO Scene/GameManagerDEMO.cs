using UnityEngine;
using UnityEngine.UI;

public class GameManagerDEMO : MonoBehaviour
{
    public static GameManagerDEMO Instance;

    public Canvas DEBUGMenu;
    public Canvas GunInfo;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    void Start()
    {
        DEBUGMenu.enabled = false;
        GunInfo.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            SpinGun.Instance.StartRotate();
            GunMechanism.Instance.Gunstate = GunMechanism.GunState.Deciding;
        }

        if (Input.GetKeyDown(KeyCode.F11))
        {
            ToggleDEBUG();
        }

        if (Input.GetKeyDown(KeyCode.F12))
        {
            ToggleGunInfo();
        }
    }

    public void DestroyGO()
    {
        Destroy(gameObject);
    }

    public void ToggleDEBUG()
    {
        DEBUGMenu.enabled = !DEBUGMenu.enabled;
    }

    public void ToggleGunInfo()
    {
        GunInfo.enabled = !GunInfo.enabled;
    }
}
