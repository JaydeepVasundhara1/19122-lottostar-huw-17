using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum GameState
{
    IDLE,
    PICKING,
    SHOW,
    END
}

public class GameController : MonoBehaviour
{

    private event EventHandler ChangePlayerSelecteNumbers;
    public event EventHandler OnChangePlayerSelectNumbers
    {
        add
        {
            if (ChangePlayerSelecteNumbers == null || !ChangePlayerSelecteNumbers.GetInvocationList().Contains(value))
                ChangePlayerSelecteNumbers += value;
        }
        remove { ChangePlayerSelecteNumbers -= value; }
    }
    public void AddSelectedNumber(int number)
    {
        if (playerSelectedNumbers.Contains(number)) return;

        playerSelectedNumbers.Add(number);
        ChangePlayerSelecteNumbers?.Invoke(this, EventArgs.Empty);
    }
    public void RemoveSelectedNumber(int number)
    {
        if (!playerSelectedNumbers.Contains(number)) return;

        playerSelectedNumbers.Remove(number);
        ChangePlayerSelecteNumbers?.Invoke(this, EventArgs.Empty);
    }
    public List<int> PlayerSelectedNumber
    {
        get => playerSelectedNumbers;
    }

    private event EventHandler ChangeGameState;
    public event EventHandler OnChangeGameState
    {
        add
        {
            if (ChangeGameState == null || !ChangeGameState.GetInvocationList().Contains(value))
                ChangeGameState += value;
        }
        remove { ChangeGameState -= value; }
    }
    public GameState CurrentState
    {
        get => currentState;
        set
        {
            currentState = value;
            ChangeGameState?.Invoke(this, EventArgs.Empty);
        }
    }

    public int WinningNumberIndex
    {
        get => winningNumberIndex;
        set => winningNumberIndex = value;
    }

    public List<int> WinningNumbers
    {
        get => winningNumbers;
    }

    //  =====================

    [SerializeField] private GameObject noBGLoader;
    [SerializeField] private GameObject quitGame;
    [SerializeField] private GameObject gameOver;

    [Header("SELECT NUMBERS")]
    [SerializeField] private GameObject selectNumberContainer;
    [SerializeField] private List<WinningBalls> winningBalls;

    [Header("ITEM NUMBERS")]
    [SerializeField] private List<Numberitems> numberitems;
    [SerializeField] private List<RandomFloatingBall> randomFloatingBalls;
    [SerializeField] private List<SelectedItems> selectedNumbers;

    [Header("WINNING ITEMS")]
    [SerializeField] private GameObject carWin;
    [SerializeField] private GameObject travelWin;
    [SerializeField] private GameObject motorcycleWin;
    [SerializeField] private GameObject dinnerWin;

    [Header("DEBUGGER")]
    [SerializeField] private List<int> playerSelectedNumbers;
    [SerializeField] private List<int> feelingLuckyNumbers;
    [SerializeField] private List<int> winningNumbers;
    [SerializeField] private int winningNumberIndex;
    [SerializeField] private GameState currentState;
    [SerializeField] private bool isFeelingLucky;

    //  ======================

    Coroutine feelingLuckyCoroutine;

    //  ======================

    private void Start()
    {
        //Screen.orientation = ScreenOrientation.LandscapeRight;
        StartCoroutine(SetItemNumbers());

        OnChangeGameState += GameStateChange;
    }

