using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;

public class CardsDispence : MonoBehaviour
{
    //player lives
    public int playerlives = 3;
    public int enemylives = 3;
    [SerializeField] TMP_Text PlayerLives;
    [SerializeField] TMP_Text EnemyLives;

    //cards
    public GameObject[] powerUpCards;
    public int numberOfCardsToSpawn = 3;
    public Transform cardSpawnPoint;
    [SerializeField] private float slideDistance = 5f;
    [SerializeField] private float StartPosition = 0f;

    //card hold
    public Transform CardsOnHands;
    private List<GameObject> spawnedCards = new List<GameObject>();

    public void Start()
    {
        PlayerLives.text = playerlives.ToString();
        EnemyLives.text = enemylives.ToString();

        SpawnRandomPowerUpCards();
    }

    void Update()
    {
        
    }

    void SpawnRandomPowerUpCards()
    {
        if (powerUpCards.Length < 1 || cardSpawnPoint == null) return;

        //positie plat
        Quaternion flatRotation = Quaternion.Euler(0f, 90f, 90f);

        //1st set of cards
        for (int i = 0; i < numberOfCardsToSpawn; i++)
        {
            Vector3 spawnPosition = cardSpawnPoint.position + new Vector3(StartPosition, 0f, i * 0f);
            int randomIndex = Random.Range(0, powerUpCards.Length);
            GameObject card = Instantiate(powerUpCards[randomIndex], spawnPosition, flatRotation);
            SlideCard(card, i, true, 3.5f);
            spawnedCards.Add(card);
        }

        //2nd set of cards
        for (int i = 0; i < numberOfCardsToSpawn; i++)
        {
            Vector3 spawnPosition = cardSpawnPoint.position + new Vector3(StartPosition, 0f, i * 0f);
            int randomIndex = Random.Range(0, powerUpCards.Length);
            GameObject card = Instantiate(powerUpCards[randomIndex], spawnPosition, flatRotation);
            SlideCard(card, i, false, 3.5f);
            spawnedCards.Add(card);
        }
    }

    void SlideCard(GameObject card, int index, bool slideRight, float initialDelay)
    {
        // Calculate the target position for the card to slide to
        float slideDirection = slideRight ? slideDistance : -slideDistance;
        Vector3 targetPosition = cardSpawnPoint.position + new Vector3(0f, 0.17f, slideDirection); // Eindpunt op spawnPoint-lijn  

        // Animate the card moving up a little
        card.transform.DOMoveY(card.transform.position.y + 0.17f, 1f) // Move the card up a little
            .SetEase(Ease.InOutQuad)
            .SetDelay(initialDelay + 0.4f * index) // Add the initial delay
            .OnComplete(() => {
                // Animate the card sliding to the target position
                card.transform.DOMove(targetPosition, 1f)
                    .SetEase(Ease.InOutQuad);
            });
    }

    public void CardOnPlayer()
    {

        float spacing = 0.25f; // Adjust this value to set the spacing between cards
        for (int i = 0; i < numberOfCardsToSpawn; i++)
        {
            GameObject card = spawnedCards[i];
            Vector3 offset = new Vector3(i * spacing, 0, 0); // Adjust the offset based on the index
            card.transform.position = CardsOnHands.position + offset;
            card.transform.rotation = CardsOnHands.rotation;
        }
    }
}
