using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class GameManager : MonoBehaviour
{
    public BeginAnimation StartAnim;
    public DebugMenu DebugMenu;

    public static GameManager Instance;

    //chosen player
    public bool PlayerChosen = false;
    public bool EnemyChosen = false;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Blijf bestaan tussen scenes
        }
        else
        {
            Destroy(gameObject); // Verwijder duplicaten
        }
    }

    void Start()
    {
        StartAnim.Startanimation();
    }

    void Update()
    {
        //open debug menu
        if(Input.GetKeyDown(KeyCode.F1) && DebugMenu.Menu.enabled == false)
        {
            DebugMenu.Menu.enabled = true;
        }
        else if (Input.GetKeyDown(KeyCode.F1) && DebugMenu.Menu.enabled == true)
        {
            DebugMenu.Menu.enabled = false;
        }
    }
}