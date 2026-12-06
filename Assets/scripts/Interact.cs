
using System;
using UnityEngine;

public class Interact : MonoBehaviour
{
    [SerializeField] private int interactID;
    [SerializeField] private Dialog dialog;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        switch (interactID)
        {
            case 1: dialog.Resume();
                break;
        }
    }
}
