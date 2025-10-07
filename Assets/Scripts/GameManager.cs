using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private Text winText;

    private void Awake() => Instance = this;

    public void EndGame(string loser)
    {
        if (loser.Contains("Medusa"))
            winText.text = "Perseus Wins!";
        else
            winText.text = "Medusa Wins!";
    }
}