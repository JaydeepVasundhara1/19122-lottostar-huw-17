using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Numberitems : MonoBehaviour
{
    [SerializeField] private GameController gameController;

    [Space]
    [SerializeField] private Image buttonImg;
    [SerializeField] private Sprite selectedSprite;
    [SerializeField] private Sprite unselectedSprite;
    [SerializeField] private TextMeshProUGUI numberTMP;
    [SerializeField] private int number;

    private void OnEnable()
    {
        CheckSelectedNumber();
        gameController.OnChangePlayerSelectNumbers += ChangeSelectedNumber;
    }

    private void OnDisable()
    {
        gameController.OnChangePlayerSelectNumbers -= ChangeSelectedNumber;
    }

    private void ChangeSelectedNumber(object sender, EventArgs e)
    {
        CheckSelectedNumber();
    }

    private void CheckSelectedNumber()
    {
        if (gameController.PlayerSelectedNumber.Contains(number))
            buttonImg.sprite = selectedSprite;
        else
            buttonImg.sprite = unselectedSprite;
    }

    public void SetNumber(int number)
    {
        numberTMP.text = number.ToString();
        this.number = number;
        CheckSelectedNumber();
    }

    public void SelectNumber()
    {
        if (gameController.PlayerSelectedNumber.Contains(number))
            gameController.RemoveSelectedNumber(number);
        else
        {
            if (gameController.PlayerSelectedNumber.Count >= 7) return;

            gameController.AddSelectedNumber(number);
        }
    }
}
