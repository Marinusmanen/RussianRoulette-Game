using UnityEngine;

public class Definitely_Shot : MonoBehaviour
{
    [SerializeField] private PickupGun pickupGun;

    public void DefinitelyShot_Logic()
    {
        //Check of het de Player Turn is
        if (GunMechanism.Instance.Gunstate != GunMechanism.GunState.PlayerTurn)
        {
            Debug.Log("Cannot interact with DefinitelyShot power-up outside of Player Turn.");
            return;
        }
        //Check of de player de gun al heeft opgepakt
        if (pickupGun.gunPickedUp == PickupGun.GunPickedUp.Player)
        {
            Debug.Log("Player has already picked up the gun.");
            return;
        }

        //Voegd een bullet toe aan de huidige kamer
        Debug.Log("DefinitelyShot has been interacted with");

        GunMechanism gun = GunMechanism.Instance;
        int chamber = gun.CurrentChamberIndex;

        if (gun.BulletsRemaining > 0 && gun.BulletsInitiallyLoaded > 0)
        {
            gun.AddBulletToChamber(chamber);
            Debug.Log($"Powerup ensured bullet in chamber {chamber}");
        }
        else
        {
            Debug.Log("No bullets were initially loaded, nothing to enforce.");
        }

        Destroy(gameObject);
    }
}
