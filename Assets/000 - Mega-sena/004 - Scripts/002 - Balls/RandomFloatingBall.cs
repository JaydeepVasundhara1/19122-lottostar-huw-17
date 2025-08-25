using TMPro;
using UnityEngine;

public class RandomFloatingBall : MonoBehaviour
{
    [SerializeField] private GameController gameController;
    [SerializeField] private Transform showTF;
    [SerializeField] private SpriteRenderer ballSprite;
    [SerializeField] private Canvas numberCanvas;

    [Space]
    [SerializeField] public float floatSpeed = 1.0f; // Speed of floating
    [SerializeField] public float rotationSpeed = 50.0f; // Speed of rotation
    [SerializeField] public float floatRadius = 0.5f; // Radius within which the ball can move
    [SerializeField] public Vector2 sphereCenter = Vector2.zero; // Center of the sphere
    [SerializeField] private TextMeshProUGUI numberTMP;

    [Space]
    [SerializeField] private int number;

    private Vector2 startPos;
    private Vector2 targetPos;
    private Vector3 randomRotationAxis;
    private float currentSpeed;
    private float currentRotation;
    private float changeStateTimer;

    private void OnEnable()
    {
        changeStateTimer = 1.5f;
        currentSpeed = floatSpeed;
        currentRotation = rotationSpeed;

        gameController.OnChangeGameState += GameStateChange;
    }

    private void OnDisable()
    {
        gameController.OnChangeGameState -= GameStateChange;
    }

    void Start()
    {
        // Store the starting position of the ball
        startPos = transform.localPosition;

        // Calculate initial random target position within the sphere
        targetPos = GetRandomPositionWithinRadius();

        transform.localPosition = targetPos;

        // Choose a random axis of rotation
        randomRotationAxis = new Vector3(0, 0, Random.Range(-1f, 1f)).normalized;
    }

    void Update()
    {
        if (gameController.CurrentState == GameState.IDLE || gameController.CurrentState == GameState.PICKING)
        {
            MoveBalls();
        }
        else if (gameController.CurrentState == GameState.SHOW)
        {
            if (gameController.WinningNumbers[gameController.WinningNumberIndex] != number)
            {
                MoveBalls();
                return;
            }

            transform.localPosition = Vector2.MoveTowards(transform.localPosition, showTF.localPosition, currentSpeed * Time.deltaTime);

            if (Vector2.Distance(transform.localPosition, showTF.localPosition) < 0.05f)
            {
                ballSprite.sortingOrder = 10;
                numberCanvas.sortingOrder = 10;
            }

            if (Vector2.Distance(transform.localPosition, showTF.localPosition) < 0.01f)
            {
                if (changeStateTimer > 0)
                {
                    changeStateTimer -= Time.deltaTime;
                    return;
                }

                gameController.SetWinningBalls();

                if (gameController.WinningNumberIndex >= 6)
                {
                    gameController.ShowWin();
                    gameController.CurrentState = GameState.IDLE;
                }
                else
                {
                    gameController.WinningNumberIndex++;
                    gameController.CurrentState = GameState.PICKING;
                }

                gameObject.SetActive(false);
            }
        }
        else
        {
            MoveBalls();
        }
    }

    private void MoveBalls()
    {
        // Move the ball towards the target position
        transform.localPosition = Vector2.MoveTowards(transform.localPosition, targetPos, currentSpeed * Time.deltaTime);

        // Rotate the ball around the random axis
        transform.Rotate(randomRotationAxis, currentRotation * Time.deltaTime);

        // Check if the ball has reached the target position
        if (Vector2.Distance(transform.localPosition, targetPos) < 0.01f)
        {
            // Choose a new random target position
            targetPos = GetRandomPositionWithinRadius();

            // Choose a new random rotation axis
            randomRotationAxis = new Vector3(0, 0, Random.Range(-1f, 1f)).normalized;
        }
    }

    private void GameStateChange(object sender, System.EventArgs e)
    {
        if (gameController.CurrentState == GameState.IDLE || gameController.CurrentState == GameState.END)
        {
            currentSpeed = floatSpeed;
            currentRotation = rotationSpeed;
        }
        else if (gameController.CurrentState == GameState.PICKING)
        {
            currentSpeed = floatSpeed * 3;
            currentRotation = rotationSpeed * 3;
        }
    }

    public void SetNumber(int number)
    {
        numberTMP.text = number.ToString();
        this.number = number;
    }

    Vector2 GetRandomPositionWithinRadius()
    {
        // Generate a random point within a circle (2D sphere)
        Vector2 randomPoint = Random.insideUnitCircle * floatRadius;

        // Offset by the sphere's center
        return sphereCenter + randomPoint;
    }
}