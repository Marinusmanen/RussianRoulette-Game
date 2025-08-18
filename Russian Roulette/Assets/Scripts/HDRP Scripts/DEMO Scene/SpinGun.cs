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
        // Altijd de Rigidbody ophalen vanaf de root object
        if (rb == null)
        {
            rb = GetComponentInParent<Rigidbody>(); // <== belangrijk
            if (rb == null)
            {
                //Debug.LogError("StartRotate: Geen Rigidbody gevonden in parent chain van " + gameObject.name);
                return;
            }
        }

        hasStarted = true;
        Debug.Log("Startrotate is called");
        Debug.Log("has started = " + hasStarted);

        float randomYRotation = UnityEngine.Random.Range(0f, 360f);
        transform.rotation = Quaternion.Euler(0, randomYRotation, 0);
        //transform.position = new Vector3(2, 1, 1);

        Rotate();
    }

    void FixedUpdate()
    {
        if (!hasStarted || rb == null) return;

        if (rb.angularVelocity.magnitude > 0)
            {
                rb.angularVelocity -= Vector3.one * StopPower * Time.deltaTime;

                if (rb.angularVelocity.magnitude < 0.1f)
                {
                    rb.angularVelocity = Vector3.zero;
                }
                else
                {
                    rb.angularVelocity = Vector3.ClampMagnitude(rb.angularVelocity, 1440);
                }
            }

            if (rb.angularVelocity.magnitude == 0 && isRotating)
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
        //DIT ALS EERSTE AANROEPEN VOOR SPINNING!!

        if (!isRotating)
        {
            /*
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
            */
            isRotating = true;
            rb.AddTorque(Vector3.up * RotatePower, ForceMode.Impulse);
            Debug.Log("Torque applied: " + (Vector3.up * RotatePower));
        }
    }

    private void ChoosePlayer()
    {
        float rotationY = transform.eulerAngles.y;

        if (rotationY > 90 && rotationY <= 270)
        {
            //Debug.Log("Player is chosen");
            GameManager.Instance.PlayerChosen = true;
            hasStarted = false;
        }
        else if (rotationY > 0 && rotationY <= 90 || rotationY > 270 && rotationY < 360)
        {
            //Debug.Log("Enemy is chosen");
            GameManager.Instance.EnemyChosen = true;
            hasStarted = false;
        }

        isRotating = false;
    }
    public void GunPickUp()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (GunInHand == null)
        {
            Debug.LogError("GunInHand is niet toegewezen!");
            return;
        }

        // Animator uitschakelen zodat die geen controle meer heeft over de transform
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.enabled = false;
            Debug.Log("Animator uitgeschakeld op: " + gameObject.name);
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        transform.parent = null;
        transform.SetPositionAndRotation(GunInHand.position, GunInHand.rotation);
        transform.SetParent(GunInHand);

        InHand = true;

        Debug.Log("Gameobject opgepakt en juist geplaatst.");

    }

}



