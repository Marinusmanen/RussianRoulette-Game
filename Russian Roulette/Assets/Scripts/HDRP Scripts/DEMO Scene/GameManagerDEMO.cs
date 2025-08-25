using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManagerDEMO : MonoBehaviour
{
    public static GameManagerDEMO Instance;

    public PickupGun pickupGun;

    public Canvas DEBUGMenu;
    public Canvas GunInfo;

    public TMP_Text F1Info;
    public TMP_Text F3Info;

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

        F1Info.enabled = true;
        F3Info.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1) && pickupGun.gunPickedUp == PickupGun.GunPickedUp.Notpickedup)
        {
            GunMechanism.Instance.Gunstate = GunMechanism.GunState.Deciding;
            pickupGun.gunPickedUp = PickupGun.GunPickedUp.Notpickedup;
            pickupGun.gunShot = PickupGun.GunShot.NotShot;
            SpinGun.Instance.StartRotate();
        }

        //DEBUG TEXT
        if(pickupGun.gunPickedUp == PickupGun.GunPickedUp.Notpickedup)
        {
            F1Info.enabled = true;
        }
        else
        {
            F1Info.enabled = false;
        }

        if (pickupGun.gunPickedUp == PickupGun.GunPickedUp.Player && pickupGun.gunShot == PickupGun.GunShot.NotShot)
        {
            F3Info.enabled = true;
        }
        else
        {
            F3Info.enabled = false;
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
