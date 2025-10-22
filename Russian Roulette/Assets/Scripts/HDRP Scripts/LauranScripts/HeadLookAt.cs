using UnityEngine;

public class HeadLookAt : MonoBehaviour
{
    [Tooltip("Het doel waar het hoofd naar moet kijken.")]
    public Transform target;

    [Tooltip("Referentie naar de nek, zodat we richting kunnen bepalen in lokale ruimte.")]
    public Transform neck;

    [Tooltip("Hoe snel het hoofd draait.")]
    public float rotationSpeed = 5f;

    void Update()
    {
        if (target == null || neck == null) return;

        // Richting van het hoofd naar het doel
        Vector3 worldDir = target.position - transform.position;

        // Omzetten naar lokale richting (relatief aan de nek)
        Vector3 localDir = neck.InverseTransformDirection(worldDir);

        // Bereken de hoek voor de X-as (op/neer)
        float xAngle = Mathf.Atan2(localDir.y, localDir.z) * Mathf.Rad2Deg;

        // Maak een nieuwe rotatie die alleen X verandert
        Quaternion targetRotation = Quaternion.Euler(-xAngle + -90f, 0f, 180f);

        // Smoothly interpoleer naar de rotatie
        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}
