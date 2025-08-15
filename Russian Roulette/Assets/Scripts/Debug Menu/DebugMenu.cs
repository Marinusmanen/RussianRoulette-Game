using TMPro;
using UnityEngine;

public class DebugMenu : MonoBehaviour
{
    //public GameManager gameManager;
    public Canvas Menu;
    public TMP_Text PlayerText;
    public TMP_Text EnemyText;

    private void Start()
    {
        Menu.enabled = false;
        PlayerText.enabled = true;
        EnemyText.enabled = false;
    }
    
    private void Update()
    {

    }
    public void playerChooser()
    {
        if(GameManager.Instance.EnemyChosen == true)
        {
            PlayerText.enabled = false;
            EnemyText.enabled = true;
            GameManager.Instance.PlayerChosen = true;
            GameManager.Instance.EnemyChosen = false;
        }
        else if (GameManager.Instance.PlayerChosen == true)
        {
            PlayerText.enabled = true;
            EnemyText.enabled = false;
            GameManager.Instance.EnemyChosen = true;
            GameManager.Instance.PlayerChosen = false;
        }
    }

    public void CloseDebugMenu()
    {
        Menu.enabled = false;
    }
}
