using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{
    [SerializeField] private int levelIndex;
    public void SelectLevel(int levelIndex)
    {
        GameData.SelectedLevel = levelIndex;

        SceneManager.LoadScene("GamePlay");
    }

    public void BackMainMenu()
    {
        SceneManager.LoadScene("mainMenu");
    }
}