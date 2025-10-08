using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private TextMeshProUGUI winText;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private Button playAgainButton;
    [SerializeField] private Button mainMenuButton;

    private float _medusaProgress;
    private float _perseusProgress;
    private bool _gameEnded;

    private bool _medusaReported;
    private bool _perseusReported;
    
    public bool IsGameOver => _gameEnded;

    protected override void Awake()
    {
        base.Awake();
        winText.gameObject.SetActive(false);
        resultPanel.SetActive(false);

        playAgainButton.onClick.AddListener(RestartGame);
        mainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    public void ReportEyeProgress(string name, float progress)
    {
        if (_gameEnded) return;

        if (name.Contains("Medusa"))
        {
            _medusaProgress = progress;
            _medusaReported = true;
        }
        else
        {
            _perseusProgress = progress;
            _perseusReported = true;
        }
    }

    private void LateUpdate()
    {
        if (_gameEnded) return;

        if (_medusaReported && _perseusReported)
        {
            CheckForGameEnd();
            _medusaReported = false;
            _perseusReported = false;
        }
    }

    private void CheckForGameEnd()
    {
        if (_medusaProgress >= 1f && _perseusProgress >= 1f)
        {
            EndGame("Draw!");
        }
        else if (_medusaProgress >= 1f)
        {
            EndGame("Perseus Wins!");
        }
        else if (_perseusProgress >= 1f)
        {
            EndGame("Medusa Wins!");
        }
    }

    private void EndGame(string result)
    {
        _gameEnded = true;
        winText.text = result;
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
