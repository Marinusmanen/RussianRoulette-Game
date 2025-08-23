using UnityEngine;

public class EnemyAIScript : MonoBehaviour
{
    //state van de enemy
    private enum EnemyState { Idle, PickupGun, Deciding, ShootSelf, ShootPlayer, Death, ReturningGun }
    [SerializeField] private EnemyState enemyState;

    //animatie controller
    [SerializeField] private Animator animator;

    void Start()
    {
        enemyState = EnemyState.Idle;

        animator = GetComponent<Animator>();
    }

    void Update()
    {
        switch (enemyState)
        {
            case EnemyState.Idle:
                Idle();
                break;

            case EnemyState.PickupGun:
                PickupGun();
                break;

            case EnemyState.Deciding:
                Deciding();
                break;

            case EnemyState.ShootSelf:
                ShootSelf();
                break;

            case EnemyState.ShootPlayer:
                ShootPlayer();
                break;

            case EnemyState.Death:
                Death();
                break;

            case EnemyState.ReturningGun:
                ReturningGun();
                break;
        }
    }

    private void Idle()
    {
        animator.SetTrigger("State_Idle");
        //Logic
    }

    private void PickupGun()
    {
        //Logic
    }

    private void Deciding()
    {
        //Logic
    }

    private void ShootSelf()
    {
        //Logic
    }

    private void ShootPlayer()
    {
        //Logic
    }

    private void Death()
    {
        //Logic
    }

    private void ReturningGun()
    {
        //Logic
    }
}
