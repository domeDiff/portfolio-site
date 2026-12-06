
using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    [SerializeField] private int interactID;
    [SerializeField] private Dialog dialog;
    [SerializeField] private TMP_Text interactText;

    private bool playerNearby;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("entered");
        if (!collision.CompareTag("Player")) return;

        playerNearby = true;
        interactText.text = "E: interact";
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        playerNearby = false;
        interactText.text = "";

    }

    private void Update()
    {
        if (!playerNearby) return;


        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            switch (interactID)
            {
                case 1:
                    dialog.Resume();
                    break;
            }
        }
    }
}
