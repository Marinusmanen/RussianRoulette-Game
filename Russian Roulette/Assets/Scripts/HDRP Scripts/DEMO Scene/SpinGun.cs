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
}

    //public void GunPickUp()
    //{
    //    if (rb == null)
    //        rb = GetComponent<Rigidbody>();

    //    if (GunInHand == null)
    //    {
    //        Debug.LogError("GunInHand is niet toegewezen!");
    //        return;
    //    }

    //    // Animator uitschakelen zodat die geen controle meer heeft over de transform
    //    Animator animator = GetComponent<Animator>();
    //    if (animator != null)
    //    {
    //        animator.enabled = false;
    //        Debug.Log("Animator uitgeschakeld op: " + gameObject.name);
    //    }

    //    rb.linearVelocity = Vector3.zero;
    //    rb.angularVelocity = Vector3.zero;
    //    rb.isKinematic = true;

    //    transform.parent = null;
    //    transform.SetPositionAndRotation(GunInHand.position, GunInHand.rotation);
    //    transform.SetParent(GunInHand);

    //    InHand = true;

    //    Debug.Log("Gameobject opgepakt en juist geplaatst.");

    //}



