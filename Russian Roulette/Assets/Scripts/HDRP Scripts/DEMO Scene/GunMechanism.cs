using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunMechanism : MonoBehaviour
{
    [Header("Gun Settings")]
    [Tooltip("EightChamber mode toggle (HardMode)")]
    public bool eightChamberMode = false;
    [Tooltip("Hoeveel bulets er geladen worden. 5 is max.")]
    [Range(1, 5)] public int bulletsToLoad = 2;

    [Header("References")]
    [Tooltip("De bullet prefabs, !!!8 maximaal!!!")]
    public GameObject[] bulletVisuals;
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

    private List<int> chamberIndices = new List<int>();
    private List<int> loadedChamberIndices = new List<int>();
    private int currentChamberIndex = 0;
    private PickupGun pickupGun;

    //Vaste Y-posities per chamber (0 t/m 7)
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

    void Start()
    {
        LoadChambers();
        UpdateChamberIndicator(); // pijltje meteen goed zetten
        Gunstate = GunState.NoSpin;

        pickupGun = GetComponentInParent<PickupGun>();
    }

    void Update()
    {
        //randomize bullets
        if (Input.GetKeyDown(KeyCode.F2))
        {
            Debug.Log("Re-randomizing chambers (Debug F2)...");
            LoadChambers();
        }

        //shoot gun
        if (Input.GetKeyDown(KeyCode.F3) && pickupGun.gunPickedUp == PickupGun.GunPickedUp.Player && pickupGun.gunShot == PickupGun.GunShot.NotShot)
        {
            FireGun();
            pickupGun.gunShot = PickupGun.GunShot.Shot;
        }

        switch (Gunstate)
        {
            case GunState.PlayerTurn:
                PlayerTurn();
                break;
            case GunState.Enemyturn:
                EnemyTurn();
                break;
            case GunState.NoSpin:
                // Niks doen
                break;
            case GunState.Deciding:
                // Spinning
            break;
        }
    }

    void LoadChambers()
    {
        int totalChambers = eightChamberMode ? 8 : 6;

        chamberIndices.Clear();
        for (int i = 0; i < totalChambers; i++)
        {
            chamberIndices.Add(i);
        }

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

    void FireGun()
    {
        int totalChambers = eightChamberMode ? 8 : 6;

        Debug.Log("Firing chamber " + currentChamberIndex);

        if (loadedChamberIndices.Contains(currentChamberIndex))
        {
            Debug.Log("BANG! Bullet fired.");
            loadedChamberIndices.Remove(currentChamberIndex);
            bulletVisuals[currentChamberIndex].SetActive(false);
            DebugBulletChecker[currentChamberIndex].enabled = false;

            ShootAudio.Play();
        }
        else
        {
            Debug.Log("Click. No bullet.");
            GlockAudio.Play();
        }

        currentChamberIndex = (currentChamberIndex + 1) % totalChambers;
        UpdateChamberIndicator();
    }

    void UpdateChamberIndicator()
    {
        if (DebugCurrentChamber == null) return;

        float yPos = chamberYPositions[currentChamberIndex];

        Vector3 newPos = DebugCurrentChamber.rectTransform.localPosition;
        newPos.y = yPos;
        DebugCurrentChamber.rectTransform.localPosition = newPos;
    }

    int GetRandomChamber()
    {
        int randomIndex = Random.Range(0, chamberIndices.Count);
        int chosenChamber = chamberIndices[randomIndex];
        chamberIndices.RemoveAt(randomIndex);
        return chosenChamber;
    }
    void PlayerTurn()
    {
        // Player turn logic here
    }
    void EnemyTurn()
    {
        // Enemy turn logic here
    }
}




