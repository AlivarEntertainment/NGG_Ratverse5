using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class GameManager : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject ballPrefab;

    [Header("UI")]
    [SerializeField] private TextMeshPro timerText;
    [SerializeField] private TextMeshPro statusText;
    

    [Header("Parent for balls (local coordinates)")]
    [SerializeField] private Transform parentTransform;

    [Header("Settings")]
    [SerializeField] private float gameDuration = 25f;
    [SerializeField] private int minBalls = 1;
    [SerializeField] private int maxBalls = 3;
    [SerializeField] private Vector2 localAreaMin = new Vector2(-4.5f, -3f);
    [SerializeField] private Vector2 localAreaMax = new Vector2(4.5f, 3f);
    [SerializeField] private float pushForce = 5f;

    private List<Ball> balls = new List<Ball>();
    private Dictionary<int, Ball> touchToBall = new Dictionary<int, Ball>();

    private float timer;
    private bool gameActive = false;
    private bool gameFinished = false;

    private void Start()
    {
        //restartButton.onClick.AddListener(RestartGame);
        StartGame();
    }

    private void StartGame()
    {
        foreach (Ball b in balls)
            Destroy(b.gameObject);
        balls.Clear();
        touchToBall.Clear();

        int count = Random.Range(minBalls, maxBalls + 1);
        for (int i = 0; i < count; i++)
        {
            Vector2 localPos = GetRandomLocalPosition();
            GameObject go = Instantiate(ballPrefab, parentTransform);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.identity;

            Ball ball = go.GetComponent<Ball>();
            ball.Init();
            balls.Add(ball);
        }

        timer = gameDuration;
        gameActive = true;
        gameFinished = false;
        statusText.text = "Держите все шарики!";
        UpdateUI();
    }

    private Vector2 GetRandomLocalPosition()
    {
        int attempts = 0;
        Vector2 pos;
        bool overlap;
        do
        {
            float x = Random.Range(localAreaMin.x, localAreaMax.x);
            float y = Random.Range(localAreaMin.y, localAreaMax.y);
            pos = new Vector2(x, y);
            overlap = false;
            foreach (Ball b in balls)
            {
                if (Vector2.Distance(b.transform.localPosition, pos) < 1.5f)
                {
                    overlap = true;
                    break;
                }
            }
            attempts++;
        } while (overlap && attempts < 50);
        return pos;
    }

    private void Update()
    {
        if (!gameActive) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = 0f;
            if (AllBallsCaptured())
                WinGame();
            else
                LoseGame("Время вышло, не все шарики зажаты!");
            return;
        }

        ProcessTouches();
        UpdateBalls();
        UpdateUI();
    }

    private void UpdateBalls()
    {
        foreach (Ball b in balls)
            b.UpdateMovement();

        for (int i = 0; i < balls.Count; i++)
        {
            for (int j = i + 1; j < balls.Count; j++)
            {
                Ball a = balls[i];
                Ball b = balls[j];
                float dist = Vector2.Distance(a.transform.position, b.transform.position);
                float minDist = a.Radius + b.Radius;
                if (dist < minDist)
                {
                    a.PushFrom(b.transform.position, b.Radius, pushForce);
                    b.PushFrom(a.transform.position, a.Radius, pushForce);
                }
            }
        }
    }

    private void ProcessTouches()
    {
        foreach (Touch touch in Input.touches)
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(touch.position);
            worldPos.z = 0;

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    Collider2D hit = Physics2D.OverlapPoint(worldPos);
                    if (hit != null)
                    {
                        Ball ball = hit.GetComponent<Ball>();
                        if (ball != null && !ball.IsCaptured)
                        {
                            ball.Capture(touch.fingerId);
                            touchToBall[touch.fingerId] = ball;
                        }
                    }
                    break;

                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    if (touchToBall.TryGetValue(touch.fingerId, out Ball movedBall))
                    {
                        if (!movedBall.IsPointInside(worldPos))
                        {
                            LoseGame("Палец соскользнул с шарика!");
                            return;
                        }
                    }
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (touchToBall.ContainsKey(touch.fingerId))
                    {
                        LoseGame("Шарик отпущен!");
                        return;
                    }
                    break;
            }
        }
    }

    private bool AllBallsCaptured()
    {
        foreach (Ball b in balls)
            if (!b.IsCaptured) return false;
        return true;
    }

    private void LoseGame(string reason)
    {
        if (gameFinished) return;
        gameActive = false;
        gameFinished = true;
        statusText.text = "Поражение! " + reason;
        foreach (Ball b in balls)
            b.Release();
    }

    private void WinGame()
    {
        if (gameFinished) return;
        gameActive = false;
        gameFinished = true;
        statusText.text = "Победа! Вы удержали все шарики 25 секунд!";
    }

    private void UpdateUI()
    {
        timerText.text = "⏱ " + Mathf.CeilToInt(timer).ToString();
    }
    public void OnMouseDown()
    {
        StartGame();
    }
}