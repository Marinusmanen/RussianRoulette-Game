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
    public TMP_Text StatusInfo;

    private GunMechanism.GunState _lastState;

    public bool GameOver = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void ResetGame()
    {
        //canvas en text reset
        GameOver = false;

        DEBUGMenu.enabled = false;
        GunInfo.enabled = false;

        F1Info.enabled = true;
        F3Info.enabled = false;
        F4Info.enabled = false;

        WinScreen.gameObject.SetActive(true);
        Deathscreen.gameObject.SetActive(true);

        WinScreen.enabled = false;
        Deathscreen.enabled = false;

        //Gun info reset
        if (pickupGun != null)
        {
            pickupGun.gunPickedUp = PickupGun.GunPickedUp.Notpickedup;
            pickupGun.gunShot = PickupGun.GunShot.NotShot;
        }

        //Reset gunmechanism en spinGun
        if (GunMechanism.Instance != null) GunMechanism.Instance.ResetGun();
        if (SpinGun.Instance != null) SpinGun.Instance.ResetSpinGun();

        _lastState = GunMechanism.Instance != null ? GunMechanism.Instance.Gunstate : GunMechanism.GunState.NoSpin;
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
        F1Info.enabled = pickupGun.gunPickedUp == PickupGun.GunPickedUp.Notpickedup;

        bool canShoot = pickupGun.gunPickedUp == PickupGun.GunPickedUp.Player
                        && pickupGun.gunShot == PickupGun.GunShot.NotShot;

        F3Info.enabled = canShoot;
        F4Info.enabled = canShoot;

        if (Input.GetKeyDown(KeyCode.F11))
        {
            ToggleDEBUG();
        }

        if (Input.GetKeyDown(KeyCode.F12))
        {
            ToggleGunInfo();
        }

        var currentState = GunMechanism.Instance.Gunstate;

        if (currentState != _lastState)
        {
            StatusInfo.text = "Status: " + currentState.ToString();
            _lastState = currentState;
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

    public void GameOverScreen(Canvas screenToShow)
    {
        GameOver = true;

        DEBUGMenu.enabled = false;
        GunInfo.enabled = false;

        screenToShow.enabled = true;
    }


    public void RestartGame()
    {
        //reset singletons
        ResetGame();

        //laad de scene
        SceneManager.LoadScene("DEMO DEV");
    }
}
