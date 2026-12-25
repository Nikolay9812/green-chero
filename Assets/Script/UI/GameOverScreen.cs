using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverScreen : MonoBehaviour
{
    public float showDelay = 1f;
    public GameObject panel;
    public Text titleText;

    public Text buttonText;

    public Button retryButton;

    void Awake()
    {
        Time.timeScale = 1f;
        panel.SetActive(false);
        retryButton.onClick.AddListener(Retry);
    }

    void OnEnable()
    {
        PlayerHealth.Died += OnPlayerDied;
        ChapterManager.ChapterCleared += OnStageCleared;
    }
    void OnDisable()
    {
        PlayerHealth.Died -= OnPlayerDied;
        ChapterManager.ChapterCleared -= OnStageCleared;
    }

    void OnPlayerDied()
    {
        Invoke(nameof(ShowGameOver), showDelay);
    }

    void OnStageCleared()
    {
        Show("STAGE CLEAR", "PLAY AGAIN");
    }

    void ShowGameOver()
    {
        Show("GAME OVER", "RETRY");
    }

    void Show(string title, string buttonLabel)
    {
        titleText.text = title;
        buttonText.text = buttonLabel;
        panel.SetActive(true);
        Time.timeScale = 0f; // freeze enemies and bullets
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        Scene scene = SceneManager.GetActiveScene();

        if (scene.buildIndex >= 0)
        {
            SceneManager.LoadScene(scene.buildIndex);
        }
        else
        {
            Debug.LogError("Add scene in Build Profiles -> Scene List");
        }
    }
}
