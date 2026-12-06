using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class Dialog : MonoBehaviour
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private GameObject[] panel;

    public void Resume()
    {
        panel[0].SetActive(true);
        title.text = "Resume";
    }

}
