using System.Collections.Generic;
using UnityEngine;

public class GunMechanism : MonoBehaviour
{
    [Header("Gun Settings")]
    public bool eightChamberMode = false; // Schakel tussen 6 of 8 chambers
    [Range(1, 5)] public int bulletsToLoad = 2; // Hoeveel kogels worden geladen

    [Header("References")]
    public GameObject[] bulletVisuals; // Array van bullet prefabs (kan 6 of 8 zijn, of meer)

    private List<int> chamberIndices = new List<int>();
    private List<int> loadedChamberIndices = new List<int>();
    private int currentChamberIndex = 0;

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
        LoadChambers(); // bij start meteen laden
    }

    void Update()
    {
        //DEBUG: met F2 opnieuw randomizen
        if (Input.GetKeyDown(KeyCode.F2))
        {
            Debug.Log("Re-randomizing chambers (Debug F2)...");
            LoadChambers();
        }

        if (SpinGun.Instance != null && SpinGun.Instance.InHand)
        {
            if (Input.GetMouseButtonDown(0))
            {
                FireGun();
            }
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

        for (int i = 0; i < bulletVisuals.Length; i++)
        {
            bool active = i < totalChambers && loadedChamberIndices.Contains(i);
            bulletVisuals[i].SetActive(active);
        }

        currentChamberIndex = 0; // reset naar begin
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
        }
        else
        {
            Debug.Log("Click. No bullet.");
        }

        currentChamberIndex = (currentChamberIndex + 1) % totalChambers;
    }

    int GetRandomChamber()
    {
        int randomIndex = Random.Range(0, chamberIndices.Count);
        int chosenChamber = chamberIndices[randomIndex];
        chamberIndices.RemoveAt(randomIndex);
        return chosenChamber;
    }
}


