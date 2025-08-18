using UnityEngine;

public class BeginAnimation : MonoBehaviour
{
    public Timers Timer;
    public SpinGun SpinGun;
    [SerializeField] private Animator RoboticArm;
    [SerializeField] private Animator Gun;
    [SerializeField] private Animator Dispenceranim;
    //public GameManager Gamemanager;

    public float loops = 0;

    public void Startanimation()
    {
        //!!! DEBUG
        RoboticArm.SetTrigger("PlayAnim"); //PlayAnim
        Gun.SetTrigger("PlayAnim");  //PlayAnim
        //SpinGun.StartRotate();  //X
    }

    void Update() {

        if (GameManager.Instance.PlayerChosen == true)
        {
            //Debug.Log("Player is chosen");
            RoboticArm.SetTrigger("PlayerChosen");
        }
        else if (GameManager.Instance.EnemyChosen == true)
        {
            //Debug.Log("Enemy is chosen");
            RoboticArm.SetTrigger("EnemyChosen");
        }

        if(loops >= 10)
        {
            RoboticArm.SetTrigger("ArmUPLast");
            loops = 0;
        }

    }

    public void OnPlayAnimEnd()
    {
        Dispenceranim.SetTrigger("Dispencer");
    }

    public void OnDispencerAnimationEnd()
    {
        Debug.Log("Dispencer Animation End!");

        RoboticArm.SetTrigger("ArmDOWN");
        Gun.SetTrigger("GunDOWN");
    }

    public void OnGunDownEnd()
    {
        RoboticArm.SetTrigger("ArmSPIN");
        SpinGun.StartRotate();
        Timer.Activate = false;
        Timer.IsActive = false;
    }

    public void SpinLoop()
    {
        loops += 1;
    }
}
