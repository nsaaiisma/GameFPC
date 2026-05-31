/*Copyright © Spoiled Unknown*/
/*2024*/

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace XtremeFPS
{
    [AddComponentMenu("Spoiled Unknown/XtremeFPS/Score Manager")]
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        [Header("UI References")]
        public TextMeshProUGUI scoreText;
        public TextMeshProUGUI levelGoalText;
        public TextMeshProUGUI levelStateText;
        public TextMeshProUGUI currentLevelText;
        public GameObject levelCompletePanel;
        public Button nextLevelButton;
        public GameObject allLevelsCompletePanel;
        public Button finishAllButton;

        [Header("Level Settings")]
        public int startingScore = 0;
        public int[] levelTargets = new int[] { 200, 400 };
        public float nextLevelDelay = 2f;
        public bool requireButtonClick = true;

        private int score;
        private int currentLevelIndex;
        private bool gameComplete;
        private bool levelPaused;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            score = startingScore;
            currentLevelIndex = 0;
            gameComplete = false;
            levelPaused = false;

            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);
            if (allLevelsCompletePanel != null)
                allLevelsCompletePanel.SetActive(false);

            // Setup button listeners
            if (nextLevelButton != null)
                nextLevelButton.onClick.AddListener(OnNextLevelClicked);
            if (finishAllButton != null)
                finishAllButton.onClick.AddListener(OnFinishAllClicked);

            UpdateLevelUI();
        }

        public void AddScore(int amount)
        {
            if (gameComplete)
                return;

            score += amount;
            UpdateLevelUI();
            CheckLevelProgress();
        }

        public void ResetScore()
        {
            // Resume game jika ada pause
            if (levelPaused)
            {
                Time.timeScale = 1f;
                levelPaused = false;
            }

            score = startingScore;
            currentLevelIndex = 0;
            gameComplete = false;
            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);
            if (allLevelsCompletePanel != null)
                allLevelsCompletePanel.SetActive(false);
            UpdateLevelUI();
        }

        private void UpdateLevelUI()
        {
            int target = GetCurrentLevelTarget();
            if (scoreText != null)
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
                scoreText.SetText(gameComplete
                    ? $"Score: {score} / {target}"
                    : $"Score: {score} / {target}");

            if (levelGoalText != null)
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
            {
                if (gameComplete)
                {
                    levelGoalText.SetText("Semua level selesai");
                }
                else
                {
                    levelGoalText.SetText($"Level {currentLevelIndex + 1} - Dibutuhkan: {target} poin");
                }
            }

            if (currentLevelText != null)
            {
                if (gameComplete)
                    currentLevelText.SetText("-");
                else
                    currentLevelText.SetText($"Level {currentLevelIndex + 1}");
            }
        }

        private int GetCurrentLevelTarget()
        {
            if (currentLevelIndex >= 0 && currentLevelIndex < levelTargets.Length)
                return levelTargets[currentLevelIndex];
            return 0;
        }

        private void CheckLevelProgress()
        {
            while (!gameComplete && score >= GetCurrentLevelTarget())
            {
                if (currentLevelIndex >= levelTargets.Length - 1)
                {
                    CompleteAllLevels();
                    break;
                }

                CompleteCurrentLevel();
                currentLevelIndex++;
                UpdateLevelUI();

                if (score >= GetCurrentLevelTarget())
                    continue;

                break;
            }
        }

        private void CompleteCurrentLevel()
        {
            // Pause game
            Time.timeScale = 0f;
            levelPaused = true;

            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(true);
                if (levelStateText != null)
                {
                    levelStateText.SetText($"Level {currentLevelIndex + 1} selesai! Mulai level {currentLevelIndex + 2}...");
                }
            }

            if (requireButtonClick && nextLevelButton != null)
            {
                // Button akan handle lanjut ke level berikutnya
                return;
            }

            StartCoroutine(HideLevelCompletePanel());
        }

        private void OnNextLevelClicked()
        {
            if (!levelPaused || !requireButtonClick)
                return;

            // Resume game
            Time.timeScale = 1f;
            levelPaused = false;

            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);

            UpdateLevelUI();
        }

        private IEnumerator HideLevelCompletePanel()
        {
            yield return new WaitForSecondsRealtime(nextLevelDelay);

            if (!levelPaused)
                yield break;

            // Resume game
            Time.timeScale = 1f;
            levelPaused = false;

            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);

            UpdateLevelUI();
        }

        private void CompleteAllLevels()
        {
            // Pause game
            Time.timeScale = 0f;
            levelPaused = true;
            gameComplete = true;

            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);

            if (allLevelsCompletePanel != null)
            {
                allLevelsCompletePanel.SetActive(true);
            }

            if (levelStateText != null)
                levelStateText.SetText("Semua level selesai!");

            UpdateLevelUI();
        }

        private void OnFinishAllClicked()
        {
            if (!levelPaused || !gameComplete)
                return;

            // Resume game
            Time.timeScale = 1f;
            levelPaused = false;

            if (allLevelsCompletePanel != null)
                allLevelsCompletePanel.SetActive(false);

            // Bisa add logika untuk return ke menu atau load scene berikutnya
        }
    }
}
