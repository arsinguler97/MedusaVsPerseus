using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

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
        StartCoroutine(ReloadLevelAsync(sceneName));
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        StartCoroutine(LoadMainMenuAsync());
    }

    private IEnumerator ReloadLevelAsync(string sceneName)
    {
        if (SceneManager.GetSceneByName(sceneName).isLoaded)
            yield return SceneManager.UnloadSceneAsync(sceneName);

        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
    }

    private IEnumerator LoadMainMenuAsync()
    {
        if (SceneManager.GetSceneByName("GameScene").isLoaded)
            yield return SceneManager.UnloadSceneAsync("GameScene");

        if (!SceneManager.GetSceneByName("MainMenu").isLoaded)
            yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
    }
}