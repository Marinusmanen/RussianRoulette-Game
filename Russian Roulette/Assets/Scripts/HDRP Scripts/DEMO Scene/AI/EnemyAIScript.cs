using System.Collections.Generic;
using UnityEngine;

// Menselijke AI
// Werkt samen met GunMechanism.Fire() en GunMechanism.OnShot.
// Volledig aanpasbaar!!
public class EnemyAIScript : MonoBehaviour
{
    private enum EnemyState { Idle, PickupGun, Deciding, ShootSelf, ShootPlayer, Death, GlockGun, ReturningGun }
    [SerializeField] private EnemyState enemyState;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private GunMechanism gun;
    [SerializeField] private PickupGun pickupGun;
    [SerializeField] private CardsDispence cardsDispence;
    [SerializeField] private Dodge DodgeScript;

    [Header("Tempo & Feel")]
    [SerializeField] private Vector2 thinkTimeRange = new Vector2(3.0f, 4.0f);
    [SerializeField, Tooltip("Kans dat de AI 'de tel kwijtraakt' per beurt")]
    private float loseCountChance = 0.18f;
    [SerializeField, Tooltip("Kans dat hij gewoon random kiest (impuls)")]
    private float randomChoiceChance = 0.10f;

    [Header("Menselijke fouten")]
    [SerializeField, Tooltip("0 = perfect tellen, 1 = sterke vergeetachtigheid")]
    private float misrememberStrength = 0.30f;
    [SerializeField, Tooltip("Maximaal hoeveel schoten hij mis-telt wanneer hij de tel kwijtraakt")]
    private int maxShotMiscount = 1;
    [SerializeField, Tooltip("Met deze kans corrigeert hij zijn bullet telling met 1 (verkeerd onthouden)")]
    private float miscountBulletChance = 0.25f;

    [Header("Speelstijl")]
    [SerializeField, Tooltip("> 0.5 = agressiever (eerder speler schieten bij hoge kogelkans)")]
    private float aggressiveness = 0.60f;
    [SerializeField, Tooltip("Bij kogelkans onder deze drempel durft hij eerder zichzelf te schieten")]
    private float selfRiskThreshold = 0.28f;

    //interne state
    private float stateTimer;
    private System.Random rng;

    //AI-belangrijke counters
    private int pullsSinceLoad;           // aantal beurten (schotpogingen) sinds reload (of begin)
    private int bulletsHeardFired;        // aantal knallen waargenomen
    private int clicksHeard;              // aantal clicks waargenomen
    private int initialBullets;           // beginwaarde (van de gun), aangenomen bekend
    private bool lastShotWasBullet;

    private bool CheckDecideAnim;

    void Start()
    {
        enemyState = EnemyState.Idle;
        if (!animator) animator = GetComponent<Animator>();

        rng = new System.Random();

        //init (begin) kennis
        if (gun != null)
        {
            initialBullets = gun.BulletsInitiallyLoaded;
            pullsSinceLoad = 0;
            bulletsHeardFired = 0;
            clicksHeard = 0;

            //weet elk shot die is afgevuurd
            gun.OnShot += OnAnyShot;
        }
    }

    void OnDestroy()
    {
        if (gun != null) gun.OnShot -= OnAnyShot;
    }

    void Update()
    {
        //timer voor als state verandert mag worden
        if (stateTimer > 0f)
        {
            stateTimer -= Time.deltaTime;
            if (stateTimer > 0f) return;
        }

        //na de timer voer een state uit.
        switch (enemyState)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.PickupGun:
                //VERANDER NAAR DEZE STATE ALS ENEMY AAN DE BEURT IS (START)
                PickUpGun();
                break;
            case EnemyState.Deciding:
                Deciding();
                break;
            case EnemyState.ShootSelf:
                //ShootSelf();
                //DEBUG
                ShootPlayer();
                break;
            case EnemyState.ShootPlayer:
                ShootPlayer();
                break;
            case EnemyState.Death:
                Death();
                break;
            case EnemyState.GlockGun:
                GlockGun();
                break;
            case EnemyState.ReturningGun:
                ReturningGun();
                break;
        }

