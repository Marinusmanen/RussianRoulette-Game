using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]

//Dit script moet op de gun (ROTATIE AXIS MOET IN HET MIDEEN VAN DE GUN!!!)
public class SpinGun : MonoBehaviour
{
    public float RotatePower;
    public float StopPower;

    private Rigidbody rb;
    private bool isRotating = false;
    public bool hasStarted = false;
    private float timer;
    private Animator animator;

    public bool InHand;

    //public GameManager gameManager;
    [SerializeField] Transform GunInHand;

    public static SpinGun Instance;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Blijf bestaan tussen scenes
        }
        else
        {
            Destroy(gameObject); // Verwijder duplicaten
        }
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
        animator.enabled = false; //disable animator to prevent conflicts
    }

    //Singleton Herstel Restart Game
    public void ResetSpinGun()
    {
        //stop alles
        isRotating = false;
        hasStarted = false;
        timer = 0f;

        //reset Rigidbody positie en rotatie
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.rotation = Quaternion.Euler(0, 0, -90); // Default rotatie
            transform.position = GunInHand != null ? GunInHand.position : Vector3.zero;
        }

        InHand = false;
    }


    public void StartRotate()
    {
        //DIT ALS EERSTE AANROEPEN VOOR SPINNING!!

        // Altijd de Rigidbody ophalen vanaf de root object
        if (rb == null)
        {
            rb = GetComponentInParent<Rigidbody>(); // <== belangrijk
            if (rb == null)
            {
                Debug.LogError("StartRotate: Geen Rigidbody gevonden in parent chain van " + gameObject.name);
                return;
            }
        }

        hasStarted = true;
        Debug.Log("Startrotate is called");
        Debug.Log("has started = " + hasStarted);

        float randomYRotation = UnityEngine.Random.Range(0f, 360f);
        transform.rotation = Quaternion.Euler(0, randomYRotation, -90);
        transform.position = new Vector3(2.597f, 0.8479f, 0.554f);

        Rotate();
    }

    void FixedUpdate()
    {
        if (!hasStarted || rb == null) return;

        Vector3 angVel = rb.angularVelocity;

        // alleen Y-rotatie behouden
        angVel = new Vector3(0, angVel.y, 0);

        if (Mathf.Abs(angVel.y) > 0f)
        {
            // afremmen gun
            angVel.y = Mathf.MoveTowards(angVel.y, 0f, StopPower * Time.deltaTime);

            rb.angularVelocity = angVel;
        }

        if (Mathf.Approximately(rb.angularVelocity.y, 0f) && isRotating)
        {
            timer += Time.deltaTime;

            if (timer >= 0.5f)
            {
                ChoosePlayer();
                timer = 0;
            }
        }
    }

    public void Rotate()
    {
        if (!isRotating)
        {
            if (rb == null)
            {
                Debug.LogError("Rigidbody is null. Ensure the Rigidbody component is attached to the GameObject.");
                return;
            }

            if (RotatePower <= 0)
            {
                Debug.LogError("RotatePower is not set or is too low. Set a positive value in the Inspector.");
                return;
            }

            isRotating = true;
            rb.AddTorque(Vector3.up * RotatePower, ForceMode.VelocityChange);
            Debug.Log("Torque applied: " + (Vector3.up * RotatePower));
        }
    }

    private void ChoosePlayer()
    {
        float rotationY = transform.eulerAngles.y;

        if (rotationY > 0 && rotationY <= 180)
        {
            Debug.Log("Player is chosen");
            GunMechanism.Instance.Gunstate = GunMechanism.GunState.PlayerTurn;
            FadeEffect.Instance.ShowImage1();
            hasStarted = false;
        }
        else if (rotationY >180 && rotationY < 360)
        {
            Debug.Log("Enemy is chosen");
            GunMechanism.Instance.Gunstate = GunMechanism.GunState.Enemyturn;
            FadeEffect.Instance.ShowImage2();
            hasStarted = false;
        }

        isRotating = false;
    }

    //called in animation (Event)
    public void DisableAnimator()
    {
        animator.enabled = false; //disable animator to prevent conflicts
    }
}