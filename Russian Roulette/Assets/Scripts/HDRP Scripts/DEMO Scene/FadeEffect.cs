using UnityEngine;
using System.Collections;

public class FadeEffect : MonoBehaviour
{
    [Header("CanvasGroups")]
    public CanvasGroup PlayerTurnGroup;
    public CanvasGroup EnemyTurnGroup;

    [Header("SFX")]
    public AudioSource Boom;

    [Header("Fade Settings")]
    public float fadeSpeed = 1f;
    public float visibleTime = 2f;


    public static FadeEffect Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        PlayerTurnGroup.alpha = 0f;
        EnemyTurnGroup.alpha = 0f;
    }

    public void ShowImage1()
    {
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(PlayerTurnGroup));
        Boom.Play();
    }

    public void ShowImage2()
    {
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(EnemyTurnGroup));
        Boom.Play();
    }

    private IEnumerator FadeRoutine(CanvasGroup cg)
    {
        // fade in
        while (cg.alpha < 1f)
        {
            cg.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }
        cg.alpha = 1f;

        // wacht
        yield return new WaitForSeconds(visibleTime);

        // fade out
        while (cg.alpha > 0f)
        {
            cg.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }
        cg.alpha = 0f;
    }
}



