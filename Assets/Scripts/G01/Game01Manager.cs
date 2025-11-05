using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI; 

public class Game01Manager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TextMeshProUGUI bestText;
    [SerializeField] GameObject resultPanel;
    [SerializeField] TextMeshProUGUI resultScoreText;
    [SerializeField] private TextMeshProUGUI heightText;

    [Header("Countdown UI")]
    [SerializeField] TextMeshProUGUI countdownText; //
    [SerializeField] Button jumpButton; //


    [Header("Setting")]
    [SerializeField] float playSeconds = 30f;
    [SerializeField] float countdownSec = 3f; //

    // UIは既存のままでOK（jumpButton がある前提）
    [SerializeField] private GameObject ball;          // ← Ball本体（Prefabインスタンス）
    [SerializeField] private Transform ballSpawn;      // ← 任意：開始位置を決めたい場合

    private Rigidbody ballRb;
    private BallTapImpulse ballImpulse;
    private Vector3 ballInitPos;
    private Quaternion ballInitRot;

    private float bestHeight = 0f;
    private float timeLeft;
    private bool playing;

    private enum State { Countdown, Playing, Result }
    private State state = State.Countdown;
    public bool IsPlaying() => state == State.Playing;

    private bool gameStarted = false;

    private static float sessionBest = 0f;

    void Start()
    {
        resultPanel.SetActive(false);
        //jumpButton.interactable = false;

            // ★ ボール参照を確実に
        if (!ball) ball = GameObject.FindWithTag("Player") ?? GameObject.Find("Ball");
        if (ball)
        {
            ballRb = ball.GetComponent<Rigidbody>();
            ballImpulse = ball.GetComponent<BallTapImpulse>();
            ballInitPos = ballSpawn ? ballSpawn.position : ball.transform.position;
            ballInitRot = ballSpawn ? ballSpawn.rotation : ball.transform.rotation;

            // ★ カウントダウン中はボールを隠す
            ball.SetActive(false);
        }

        // ★ ボタン無効化（グレー化）
        if (jumpButton) jumpButton.interactable = false;

        // カウントダウン開始（あなたの現行ロジックのままでOK）
        StartCoroutine(CountdownRoutine());

        EnsureCountdownText();
        
        Debug.Log("[CD] Start → CountdownRoutine開始");
        StartCoroutine(CountdownRoutine());
    }

    void EnsureCountdownText()
    {
        if (countdownText != null) return;

        // InGame用Canvasを探す（なければ一番上のCanvas）
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (!canvas)
        {
            var goCanvas = new GameObject("Canvas_Countdown", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = goCanvas.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            goCanvas.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        }

        var go = new GameObject("CountdownText", typeof(TextMeshProUGUI));
        go.transform.SetParent(canvas.transform, false);

        countdownText = go.GetComponent<TextMeshProUGUI>();
        countdownText.alignment = TextAlignmentOptions.Center;
        countdownText.fontSize = 120;
        countdownText.enableAutoSizing = false;
        countdownText.raycastTarget = false; // クリック遮らない
        countdownText.color = Color.white;

        // 画面中央に配置
        var rt = countdownText.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(800, 300);
    }

    System.Collections.IEnumerator CountdownRoutine()
    {
        state = State.Countdown;
        if(jumpButton)
        {
            jumpButton.interactable = false;
        }

        float t = countdownSec;
        while (t > 0f)
        {
            int disp = Mathf.CeilToInt(t);
            if (countdownText) countdownText.text = disp.ToString();
            // デバッグ
            if (Mathf.Approximately(t % 1f, 0f)) Debug.Log($"[CD] {disp}");
            yield return null;
            t -= Time.deltaTime;
        }

        if(countdownText) countdownText.text = "GO!";
        yield return new WaitForSeconds(0.35f);
        if(countdownText) countdownText.text = "";

        StartGame();
    }

    void StartGame()
    {
        if(gameStarted)
        {
            return;
        }
        
        gameStarted = true;

        // ★ ボール復帰＆初期化
        if (ball)
        {
            ball.SetActive(true);
            ball.transform.SetPositionAndRotation(ballInitPos, ballInitRot);
            if (ballRb)
            {
                ballRb.linearVelocity = Vector3.zero;
                ballRb.angularVelocity = Vector3.zero;
            }
            if (ballImpulse) ballImpulse.OnGameStart(); // ← 色や内部フラグの初期化
        }

        timeLeft = playSeconds;
        state = State.Playing;

        if (jumpButton) jumpButton.interactable = true; // ← ここで解禁
    }

    void Update()
    {
        if(state != State.Playing) 
        {
            return;

            /*
            if (Mathf.Approximately(timeLeft % 1f, 0f))
            {
                Debug.Log($"[TICK] timeLeft={timeLeft:0.0}, dt={Time.deltaTime:0.000}, scale={Time.timeScale}");
            }
            */
        }

        timeLeft -= Time.deltaTime;

        if(timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame();
        }
        UpdateUI();
    }

    public void UpdateHeight(float height)
    {
        if(height > bestHeight)
        {
            bestHeight = height;
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        heightText.text = $"HEIGHT: {bestHeight:0.00}m";
        timeText.text = $"TIME: {timeLeft:0.0}s";
    }

    void EndGame()
    {
        state = State.Result;
        //jumpButton.interactable = false;
        resultPanel.SetActive(true);
        resultScoreText.text = $"MAX HEIGHT\n{bestHeight:0.00}m";
        SaveBest(bestHeight);
        LoadBest();
    }
    
    void SaveBest(float h)
    {
        if(h > sessionBest) 
        {
            sessionBest = h;
        }

        float best = PlayerPrefs.GetFloat("BB_BEST_HEIGHT", 0f);

        if(h > best)
        {
            PlayerPrefs.SetFloat("BB_BEST_HEIGHT", h);
            PlayerPrefs.Save();
        }
    }

    void LoadBest()
    {
        //★セッション内の記録を優先表示
        float best = Mathf.Max(PlayerPrefs.GetFloat("BB_BEST HEIGHT", 0f), sessionBest);
        bestText.text = $"BEST: {best:0.00}m";
    }

    // UI Buttons
    public void OnRetry()
    {
        resultPanel.SetActive(false);
        bestHeight = 0f;
        gameStarted = false;
        StartCoroutine(CountdownRoutine());
    }

    public void OnTitle()
    {
        sessionBest = 0f;
        SceneManager.LoadScene("Title_Game01");
    }
}