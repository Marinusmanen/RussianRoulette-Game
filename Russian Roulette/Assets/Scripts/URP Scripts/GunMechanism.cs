using System.Collections.Generic;
using UnityEngine;

public class GunMechanism : MonoBehaviour
{
    public GameObject[] bulletVisuals; // Array van de bullets

    private List<int> chamberIndices = new List<int> { 0, 1, 2, 3, 4, 5 }; // 6 chambers
    [SerializeField] List<int> loadedChamberIndices = new List<int>(); // Index van chambers met bullets

    private int currentChamberIndex = 0; // Huidige chamber met bullets

    public static GunMechanism Instance; // Singleton

    private void Awake()
    {
        // Singleton logic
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
        // 2 random chambers met bullets laden
        int firstBulletIndex = GetRandomChamber();
        int secondBulletIndex = GetRandomChamber();

        // Opslaan van de geladen chambers
        loadedChamberIndices = new List<int> { firstBulletIndex, secondBulletIndex };

        // SetActive van bullet objecten
        for (int i = 0; i < bulletVisuals.Length; i++)
        {
            bulletVisuals[i].SetActive(loadedChamberIndices.Contains(i));
        }

        Debug.Log("Loaded bullets into chambers: " + string.Join(", ", loadedChamberIndices));
    }

    void Update()
    {
        // Checken of de gun in de hand is
        if (SpinGun.Instance != null && SpinGun.Instance.InHand)
        {
            Debug.Log("Gun is in hand, ready to fire...");

            if (Input.GetMouseButtonDown(0))
            {
                FireGun();
            }
        }
    }

    void FireGun()
    {
        Debug.Log("Firing chamber " + currentChamberIndex);

        bool hasBullet = loadedChamberIndices.Contains(currentChamberIndex);

        if (hasBullet)
        {
            Debug.Log("BANG! Bullet fired.");

            // verwijder de bullet van de chamber
            loadedChamberIndices.Remove(currentChamberIndex);
        }
        else
        {
            Debug.Log("Click. No bullet.");
        }

        // Ga door naar de volgende chamber
        currentChamberIndex = (currentChamberIndex + 1) % 6;
    }

    // Helper functie om een random chamber index te krijgen
    int GetRandomChamber()
    {
        int randomIndex = Random.Range(0, chamberIndices.Count);
        int chosenChamber = chamberIndices[randomIndex];
        chamberIndices.RemoveAt(randomIndex); // Vermijd dat dezelfde chamber nogmaals wordt gekozen
        return chosenChamber;
    }
}

