using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunMechanism : MonoBehaviour
{
    [Header("Gun Settings")]
    [Tooltip("EightChamber mode toggle (HardMode)")]
    public bool eightChamberMode = false;

    [Tooltip("Hoeveel bullets er geladen worden. 5 is max.")]
    [Range(1, 5)] public int bulletsToLoad = 2;

    [Header("References")]
    [Tooltip("De bullet prefabs, !!!8 maximaal!!!")]
    public GameObject[] bulletVisuals;

    [SerializeField] private Animator EnemyAnimator;

    [Tooltip("Images die aangeven waar de bullets zitten !!!Alleen Debug!!!")]
    public Image[] DebugBulletChecker;

    [Tooltip("Image die laat zien welke chamber er nu aanzet is !!Alleen Debug!!!")]
    public Image DebugCurrentChamber;

    [Tooltip("De state van de gun")]
    public enum GunState { PlayerTurn, Enemyturn, NoSpin, Deciding }
    public GunState Gunstate;

    [Header("Audio")]
    public AudioSource ShootAudio;
    public AudioSource GlockAudio;

    [Tooltip("ShotInfo -> AI")]
    [Serializable]
    public struct ShotInfo
    {
        public bool bulletFired;
        public int chamberIndexBefore;
        public int chamberIndexAfter;
        public int bulletsRemaining;
    }

    public event Action<ShotInfo> OnShot;

    public int TotalChambers => eightChamberMode ? 8 : 6;
    public int CurrentChamberIndex => currentChamberIndex;
    public int BulletsRemaining => loadedChamberIndices.Count;
    public int BulletsInitiallyLoaded => Mathf.Clamp(bulletsToLoad, 1, TotalChambers);

    private readonly List<int> chamberIndices = new List<int>();
    private readonly List<int> loadedChamberIndices = new List<int>();
    private int currentChamberIndex = 0;
    private PickupGun pickupGun;
    private RotateChamber6 rotateChamber6;

    //Y-posities per chamber (0 t/m 7) (DEBUG UI)
    private readonly float[] chamberYPositions = new float[]
    {
        123.2f,   // chamber 0
        97.3f,    // chamber 1
        70.4f,    // chamber 2
        42.4f,    // chamber 3
        14.6f,    // chamber 4
        -13.6f,   // chamber 5
        -68.1f,   // chamber 6
        -98.9f    // chamber 7
    };

    public static GunMechanism Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //Singleton Herstel Restart Game
    public void ResetGun()
    {
        //herstel bullets
        LoadChambers();

        //reset chamber index
        currentChamberIndex = 0;
        UpdateChamberIndicator();

        //reset state
        Gunstate = GunState.NoSpin;
    }


    void Start()
    {
        LoadChambers();
        UpdateChamberIndicator(); // pijltje meteen goed zetten
        Gunstate = GunState.NoSpin;

        pickupGun = GetComponentInParent<PickupGun>();
        rotateChamber6 = GetComponentInChildren<RotateChamber6>();
    }

    void Update()
    {
        //randomize bullets (debug)
        if (Input.GetKeyDown(KeyCode.F2))
        {
            Debug.Log("Re-randomizing chambers (Debug F2)...");
            LoadChambers();
        }

        //Speler kan schieten
        if (pickupGun != null && pickupGun.gunPickedUp == PickupGun.GunPickedUp.Player && pickupGun.gunShot == PickupGun.GunShot.NotShot)
        {
            if (Input.GetKeyDown(KeyCode.F3)) // Schiet op enemy
            {
                pickupGun.gunShot = PickupGun.GunShot.Shot;

                GunMechanism.ShotInfo info = Fire();

                if (info.bulletFired)
                {
                    EnemyAnimator.SetTrigger("Idle_Death");
                    GameManagerDEMO.Instance.GameOverScreen(GameManagerDEMO.Instance.WinScreen);
                }
                else
                {
                    pickupGun.ReturnGun();
                    Gunstate = GunState.Enemyturn;
                    pickupGun.gunShot = PickupGun.GunShot.NotShot;
                }
            }

            if (Input.GetKeyDown(KeyCode.F4)) // Schiet op zichzelf
            {
                pickupGun.gunShot = PickupGun.GunShot.Shot;

                GunMechanism.ShotInfo info = Fire();

                if (info.bulletFired)
                {
                    GameManagerDEMO.Instance.GameOverScreen(GameManagerDEMO.Instance.Deathscreen);
                }
                else
                {
                    Gunstate = GunState.PlayerTurn;
                    pickupGun.gunShot = PickupGun.GunShot.NotShot;
                }
            }
        }

        switch (Gunstate)
        {
            case GunState.PlayerTurn:
                //Beurt Speler
                break;
            case GunState.Enemyturn:
                //Beurt Enemy
                break;
            case GunState.NoSpin:
                // Niks doen
                break;
            case GunState.Deciding:
                // Spinning
                break;
        }
    }

    public void LoadChambers()
    {
        int totalChambers = TotalChambers;

        chamberIndices.Clear();
        for (int i = 0; i < totalChambers; i++)
            chamberIndices.Add(i);

        int loadCount = Mathf.Clamp(bulletsToLoad, 1, totalChambers);

        loadedChamberIndices.Clear();
        for (int i = 0; i < loadCount; i++)
        {
            int chamber = GetRandomChamber();
            loadedChamberIndices.Add(chamber);
        }

        //3D bullets
        for (int i = 0; i < bulletVisuals.Length; i++)
        {
            bool active = i < totalChambers && loadedChamberIndices.Contains(i);
            bulletVisuals[i].SetActive(active);
        }

        //UI bullets
        for (int i = 0; i < DebugBulletChecker.Length; i++)
        {
            bool active = i < totalChambers && loadedChamberIndices.Contains(i);
            DebugBulletChecker[i].enabled = active;
        }

        currentChamberIndex = 0;
        UpdateChamberIndicator();

        Debug.Log("Loaded bullets into chambers: " + string.Join(", ", loadedChamberIndices));
    }

    //Shot info voor AI en Speler
    public ShotInfo Fire()
    {
        int totalChambers = TotalChambers;

        int before = currentChamberIndex;
        bool fired = false;
        rotateChamber6.RotateChamber6Logic();

        Debug.Log("Firing chamber " + before);

        if (loadedChamberIndices.Contains(before))
        {
            fired = true;
            loadedChamberIndices.Remove(before);

            if (before < bulletVisuals.Length) bulletVisuals[before].SetActive(false);
            if (before < DebugBulletChecker.Length) DebugBulletChecker[before].enabled = false;

            if (ShootAudio != null) ShootAudio.Play();
        }
        else
        {
            if (GlockAudio != null) GlockAudio.Play();
        }

        currentChamberIndex = (currentChamberIndex + 1) % totalChambers;
        UpdateChamberIndicator();

        var info = new ShotInfo
        {
            bulletFired = fired,
            chamberIndexBefore = before,
            chamberIndexAfter = currentChamberIndex,
            bulletsRemaining = loadedChamberIndices.Count
        };

        OnShot?.Invoke(info);
        return info;
    }

    private void UpdateChamberIndicator()
    {
        if (DebugCurrentChamber == null) return;

        float yPos = chamberYPositions[currentChamberIndex];

        Vector3 newPos = DebugCurrentChamber.rectTransform.localPosition;
        newPos.y = yPos;
        DebugCurrentChamber.rectTransform.localPosition = newPos;
    }

    private int GetRandomChamber()
    {
        int randomIndex = UnityEngine.Random.Range(0, chamberIndices.Count);
        int chosenChamber = chamberIndices[randomIndex];
        chamberIndices.RemoveAt(randomIndex);
        return chosenChamber;
    }

    //Voor als nodig, Een bullet toevoegen aan de huidige kamer.
    public void AddBulletToChamber(int chamberIndex)
    {
        if (!loadedChamberIndices.Contains(chamberIndex))
        {
            loadedChamberIndices.Add(chamberIndex);

            if (chamberIndex < bulletVisuals.Length)
                bulletVisuals[chamberIndex].SetActive(true);

            if (chamberIndex < DebugBulletChecker.Length)
                DebugBulletChecker[chamberIndex].enabled = true;
        }
    }

}





