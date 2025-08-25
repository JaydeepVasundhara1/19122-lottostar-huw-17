using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WinningBalls : MonoBehaviour
{
    [SerializeField] private GameObject winningBall;
    [SerializeField] private TextMeshProUGUI winningBallNumberTMP;

    public void SetBallData(int number)
    {
        winningBallNumberTMP.text = number.ToString();
        winningBall.SetActive(true);
    }

    public void ResetBallData()
    {
        winningBallNumberTMP.text = "";
        winningBall.SetActive(false);
    }
}
