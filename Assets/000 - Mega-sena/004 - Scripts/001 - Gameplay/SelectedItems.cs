using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectedItems : MonoBehaviour
{
    [SerializeField] private GameController gameController;

    [Space]
    [SerializeField] private TextMeshProUGUI numberTMP;
    [SerializeField] private Image containerImg;
    [SerializeField] private Color selected;
    [SerializeField] private Color unselectedColor;

    [Header("DEBUGGER")]
    [SerializeField] private int number;

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }

    public void SetNumber(int number)
    {
        numberTMP.text = number.ToString();
        this.number = number;

        containerImg.color = unselectedColor;
    }

    public void WinNumber(int winningnumber)
    {
        if (number != winningnumber) return;

        containerImg.color = selected;
    }
}
