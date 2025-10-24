using UnityEngine;
using UnityEngine.UI;

public class Dodge : MonoBehaviour
{
    [SerializeField] CanvasGroup UseDodgeChoice;
    [SerializeField] CanvasGroup Buttonchooser;

    [SerializeField] private LineTimer lineTimerUseDodge;
    [SerializeField] private LineTimer lineTimerButtonChooser;

    [SerializeField] private Animator MainCam;
    [SerializeField] private Animator EnemyAnim;

    public bool showCursor;

    public enum PlayerChoice { None, Left, Right };
    public PlayerChoice playerChoice;

    public enum EnemyChoice { None, Left, Right };
    public EnemyChoice enemyChoice;

    private void Start()
    {
        showCursor = false;
        UseDodgeChoice.gameObject.SetActive(false);
        Buttonchooser.gameObject.SetActive(false);
    }

    private void Update()
    {
        DodgeLogic();
    }

    //1 Canvas for player to choose to use dodge or not
    public void ChanceToUseDodge()
    {
        showCursor = true;
        UseDodgeChoice.gameObject.SetActive(true);
        lineTimerUseDodge.StartTimer();
    }

    // Disable dodge choice Canvas
    public void DisableDodgeChoice()
    {
        UseDodgeChoice.gameObject.SetActive(false);
        lineTimerUseDodge.StopTimer();
    }

    //2 If player chooses to use dodge, start dodge sequence (called by button yes)
    public void StartDodgeSequence()
    {
        MainCam.enabled = true;
        MainCam.SetBool("StartDodgeSeq", true);
        EnemyAnim.SetBool("PlayerChooseDodge", true);
        EnemyAnim.speed = 1f;

        DodgeChooseSide();

        EnemyChooseSide();
    }

    //3 canvas for player to choose side to dodge (Will be called in event of step 2)
    public void DodgeChooseSide()
    {
        UseDodgeChoice.gameObject.SetActive(false);
        Buttonchooser.gameObject.SetActive(true);
        lineTimerButtonChooser.StartTimer();
    }

    // 4 if timer runs out, choice side automatically (Called by LineTimer script)
    public void ChooseSideAuto()
    {
        int randomChoice = Random.Range(0, 2);
        if (randomChoice == 0)
        {
            playerChoice = PlayerChoice.Left;
        }
        else
        {
            playerChoice = PlayerChoice.Right;
        }
    }

    public void EnemyChooseSide()
    {
        int randomChoice = Random.Range(0, 2);
        if (randomChoice == 0)
        {
            enemyChoice = EnemyChoice.Left;
        }
        else
        {
            enemyChoice = EnemyChoice.Right;
        }
    }

    // 5 Player chooses side to dodge
    public void Left()
    {
        MainCam.SetBool("StartDodgeSeq", false);
        MainCam.SetBool("ChoiceMade", true);
        playerChoice = PlayerChoice.Left;
        Buttonchooser.gameObject.SetActive(false);
        lineTimerButtonChooser.StopTimer();
    }

    public void Right()
    {
        MainCam.SetBool("StartDodgeSeq", false);
        MainCam.SetBool("ChoiceMade", true);
        playerChoice = PlayerChoice.Right;
        Buttonchooser.gameObject.SetActive(false);
        lineTimerButtonChooser.StopTimer();
    }

    // 6 Determine if dodge was successful
    public void DodgeLogic()
    {
        if (playerChoice != PlayerChoice.None && enemyChoice != EnemyChoice.None)
        {
            if (playerChoice == PlayerChoice.Left)
            {
                MainCam.SetBool("MoveLeft", true);
            }
            else if (playerChoice == PlayerChoice.Right)
            {
                MainCam.SetBool("MoveRight", true);
            }

            if (enemyChoice == EnemyChoice.Left)
            {
                EnemyAnim.SetBool("MoveLeft", true);
            }
            else if (enemyChoice == EnemyChoice.Right)
            {
                EnemyAnim.SetBool("MoveRight", true);
            }
        }
    }
}