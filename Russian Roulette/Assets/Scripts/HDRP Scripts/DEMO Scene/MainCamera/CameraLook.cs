using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CameraLook : MonoBehaviour
{
    [Tooltip("The rotation acceleration, in degrees / second")]
    [SerializeField] private Vector2 acceleration;
    [Tooltip("A multiplier to the input. Describes the maximum in degrees / second. To flip vertical rotation, set Y to a negative value")]
    [SerializeField] private Vector2 sensitivity;
    [Tooltip("The maximum angle from the horizon the player can rotate, in degrees")]
    [SerializeField] private float maxVerticalAngleFromHorizon;
    [Tooltip("The period to wait until resetting the input value. Set this as low as possible, Without encountering suttering")]
    [SerializeField] private float inputLagPeriod;
    [Tooltip("Dodge card script")]
    [SerializeField] private Dodge dodge;

    private Vector2 velocity; //current rotation velocity
    private Vector2 rotation; //current rotation, degrees
    private Vector2 lastInputevent; // last recieved non-zero input value
    private float inputLagTimer; // the time since the last recieved non-zero input
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
        animator.enabled = false; //disable animator to prevent conflicts

    }
    private void OnEnable()
    {
        // Reset the state
        velocity = Vector2.zero;
        inputLagTimer = 0;
        lastInputevent = Vector2.zero;

        //calculate current rotation
        Vector3 euler = transform.localEulerAngles;

        if (euler.x >= 180)
        {
            euler.x -= 360;
        }
        euler.x = ClampVerticalAngle(euler.x);

        transform.localEulerAngles = euler;

        rotation = new Vector2(euler.y, euler.x);
    }
    private float ClampVerticalAngle(float angle)
    {
        return Mathf.Clamp(angle, -maxVerticalAngleFromHorizon, maxVerticalAngleFromHorizon);
    }
    private Vector2 GetInput()
    {
        //add to lag timer
        inputLagTimer += Time.deltaTime;

        //Get the input Vector
        Vector2 input = new Vector2(
            Input.GetAxis("Mouse X"),
            Input.GetAxis("Mouse Y")

            );

        if ((Mathf.Approximately(0, input.x) && Mathf.Approximately(0, input.y)) == false || inputLagTimer >= inputLagPeriod)
        {
            lastInputevent = input;
            inputLagTimer = 0;
        }

        return lastInputevent;
    }

    private void Update()
    {
        //Reset na GameOver
        if (GameManagerDEMO.Instance.GameOver || dodge.showCursor)
        {
            //Reset cursor naar normale staat
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            return; //camera niet meer besturen
        }

        //Cursor locken bij klik
        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        //Cursor unlocken met Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        //Alleen camera bewegen als cursor gelockt is
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 wantedVelocity = GetInput() * sensitivity;
            velocity = new Vector2(
                Mathf.MoveTowards(velocity.x, wantedVelocity.x, acceleration.x * Time.deltaTime),
                Mathf.MoveTowards(velocity.y, wantedVelocity.y, acceleration.y * Time.deltaTime));

            rotation += velocity * Time.deltaTime;
            rotation.y = ClampVerticalAngle(rotation.y);
            rotation.x = Mathf.Repeat(rotation.x, 360f);

            transform.localEulerAngles = new Vector3(rotation.y, rotation.x, 0);
        }
    }

    //called in animation (Event)
    public void DisableAnimator()
    {
        animator.enabled = false; //disable animator to prevent conflicts
    }
}
