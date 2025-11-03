using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Game01Manager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TextMeshProUGUI bestText;
    [SerializeField] GameObject resultPanel;
    [SerializeField] TextMeshProUGUI resultScoreText;

    [SerializeField] private TextMeshProUGUI heightText;

    [Header("Setting")]
    [SerializeField] float playSeconds = 30f;

    private float bestHeight = 0f;
    private float timeLeft;
    private bool playing;

    void Start()
    {
        timeLeft = playSeconds;
        playing = true;
        resultPanel.SetActive(false);
        LoadBest();
        UpdateUI();

    }

    void Update()
    {
        if(!playing) return;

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
        playing = false;
        resultPanel.SetActive(true);
        resultScoreText.text = $"MAX HEIGHT\n{bestHeight:0.00}m";
        SaveBest(bestHeight);
        LoadBest();
    }

    void SaveBest(float h)
    {
        float best = PlayerPrefs.GetFloat("BB_BEST_HEIGHT", 0f);
        if(h > best)
        {
            PlayerPrefs.SetFloat("BB_BEST_HEIGHT", h);
            PlayerPrefs.Save();
        }
    }

    void LoadBest()
    {
        float best = PlayerPrefs.GetFloat("BB_BEST HEIGHT", 0f);
        bestText.text = $"BEST: {best:0.00}m";
    }

    // UI Buttons
    public void OnRetry() => SceneManager.LoadScene("Game01_BouncyBall");
    public void OnTitle() => SceneManager.LoadScene("Title_Game01");
}