        //Als enemy aan de beurt is en idle is, dan de gun pakken
        if (gun != null && gun.Gunstate == GunMechanism.GunState.Enemyturn && enemyState == EnemyState.Idle)
        {
            ChangeState(EnemyState.PickupGun);
        }
    }

    private void ChangeState(EnemyState newState, float delay = 0f)
    {
        enemyState = newState;
        stateTimer = delay;
    }

    private void Idle()
    {
        //dit herhaald zich
        if (animator)
        {
            animator.SetTrigger("State_Idle");
        }
    }

    private void PickUpGun()
    {
        ResetTriggers();

        if (animator) animator.SetTrigger("State_Idle");
        if (animator) animator.SetTrigger("Idle_Pickup");

        pickupGun.gunPickedUp = PickupGun.GunPickedUp.Enemy;

        //verander naar beslissen
        ChangeState(EnemyState.Deciding, RandomRange(thinkTimeRange.x, thinkTimeRange.y));
    }

    public void Decide()
    {
        if (animator) animator.SetTrigger("Pickup_Decide");

        CheckDecideAnim = false;

        ChangeState(EnemyState.Deciding, RandomRange(thinkTimeRange.x, thinkTimeRange.y));
    }

    private void Deciding()
    {
        Debug.Log("Enemy is Deciding");

        //random kiezen (impuls)
        if (RandomValue() < randomChoiceChance)
        {
            bool shootPlayer = RandomValue() < 0.5f;
            ChangeState(shootPlayer ? EnemyState.ShootPlayer : EnemyState.ShootSelf, 2.0f);
            return;
        }

        //kansinschatting voor volgend schot
        int total = gun != null ? gun.TotalChambers : 6;

        //AI denkt te weten hoeveel schoten geweest zijn
        int truePulls = gun != null ? gun.CurrentChamberIndex : pullsSinceLoad;
        int pullsEstimate = truePulls;

        //AI raakt tell kwijt (soms) (maxShotMiscount)
        if (RandomValue() < loseCountChance)
        {
            int deltaPulls = rng.Next(-maxShotMiscount, maxShotMiscount + 1);
            pullsEstimate = Mathf.Clamp(truePulls + deltaPulls, 0, total - 1);
        }

        //resterende chambers (AI schatting)
        int remainingChambersEst = Mathf.Max(1, total - pullsEstimate);

        //bullets schatting start - gehoord + kleine miscount
        int estBullets = Mathf.Clamp(initialBullets - bulletsHeardFired, 0, total);
        if (RandomValue() < miscountBulletChance)
        {
            int deltaB = rng.Next(-1, 2); //-1 tot 2 miscount chmabers
            estBullets = Mathf.Clamp(estBullets + deltaB, 0, total);
        }

        //vergeet achtigheid huidige ronde
        float pExact = Mathf.Clamp01(remainingChambersEst > 0 ? (float)estBullets / remainingChambersEst : 1f);
        float pPrior = Mathf.Clamp01((float)initialBullets / total);
        float p = Mathf.Lerp(pExact, pPrior, Mathf.Clamp01(misrememberStrength));

        // mini-ruis
        p = Mathf.Clamp01(p + RandomRange(-0.05f, 0.05f));

        //beslissing shieten. p = hoog = schiet speler sneller / p = laag = schiet zichzelf
        bool choosePlayer;
        if (p < selfRiskThreshold)
        {
            choosePlayer = false; // self
        }
        else
        {
            //hoe hoger de kans, hoe sterker de drang om jou te kiezen
            float bias = Mathf.Lerp(0.5f, 0.9f, Mathf.InverseLerp(selfRiskThreshold, 1f, p));
            //agressiviteit duwt bias verder omhoog
            bias = Mathf.Lerp(bias, 1f, Mathf.Clamp01(aggressiveness - 0.5f) * 2f);
            choosePlayer = RandomValue() < bias;
        }

        ChangeState(choosePlayer ? EnemyState.ShootPlayer : EnemyState.ShootSelf, 2.0f);
    }

    private void DecideAnimOver()
    {
        //check of decide animatie voorbij is
        CheckDecideAnim = true;
    }

    private void ShootSelf()
    {
        //Animatie (Richt op zichzelf)
        if (!CheckDecideAnim) return;

        CheckDecideAnim = true;
        Debug.Log("Enemy SHoots Self");

        if (animator) animator.SetTrigger("Decide_Self");
    }

    private void ShootSelfResult()
    {
        //Resultaat Schiet op zichself (Wordt aangeroepen in animatie event)
        var result = gun != null ? gun.Fire() : default;

        if (result.bulletFired)
        {
            ChangeState(EnemyState.Death, 0.1f);
        }
        else
        {
            ChangeState(EnemyState.GlockGun, 0.1f);
        }
    }

    private void ShootPlayer()
    {
        //Animatie (Richt op speler)
        if (!CheckDecideAnim) return;

        CheckDecideAnim = true;
        Debug.Log("Enemy SHoots Player");

        if (animator) animator.SetTrigger("Decide_Player");
    }

    private void CheckIfPlayerHasDodgeCard()
    {
        var dispenser = cardsDispence;   // verwijzing naar je card spawner
        if (dispenser == null) return;

        // Haal de lijst op uit de dispenser
        List<GameObject> cards = dispenser.spawnedCards;
        if (cards == null || cards.Count == 0) return;


        int cardsToCheck = Mathf.Min(3, cards.Count);

        for (int i = 0; i < cardsToCheck; i++)
        {
            GameObject card = cards[i];
            if (card != null && card.CompareTag("Dodge"))
            {
                Debug.Log("Dodge found!");

                if (DodgeScript != null)
                {
                    DodgeScript.ChanceToUseDodge();
                    //pauzeer animatie tot dodge keuze is gemaakt
                    animator.speed = 0f;
                }
                else
                {
                    ShootPlayerResult();
                    DodgeScript?.DisableDodgeChoice();
                }

                return;
            }
        }

        // Geen dodge gevonden = normaal resultaat uitvoeren
        ShootPlayerResult();
    }

    public void ShootPlayerResult()
    {
        //herstel animatiesnelheid
        animator.speed = 1f;

        //Resultaat op speler schieten (Wordt aangeroepen in animatie event)
        var result = gun != null ? gun.Fire() : default;

        if (result.bulletFired)
        {
            GameManagerDEMO.Instance.GameOverScreen(GameManagerDEMO.Instance.Deathscreen);
        }
        else
        {
            ChangeState(EnemyState.ReturningGun, 1.5f);
        }
    }

    private void Death()
    {
        if (animator) animator.SetTrigger("Self_Shoot");
        //stop AI
        GameManagerDEMO.Instance.GameOverScreen(GameManagerDEMO.Instance.WinScreen);
    }

    private void GlockGun()
    {
        if (animator) animator.SetTrigger("Self_Glock");
        if (animator) animator.SetTrigger("Glock_Return");

        //Enemy is nogmaals
        ChangeState(EnemyState.PickupGun, 1.0f);
    }

    private void ReturningGun()
    {
        if (animator) animator.SetTrigger("Player_Return");

        //Speler zijn beurt
        gun.Gunstate = GunMechanism.GunState.PlayerTurn;
        pickupGun.ReturnGun();

        //einde beurt, terug naar idle (nieuwe ronde)
        ChangeState(EnemyState.Idle, RandomRange(2.0f, 3.0f));
    }

    //Wordt met events aangeroepen in de Animator!
    private void ResetTriggers()
    {
        //Reset alle Animator Triggers
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.type == AnimatorControllerParameterType.Trigger)
            {
                animator.ResetTrigger(parameter.name);
            }
        }
    }

    // Event callback van GunMechanism
    private void OnAnyShot(GunMechanism.ShotInfo info)
    {
        pullsSinceLoad++;
        lastShotWasBullet = info.bulletFired;

        if (info.bulletFired) bulletsHeardFired++;
        else clicksHeard++;

        //bij begin ronde, reset optioneel counters
        if (gun != null && info.chamberIndexAfter == 0)
        {
            //het model kan dingen vergeten
            pullsSinceLoad = 0;
            clicksHeard = 0;

            //een random kans dat AI shot count vergeet
            if (RandomValue() < 0.25f)
            {
                bulletsHeardFired = Mathf.Max(0, bulletsHeardFired - 1);
            }
        }
    }

    //helpers
    private float RandomValue() => (float)rng.NextDouble();
    private float RandomRange(float a, float b) => a + (float)rng.NextDouble() * (b - a);
}


