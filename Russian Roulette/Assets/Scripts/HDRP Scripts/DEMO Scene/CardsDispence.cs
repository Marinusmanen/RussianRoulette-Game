using UnityEngine;
using System.Collections.Generic;
using TMPro;
using DG.Tweening;

public class CardsDispence : MonoBehaviour
{
    //cards
    public GameObject[] powerUpCards;
    public int numberOfCardsToSpawn = 3;
    public Transform cardSpawnPointPlayer;
    public Transform cardSpawnPointEnemy;
    [SerializeField] private float StartPosition = 0f;

    //Cards state
    public enum CardsState { CardBeingUsed, CardIdle, CardNotUsable }
    public CardsState CardsUseState;

    //placed card lijst
    private List<GameObject> spawnedCards = new List<GameObject>();

    //CardsInfo
    public TMP_Text InfoText;

    public void Start()
    {
        SpawnRandomPowerUpCards();
    }

    private void Update()
    {
        //Debug Reshuffle cards
        if (Input.GetKeyDown(KeyCode.F5))
        {
            SpawnRandomPowerUpCards();
        }
    }

    //SpawnCards logics
    void SpawnRandomPowerUpCards()
    {
        if (powerUpCards.Length < 1 || cardSpawnPointPlayer == null) return;

        foreach (var card in spawnedCards)
        {
            if (card != null) Destroy(card);
        }
        spawnedCards.Clear();

        //1st set of cards (Player)
        for (int i = 0; i < numberOfCardsToSpawn; i++)
        {
            float spacing = 0.10f;
            Vector3 offset = new Vector3(i * -0.15f, 0, i * spacing);

            Vector3 spawnPosition = cardSpawnPointPlayer.position + new Vector3(StartPosition, 0f, i * 0f);
            int randomIndex = Random.Range(0, powerUpCards.Length);
            GameObject card = Instantiate(powerUpCards[randomIndex], spawnPosition + offset, cardSpawnPointPlayer.transform.rotation);
            spawnedCards.Add(card);
        }

        //2nd set of cards (Enemy)
        for (int i = 0; i < numberOfCardsToSpawn; i++)
        {
            Vector3 spawnPosition = cardSpawnPointEnemy.position + new Vector3(StartPosition, 0f, i * 0f);
            int randomIndex = Random.Range(0, powerUpCards.Length);
            GameObject card = Instantiate(powerUpCards[randomIndex], spawnPosition, cardSpawnPointEnemy.transform.rotation);

            //Interactable component weghalen voor enemy kaarten (zodat player er niet mee kan interecten)
            Interactable interactable = card.GetComponentInChildren<Interactable>();
            if (interactable != null)
            {
                interactable.enabled = false;
            }

            spawnedCards.Add(card);
        }
    }

    //Card info Text display
    public void CardInfoDisplay(string info)
    {
        InfoText.text = info;
    }

    //MainCards Logics

    public void DefinitelyShot_Logic()
    {
        //Voegd een bullet toe aan de huidige kamer
        Debug.Log("DefinitelyShot has been interacted with");

        GunMechanism gun = GunMechanism.Instance;
        int chamber = gun.CurrentChamberIndex;

        if (gun.BulletsRemaining > 0 && gun.BulletsInitiallyLoaded > 0)
        {
            gun.AddBulletToChamber(chamber);
            Debug.Log($"Powerup ensured bullet in chamber {chamber}");
        }
        else
        {
            Debug.Log("No bullets were initially loaded, nothing to enforce.");
        }
    }

    public void DirectLook_Logic()
    {
        Debug.Log("DirectLook Has been interected with");
    }

    public void Dodge_Logic()
    {
        Debug.Log("Dodge Has been interected with");
    }

    public void ExtraCard_Logic()
    {
        Debug.Log("ExtraCard Has been interected with");
    }

    public void ExtraLife_Logic()
    {
        Debug.Log("ExtraLife Has been interected with");
    }

    public void Hint_Logic()
    {
        Debug.Log("Hint Has been interected with");
    }

    public void MissFire_Logic()
    {
        Debug.Log("MissFire Has been interected with");
    }

    public void Reload_Logic()
    {
        Debug.Log("Reload Has been interected with");
    }

    public void Remove_Logic()
    {
        Debug.Log("Remove Has been interected with");
    }

    public void Skip_Logic()
    {
        Debug.Log("Skip Has been interected with");
    }

    public void SpinTheMagazine_Logic()
    {
        Debug.Log("SpinTheMagazine Has been interected with");
    }
}
