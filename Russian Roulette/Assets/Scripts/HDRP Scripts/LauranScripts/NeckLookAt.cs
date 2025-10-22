using Unity.Mathematics;
using UnityEngine;

public class NeckLookAt : MonoBehaviour
{
    [Tooltip("Target om naar te kijken.")]
    public Transform target;

    [Tooltip("Snelheid waarmee de nek draait.")]
    public float turnSpeed = 5f;

    void Update()
    {
        if (target == null) return;

        //Richting van het doelwit
        Vector3 direction = target.position - transform.position;

        //Alleen rotatie rond de Y-as
        direction.y = 0f;

        // Stop als het doel precies boven of onder is
        if (direction.sqrMagnitude < 0.001f)
            return;

        //Doelrotatie om naar het doel te kijken
        Quaternion targetRotation = Quaternion.LookRotation(direction);// Quaternion.Euler(0, 90f, 0);

        //Langzaam draaien naar het doel
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );
    }
}