    private void OnDisable()
    {
        OnChangeGameState -= GameStateChange;
    }

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            if (quitGame.activeInHierarchy)
                quitGame.SetActive(false);
            else
                quitGame.SetActive(true);
        }
    }

    private void GameStateChange(object sender, EventArgs e)
    {
        if (CurrentState == GameState.PICKING)
        {
            StartCoroutine(CountdownToShow());
        }
    }

    IEnumerator CountdownToShow()
    {
        yield return new WaitForSeconds(1.5f);

        CurrentState = GameState.SHOW;
    }

    IEnumerator SetItemNumbers()
    {
        for (int a = 0; a < numberitems.Count; a++)
        {
            numberitems[a].SetNumber(a + 1);
            randomFloatingBalls[a].SetNumber(a + 1);
            yield return null;
        }
    }

    public void ShowPlayerSelectNumber()
    {
        if (CurrentState != GameState.IDLE) return;

        selectNumberContainer.SetActive(true);
    }

    public void SetWinningBalls()
    {
        int tempindex = winningNumberIndex;

        winningBalls[winningNumberIndex].SetBallData(winningNumbers[tempindex]);

        for (int a = 0; a < selectedNumbers.Count; a++)
        {
            selectedNumbers[a].WinNumber(winningNumbers[tempindex]);
        }
    }

    public void StartGame()
    {
        if (CurrentState != GameState.IDLE) return;

        if (playerSelectedNumbers.Count < 7) return;

        noBGLoader.SetActive(true);

        feelingLuckyNumbers.Clear();

        isFeelingLucky = false;

        StartCoroutine(SetStartGame());
    }

    public void FeelingLucky()
    {
        if (feelingLuckyCoroutine != null) return;

        if (CurrentState != GameState.IDLE) return;

        noBGLoader.SetActive(true);

        isFeelingLucky = true;

        feelingLuckyCoroutine = StartCoroutine(SetFeelingLucky());
    }

    public void ShowWin()
    {
        int tempwinnumbers = 0;

        if (!isFeelingLucky)
        {
            for (int a = 0; a < playerSelectedNumbers.Count; a++)
            {
                if (winningNumbers.Contains(playerSelectedNumbers[a]))
                    tempwinnumbers++;
            }
        }
        else
        {
            for (int a = 0; a < feelingLuckyNumbers.Count; a++)
            {
                if (winningNumbers.Contains(feelingLuckyNumbers[a]))
                    tempwinnumbers++;
            }
        }

        switch (tempwinnumbers)
        {
            case 3:
                dinnerWin.SetActive(true);
                return;
            case 5:
                motorcycleWin.SetActive(true);
                return;
            case 6:
                travelWin.SetActive(true);
                return;
            case 7:
                carWin.SetActive(true);
                return;
            default:
                gameOver.SetActive(true);
                return;
        }
    }

    IEnumerator SetFeelingLucky()
    {
        List<int> tempnumbers = new List<int>();

        playerSelectedNumbers.Clear();
        feelingLuckyNumbers.Clear();

        for (int a = 0; a < numberitems.Count; a++)
        {
            tempnumbers.Add(a + 1);

            yield return null;
        }

        yield return StartCoroutine(tempnumbers.Shuffle());

        for (int a = 0; a < 7; a++)
        {
            feelingLuckyNumbers.Add(tempnumbers[a]);
        }

        StartCoroutine(SetStartGame());
    }

    IEnumerator SetStartGame()
    {
        winningNumbers.Clear();

        for (int a = 0; a < winningBalls.Count; a++)
        {
            winningBalls[a].ResetBallData();
            yield return null;
        }

        for (int a = 0; a < randomFloatingBalls.Count; a++)
        {
            randomFloatingBalls[a].gameObject.SetActive(true);
            yield return null;
        }

        if (!isFeelingLucky)
        {
            for (int a = 0; a < selectedNumbers.Count; a++)
            {
                selectedNumbers[a].SetNumber(playerSelectedNumbers[a]);

                yield return null;
            }
        }
        else
        {
            for (int a = 0; a < feelingLuckyNumbers.Count; a++)
            {
                selectedNumbers[a].SetNumber(feelingLuckyNumbers[a]);

                yield return null;
            }
        }

        List<int> tempnumbers = new List<int>();

        for (int a = 0; a < numberitems.Count; a++)
        {
            tempnumbers.Add(a + 1);

            yield return null;
        }

        yield return StartCoroutine(tempnumbers.Shuffle());

        for (int a = 0; a < 7; a++)
        {
            winningNumbers.Add(tempnumbers[a]);

            yield return null;
        }

        WinningNumberIndex = 0;

        selectNumberContainer.SetActive(false);

        CurrentState = GameState.PICKING;

        noBGLoader.SetActive(false);

        feelingLuckyCoroutine = null;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

public static class Shuffler
{
    private static System.Random rng = new System.Random();

    public static IEnumerator Shuffle<T>(this IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;

            yield return null;
        }
    }
}