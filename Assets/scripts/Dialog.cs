using UnityEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dialog : MonoBehaviour
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private GameObject[] panel;

    public void Resume()
    {
        panel[0].SetActive(true);
        title.text = "Resume";

       
    }

    private void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            panel[0].SetActive(false);
        }
    }

}
