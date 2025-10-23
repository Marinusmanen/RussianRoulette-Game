using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Interactable : MonoBehaviour
{
    //Dit script moet op en interactible! en het object moet een collider en tag naam met "Interactable" hebben!

    Outline outline;
    public string message;
    [SerializeField] TMP_Text InteractText;

    //CardsSelectedInfo
    private float moveAmount = 0.07f;
    private float duration = 0.3f;
    private Transform parentTransform;
    private Vector3 originalPos;
    private bool isSelected = false;

    public UnityEvent onInteraction;
    void Start()
    {
        outline = GetComponent<Outline>();
        if(outline != null)
        {
            //Debug.Log("Outline gevonden");
        }
        DisableOutline();

        parentTransform = transform.parent;
        originalPos = parentTransform.position;
    }

    public void Interact()
    {
        onInteraction.Invoke();
    }

    public void DisableOutline()
    {
        InteractText.enabled = false;
        //Debug.Log("Outline Disabled");
    }

    public void EnableOutline()
    {
        InteractText.enabled = true;
        //Debug.Log("Outline Enabled");
    }

    //Als de speler naar de kaarten kijkt
    public void SetCardSelected(bool lookingAtCard)
    {
        if (lookingAtCard && !isSelected)
        {
            isSelected = true;

            parentTransform.DOKill();

            Vector3 newPos = originalPos + Vector3.up * moveAmount;
            parentTransform.DOMove(newPos, duration).SetEase(Ease.InOutSine);
        }
        else if (!lookingAtCard && isSelected)
        {
            isSelected = false;

            parentTransform.DOKill();

            parentTransform.DOMove(originalPos, duration).SetEase(Ease.InOutSine);
        }
    }
}
