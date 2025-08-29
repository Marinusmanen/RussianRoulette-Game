using UnityEngine;
using System.Collections.Generic;

public class CardsDispence : MonoBehaviour
{
    ////player lives
    //public int playerlives = 3;
    //public int enemylives = 3;
    //[SerializeField] TMP_Text PlayerLives;
    //[SerializeField] TMP_Text EnemyLives;

    //cards
    public GameObject[] powerUpCards;
    public int numberOfCardsToSpawn = 3;
    public Transform cardSpawnPointPlayer;
    public Transform cardSpawnPointEnemy;
    //[SerializeField] private float slideDistance = 5f;
    [SerializeField] private float StartPosition = 0f;

    //placed card lijst
    private List<GameObject> spawnedCards = new List<GameObject>();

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

    void SpawnRandomPowerUpCards()
    {
        if (powerUpCards.Length < 1 || cardSpawnPointPlayer == null) return;

        foreach (var card in spawnedCards)
        {
            if (card != null) Destroy(card);
        }
        spawnedCards.Clear();

        //1st set of cards
        for (int i = 0; i < numberOfCardsToSpawn; i++)
        {
            float spacing = 0.10f;
            Vector3 offset = new Vector3(i * -0.15f, 0, i * spacing);

            Vector3 spawnPosition = cardSpawnPointPlayer.position + new Vector3(StartPosition, 0f, i * 0f);
            int randomIndex = Random.Range(0, powerUpCards.Length);
            GameObject card = Instantiate(powerUpCards[randomIndex], spawnPosition + offset, cardSpawnPointPlayer.transform.rotation);
            spawnedCards.Add(card);
            //SlideCard(card, i, true, 3.5f);
        }

        //2nd set of cards
        for (int i = 0; i < numberOfCardsToSpawn; i++)
        {
            Vector3 spawnPosition = cardSpawnPointEnemy.position + new Vector3(StartPosition, 0f, i * 0f);
            int randomIndex = Random.Range(0, powerUpCards.Length);
            GameObject card = Instantiate(powerUpCards[randomIndex], spawnPosition, cardSpawnPointEnemy.transform.rotation);
            spawnedCards.Add(card);
            //SlideCard(card, i, false, 3.5f);
        }
    }
}
