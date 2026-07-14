using UnityEngine;

public class GameScoreManager : MonoBehaviour
{
    public static GameScoreManager Instance;

    public int CurrentScore;
    public int RequiredScore;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetResult(int currentScore, int requiredScore)
    {
        CurrentScore = currentScore;
        RequiredScore = requiredScore;
    }
}