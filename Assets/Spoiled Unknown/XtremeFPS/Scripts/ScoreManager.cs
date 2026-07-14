using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace XtremeFPS
{
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance;

        [Header("UI")]
        public TextMeshProUGUI scoreText;
        public TextMeshProUGUI levelText;
        public TextMeshProUGUI timerText;
        public TextMeshProUGUI targetText;

        [Header("Panels")]
        public GameObject levelCompletePanel;
        public GameObject failPanel;
        public GameObject gameCompletePanel;
        public GameObject indicatorPanel;

        [SerializeField]
        private Transform[] levelSpawns;

        [SerializeField]
        private Transform player;

        [Header("Level Config")]
        public int[] targetScores = { 200, 300, 500 };
        public float levelDuration = 60f;

        private int currentLevel = 0;
        private int score = 0;
        private float timer;

        private bool levelEnded;


        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            StartLevel(GameData.SelectedLevel);
        }

        private void Update()
        {
            if (levelEnded)
                return;
        
            timer -= Time.deltaTime;

            timerText.text =
                Mathf.CeilToInt(timer).ToString();

            if (timer <= 0)
            {
                EvaluateLevel();
            }
        }

        public void AddScore(int amount)
        {
            if (levelEnded)
                return;

            score += amount;

            scoreText.text =
                $"Score : {score}";

            targetText.text =
                $"Target : {targetScores[currentLevel]}";
        }

        private void MovePlayerToSpawn(int levelIndex)
        {

            if (player == null)
                return;
            
            Transform spawn = levelSpawns[levelIndex];

            CharacterController cc =
                player.GetComponent<CharacterController>();

            if (cc != null)
                cc.enabled = false;

            player.position =
                levelSpawns[levelIndex].position;

            player.rotation =
                levelSpawns[levelIndex].rotation;

            // Reset velocity jika ada Rigidbody
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            if (cc != null)
                cc.enabled = true;

            Debug.Log($"Player moved to spawn {levelIndex}: {player.position}");
        }

        private void StartLevel(int levelIndex)
        {
            currentLevel = levelIndex;

            score = 0;
            timer = levelDuration;
            levelEnded = false;

            MovePlayerToSpawn(levelIndex);

            levelText.text =
                $"Level {currentLevel + 1}";

            scoreText.text = "Score : 0";

            targetText.text =
                $"Target : {targetScores[currentLevel]}";

            timerText.text =
                levelDuration.ToString("0") + "seconds";
            
            indicatorPanel.SetActive(true);
            
            if (levelCompletePanel)
                levelCompletePanel.SetActive(false);

            if (failPanel)
                failPanel.SetActive(false);

            if (gameCompletePanel)
                gameCompletePanel.SetActive(false);
        }

        private void EvaluateLevel()
        {
            levelEnded = true;

            int target = targetScores[currentLevel];

            if (score >= target)
            {
                LevelSuccess();
            }
            else
            {
                LevelFailed();
            }
        }

        private void LevelSuccess()
        {
            Time.timeScale = 0;

            if (currentLevel >= targetScores.Length - 1)
            {
                gameCompletePanel.SetActive(true);
            }
            else
            {
                levelCompletePanel.SetActive(true);
            }
            indicatorPanel.SetActive(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void LevelFailed()
        {
            Time.timeScale = 0;

            failPanel.SetActive(true);
            indicatorPanel.SetActive(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void NextLevel()
        {
            Time.timeScale = 1;

            StartLevel(currentLevel + 1);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void RetryLevel()
        {
            Time.timeScale = 1;

            StartLevel(currentLevel);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void BackMainMenu()
        {
            SceneManager.LoadScene("mainMenu");
        }
    }
}