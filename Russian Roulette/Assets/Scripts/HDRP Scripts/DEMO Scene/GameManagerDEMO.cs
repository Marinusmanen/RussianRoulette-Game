using UnityEngine;

public class GameManagerDEMO : MonoBehaviour
{
    public static GameManagerDEMO Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    void Start()
    {

    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F1))
        {
            SpinGun.Instance.StartRotate();
        }
    }

    public void DestroyGO()
    {
        Destroy(gameObject);
    }
}
