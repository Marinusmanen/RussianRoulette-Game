using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class Interactable : MonoBehaviour
{
    //Dit script moet op en interactible! en het object moet een collider en tag naam met "Interactable" hebben!

    Outline outline;
    public string message;
    [SerializeField] TMP_Text InteractText;

    public UnityEvent onInteraction;
    void Start()
    {
        outline = GetComponent<Outline>();
        if(outline != null)
        {
            //Debug.Log("Outline gevonden");
        }
        DisableOutline();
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
}
