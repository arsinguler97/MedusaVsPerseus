using UnityEngine;
using UnityEngine.UI;

public class EyeController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image characterImage;          // Character's UI image
    [SerializeField] private Sprite[] eyeSprites;           // 7 frames (0 = fully open → 6 = fully closed

    [Header("Input Settings")]
    [SerializeField] private KeyCode spamKey = KeyCode.A;   // Key to spam for keeping eyes open

    [Header("Eye Logic Settings")]
    [SerializeField] private float eyeProgress;        // 0 = open, 1 = closed
    [SerializeField] private float decaySpeed = 0.1f;       // How fast the eyes naturally close
    [SerializeField] private float spamPower = 0.05f;       // How much a key press reopens the eyes
    [SerializeField] private float difficultyIncrease = 0.002f; // How much decay speed increases over time

    private void Update()
    {
        // Eyes gradually close over time
        eyeProgress += decaySpeed * Time.deltaTime;

        // Each key press slightly reopens the eyes
        if (Input.GetKeyDown(spamKey))
            eyeProgress -= spamPower;

        // Clamp value between 0 (open) and 1 (closed)
        eyeProgress = Mathf.Clamp01(eyeProgress);

        // Determine current eye frame
        int frame = Mathf.RoundToInt(eyeProgress * (eyeSprites.Length - 1));
        characterImage.sprite = eyeSprites[frame];

        // If eyes are fully closed → this player loses
        if (eyeProgress >= 1f)
            GameManager.Instance.EndGame(gameObject.name);

        // Gradually make the game harder over time
        decaySpeed += Time.deltaTime * difficultyIncrease;
    }
}