using DG.Tweening;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PickupGun : MonoBehaviour
{
    public enum GunPickedUp { Player, Enemy, Notpickedup };
    public GunPickedUp gunPickedUp;

    public enum GunShot { Shot, NotShot };
    public GunShot gunShot;

    [Header("Transforms")]
    [SerializeField] private Transform PlayerhandTransform;
    [SerializeField] private Transform TableTransform;
    [SerializeField] private Transform EnemyhandTransform;

    [Header("GunAnimationSmoothings")]
    [SerializeField] private float duration = 0.1f;
    [SerializeField] Ease easeType = Ease.InOutSine;

    void Start()
    {
        gunPickedUp = GunPickedUp.Notpickedup;
        gunShot = GunShot.NotShot;
    }

    void Update()
    {
        switch (gunPickedUp) 
        {
            case GunPickedUp.Player:
                GunToPlayer();
                break;
            case GunPickedUp.Enemy:
                GunToEnemy();
                break;
            case GunPickedUp.Notpickedup:
                //Not picked up
                break;
        }

        switch (gunShot)
        {
            case GunShot.NotShot:
                //Logic
                break;
            case GunShot.Shot:
                //Logic
                break;
        }

        //Put down the gun
        if(gunPickedUp == GunPickedUp.Player && Input.GetKeyDown(KeyCode.E) && gunShot == GunShot.Shot)
        {
            if (TableTransform != null)
            {
                transform.DOMove(TableTransform.position, duration).SetEase(easeType);

                transform.DORotateQuaternion(TableTransform.rotation, duration).SetEase(easeType);

                gunPickedUp = GunPickedUp.Notpickedup;
            }
        }
    }

    //player pickup gun Animation
    void GunToPlayer()
    {
        if (PlayerhandTransform != null)
        {
            transform.DOMove(PlayerhandTransform.position, duration).SetEase(easeType);

            transform.DORotateQuaternion(PlayerhandTransform.rotation, duration).SetEase(easeType);
        }
    }

    void GunToEnemy()
    {
        if (EnemyhandTransform != null)
        {
            transform.DOMove(EnemyhandTransform.position, duration).SetEase(easeType);

            transform.DORotateQuaternion(EnemyhandTransform.rotation, duration).SetEase(easeType);
        }
    }
}
