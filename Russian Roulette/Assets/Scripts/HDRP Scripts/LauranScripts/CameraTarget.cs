using UnityEngine;

/// <summary>
/// Een script om een de security camera te laten rondraaien op een target.
/// Deze script moet op de root bone van de camera prefab staan.
/// Alle bones en de target moeten in de inspector gezet worden.
/// De nek draait alleen op de Y as en het hoofd op de X as.
/// </summary>
public class CameraTarget : MonoBehaviour
{
    [Header("Camera Bones")]
    [Tooltip("De bone dat draat op de Y as (de nek).")]
    public Transform neck;

    [Tooltip("De bone dat draait op de X as (het hoofd).")]
    public Transform head;

    [Header("Target")]
    public Transform target;

    [Header("Snelheid Opties")]
    [Tooltip("De snelheid waarmee de nek draait.")]
    public float neckTurnSpeed = 5f;
    [Tooltip("De snelheid waarmee het hoofd draait.")]
    public float headTurnSpeed = 5f;

    void Update()
    {
        // Controleren of we alle benodigde referenties hebben
        if (neck == null || head == null || target == null)
            return;

        // 1. Nek rotatie (Y as)

        //Bereken de richting van de nek naar de target
        Vector3 neckDirection = target.position - neck.position;

        //Uistluiten dat het allen om de Y as gaat
        neckDirection.y = 0f;

        //Als de target precies boven of onder de nek is, dan is de nek misschien 0?
        if (neckDirection.sqrMagnitude < 0.001f)
        {
            //Bereken de rotatie die nodig is om naar de target te kijken in allen de Y as
            Quaternion neckTargetRotation = Quaternion.LookRotation(neckDirection);

            //Draai de nek langzaam naar de target
            neck.rotation = Quaternion.Slerp(neck.rotation, neckTargetRotation, neckTurnSpeed * Time.deltaTime);

        }

        // 2. Hoofd rotatie (X as)

        //Bereken de richting van het hoofd naar de target
        Vector3 headDirection = target.position - head.position;

        //Ik snap dit niet helemaal.
        Vector3 localHeadDirection = neck.InverseTransformDirection(headDirection);

        //Bereken de rotatie die nodig is om naar de target te kijken in alleen de X as
        float targetXAngle = Mathf.Atan2(localHeadDirection.y, localHeadDirection.z) * Mathf.Rad2Deg;

        //Maak een quaternion voor de doelrotatie van het hoofd op basis van de X hoek
        Quaternion headTargetRotation = Quaternion.Euler(targetXAngle, 0f, 0f);

        //langzaam het hoofd naar de target draaien
        head.localRotation = Quaternion.Slerp(head.localRotation, headTargetRotation, headTurnSpeed * Time.deltaTime);
    }
} 