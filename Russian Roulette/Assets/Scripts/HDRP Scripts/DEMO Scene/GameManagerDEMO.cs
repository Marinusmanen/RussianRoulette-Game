using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagerDEMO : MonoBehaviour
{
    public static GameManagerDEMO Instance;

    public PickupGun pickupGun;

    public Canvas DEBUGMenu;
    public Canvas GunInfo;

    public Canvas WinScreen;
    public Canvas Deathscreen;

    public TMP_Text F1Info;
    public TMP_Text F3Info;
    public TMP_Text F4Info;

    public bool GameOver = false;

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
        F4Info.enabled = false;

        WinScreen.gameObject.SetActive(true);
        Deathscreen.gameObject.SetActive(true);

        WinScreen.enabled = false;
        Deathscreen.enabled = false;

        GameOver = false;
    }

    void Update()
    {
        if (GameOver) return;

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
            F4Info.enabled = true;
        }
        else
        {
            F3Info.enabled = false;
            F4Info.enabled = false;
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

    public void GameOverPlayer()
    {
        GameOver = true;

        DEBUGMenu.enabled = false;
        GunInfo.enabled = false;

        Deathscreen.enabled = true;
    }

    public void GameOverEnemy()
    {
        GameOver = true;

        DEBUGMenu.enabled = false;
        GunInfo.enabled = false;

        WinScreen.enabled = true;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("DEMO DEV");
    }
}
