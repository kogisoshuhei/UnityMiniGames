using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Game02Manager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TextMeshProUGUI resultScoreText;

    private float playTime = 0f;
    private bool playing = true;

    void Start()
    {
        resultPanel.SetActive(false);
    }

    void Update()
    {
        if(!playing)
        {
            return;
        }

        playTime += Time.deltaTime;
        timeText.text = $"TIME: {playTime:0.0}s";
        scoreText.text = $"SCORE: {(int)(playTime * 10)}";
    }

    public void EndGame()
    {
        playing = false;
        resultPanel.SetActive(true);
        resultScoreText.text = $"SCORE\n{(int)(playTime * 10)}";
    }

    public void OnRetyu() => SceneManager.LoadScene("Game02_TapRunner");
    public void OnTitle() => SceneManager.LoadScene("Title_Game02");

}
