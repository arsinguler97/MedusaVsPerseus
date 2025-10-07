using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : Singleton<LevelManager>
{
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Additive);
    }

    public void LoadLevel(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync("MainMenu");
        SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync("GameScene");
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Additive);    }
}