using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelResultUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text neededScoreText;
    [SerializeField] private TMP_Text getScoreText;

    [Header("Scene")]
    [SerializeField] private string currentLevelScene;
    [SerializeField] private string nextLevelScene;

    private void Start()
    {
        if (GameScoreManager.Instance == null)
            return;

        neededScoreText.text =
            $"Target Score : {GameScoreManager.Instance.RequiredScore}";

        getScoreText.text =
            $"Your Score : {GameScoreManager.Instance.CurrentScore}";
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene(currentLevelScene);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void NextLevel()
    {
        if (!string.IsNullOrEmpty(nextLevelScene))
        {
            SceneManager.LoadScene(nextLevelScene);
        }
    }
}