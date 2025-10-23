using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    //Dit script moet op de Player camera!

    public float playerReach = 3f;
    Interactable currentInteractable;
    [SerializeField] private PickupGun pickupGun;
    [SerializeField] private CardsDispence Cardsdispence;

    private void Start()
    {
        Cardsdispence.CardInfoDisplay(""); //info leegmakn
    }

    void Update()
    {
        CheckInteraction();

        if (Input.GetKeyDown(KeyCode.E) && currentInteractable != null)
        {
            if (currentInteractable.CompareTag("Gun") && GunMechanism.Instance.Gunstate == GunMechanism.GunState.PlayerTurn)
            {
                pickupGun.gunPickedUp = PickupGun.GunPickedUp.Player;
            }
            else if (currentInteractable.CompareTag("Interactable") || currentInteractable.CompareTag("Card"))
            {
                currentInteractable.Interact();
            }
        }
    }

    void CheckInteraction()
    {
        RaycastHit hit;
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        //if colliders are in reach
        if (Physics.Raycast(ray, out hit, playerReach))
        {
            if (hit.collider.CompareTag("Interactable") || hit.collider.CompareTag("Gun") || hit.collider.CompareTag("Card"))
            {
                Interactable newInteractable = hit.collider.GetComponent<Interactable>();

                // if there us a currentinteractable and it is not the newinteractable
                if(currentInteractable && newInteractable != currentInteractable)
                {
                    currentInteractable.DisableOutline();
                }
                if (newInteractable.enabled)
                {
                    SetNewCurrentInteractable(newInteractable);
                }
                else //if new interactable is not enabled
                {
                    DisablecurrentInteractable();
                }
            }
            else //If not an interactable
            {
                DisablecurrentInteractable();
            }
        }
        else // if nothing is in reach
        {
            DisablecurrentInteractable();
        }
    }


    void SetNewCurrentInteractable(Interactable newInteractable)
    {
        currentInteractable = newInteractable;
        currentInteractable.EnableOutline();

        //Als het een kaart is, laat info zien
        if (currentInteractable.CompareTag("Card"))
        {
            Cardsdispence.CardInfoDisplay(currentInteractable.message);
            currentInteractable.SetCardSelected(true);
        }
    }

    void DisablecurrentInteractable()
    {
        if(currentInteractable)
        {
            currentInteractable.DisableOutline();

            if (currentInteractable.CompareTag("Card"))
            {
                Cardsdispence.CardInfoDisplay(""); //info leegmakn
                currentInteractable.SetCardSelected(false);
            }

            currentInteractable = null;
        }
    }
}
