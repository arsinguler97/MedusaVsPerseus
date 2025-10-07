using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private Text winText;      // UI text for winner message
    [SerializeField] private GameObject gameplayUI; // optional: panel with characters etc.
    private bool _gameEnded;

    private void Awake()
    {
        Instance = this;
        winText.gameObject.SetActive(false); // hide at start
    }

    public void EndGame(string loser)
    {
        if (_gameEnded) return; // prevent multiple triggers
        _gameEnded = true;

        if (loser.Contains("Medusa"))
            winText.text = "Perseus Wins!";
        else
            winText.text = "Medusa Wins!";

        winText.gameObject.SetActive(true);

        // optional → freeze gameplay
        Time.timeScale = 0f;
    }
}