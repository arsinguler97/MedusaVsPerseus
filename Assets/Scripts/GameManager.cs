using UnityEngine;
using UnityEngine.UI;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private Text winText;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private Button playAgainButton;
    [SerializeField] private Button mainMenuButton;

    private bool _gameEnded;

    protected override void Awake()
    {
        base.Awake();

        winText.gameObject.SetActive(false);
        resultPanel.SetActive(false);

        playAgainButton.onClick.AddListener(RestartGame);
        mainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    public void EndGame(string loser)
    {
        if (_gameEnded) return;
        _gameEnded = true;

        winText.text = loser.Contains("Medusa") ? "Perseus Wins!" : "Medusa Wins!";
        winText.gameObject.SetActive(true);
        resultPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;
        LevelManager.Instance.LoadLevel("GameScene");
    }

    private void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        LevelManager.Instance.LoadMainMenu();
    }
}