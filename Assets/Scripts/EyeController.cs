using UnityEngine;
using UnityEngine.UI;

public class EyeController : MonoBehaviour
{
    [SerializeField] private Image characterImage;
    [SerializeField] private Sprite[] eyeSprites;
    [SerializeField] private KeyCode spamKey = KeyCode.A;
    [SerializeField] private float decaySpeed = 0.1f;
    [SerializeField] private float spamPower = 0.05f;
    [SerializeField] private float difficultyIncrease = 0.002f;
    [SerializeField] private string characterName;

    private float eyeProgress;

    public float EyeProgress => eyeProgress;
    public string CharacterName => characterName;

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        eyeProgress += decaySpeed * Time.deltaTime;

        if (Input.GetKeyDown(spamKey))
            eyeProgress -= spamPower;

        eyeProgress = Mathf.Clamp01(eyeProgress);
        int frame = Mathf.RoundToInt(eyeProgress * (eyeSprites.Length - 1));
        characterImage.sprite = eyeSprites[frame];

        decaySpeed += Time.deltaTime * difficultyIncrease;

        GameManager.Instance.ReportEyeProgress(characterName, eyeProgress);
    }
}