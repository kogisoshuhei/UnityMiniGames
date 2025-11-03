using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class StartPanelController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private string gameSceneName = "Game01_BouncyBall";

    void Start() => titleText.text = GameTitleProvider.GetTitle();

    public void OnClickStart() => SceneManager.LoadScene(gameSceneName);
}