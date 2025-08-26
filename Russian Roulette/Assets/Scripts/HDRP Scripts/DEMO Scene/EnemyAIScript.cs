using UnityEngine;

// Menselijke AI
// Werkt samen met GunMechanism.Fire() en GunMechanism.OnShot.
// Volledig aanpasbaar!!
public class EnemyAIScript : MonoBehaviour
{
    private enum EnemyState { Idle, PickupGun, Deciding, ShootSelf, ShootPlayer, Death, ReturningGun }
    [SerializeField] private EnemyState enemyState;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private GunMechanism gun;
    [SerializeField] private PickupGun pickupGun;

    [Header("Tempo & Feel")]
    [SerializeField] private Vector2 thinkTimeRange = new Vector2(1.4f, 3.0f);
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
        switch (enemyState)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.PickupGun:
                PickUpGun();
                break;
            case EnemyState.Deciding:
                Deciding();
                break;
            case EnemyState.ShootSelf:
                ShootSelf();
                break;
            case EnemyState.ShootPlayer:
                ShootPlayer();
                break;
            case EnemyState.Death:
                Death();
                break;
            case EnemyState.ReturningGun:
                ReturningGun();
                break;
        }

        if(gun.Gunstate == GunMechanism.GunState.Enemyturn)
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
        //ROEP DIT AAN ALS ENEMY AAN DE BEURT IS!!!
        if (animator) animator.SetTrigger("Idle_Pickup");
        //if (animator) animator.ResetTrigger("State_Idle");

        pickupGun.gunPickedUp = PickupGun.GunPickedUp.Enemy;
    }

    public void Decide()
    {
        if (animator) animator.ResetTrigger("Idle_Pickup");
        if (animator) animator.SetTrigger("Pickup_Decide");

        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            // “nadenken”
            ChangeState(EnemyState.Deciding, RandomRange(thinkTimeRange.x, thinkTimeRange.y));
        }
    }

    private void Deciding()
    {
        //if (animator) animator.SetTrigger("State_Think");

        stateTimer -= Time.deltaTime;
        if (stateTimer > 0f) return;

        //random kiezen (impuls)
        if (RandomValue() < randomChoiceChance)
        {
            bool shootPlayer = RandomValue() < 0.5f;
            ChangeState(shootPlayer ? EnemyState.ShootPlayer : EnemyState.ShootSelf, RandomRange(0.2f, 0.6f));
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

        ChangeState(choosePlayer ? EnemyState.ShootPlayer : EnemyState.ShootSelf, RandomRange(0.2f, 0.6f));
    }

    private void ShootSelf()
    {
        if (animator) animator.SetTrigger("Decide_Self");
        if (animator) animator.ResetTrigger("Pickup_Decide");

        //Schiet op zichself
        var result = gun != null ? gun.Fire() : default;

        if (result.bulletFired)
        {
            ChangeState(EnemyState.Death, 0.6f);
        }
        else
        {
            ChangeState(EnemyState.ReturningGun, 0.9f);
        }
    }

    private void ShootPlayer()
    {
        if (animator) animator.SetTrigger("State_ShootPlayer");

        var result = gun != null ? gun.Fire() : default;

        //Logica Speler dood

        ChangeState(EnemyState.ReturningGun, 0.9f);
    }

    private void Death()
    {
        if (animator) animator.SetTrigger("State_Death");
        //stop AI
    }

    private void ReturningGun()
    {
        if (animator) animator.SetTrigger("State_ReturnGun");

        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f)
        {
            //einde beurt, terug naar idle (nieuwe ronde)
            ChangeState(EnemyState.Idle, RandomRange(0.8f, 1.4f));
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

