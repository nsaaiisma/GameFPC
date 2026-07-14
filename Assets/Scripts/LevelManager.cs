using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public Transform player;

    public Transform[] levelSpawns;

    private int currentLevel = 0;

    public void NextLevel()
    {
        currentLevel++;

        if (currentLevel >= levelSpawns.Length)
        {
            Debug.Log("Game Complete");
            return;
        }

        player.position = levelSpawns[currentLevel].position;
        player.rotation = levelSpawns[currentLevel].rotation;
    }
}
