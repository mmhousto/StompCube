using UnityEngine;
using UnityEngine.UI;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Button spawnButton;
    public Transform spawnPos;
    public int waveCount = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnButton.onClick.AddListener(SpawnEnemy); // Adds SpawnEnemy method to button's OnClick Event
        SpawnEnemy(20); // Testing
    }

    private void Update()
    {
        int enemiesLeft = GameObject.FindGameObjectsWithTag("Enemy").Length;
        if(enemiesLeft <= 0)
        {
            waveCount++;
            SpawnEnemy(waveCount*2);
        }
    }

    private void OnDestroy()
    {
        spawnButton.onClick.RemoveListener(SpawnEnemy); // Removes method from OnClick Event
    }

    void SpawnEnemy()
    {
        //Enemy spawned at position (x, y, z).
        Instantiate(enemyPrefab, spawnPos.position, Quaternion.identity); // Spawns enemy
    }

    void SpawnEnemy(int enemies)
    {
        for (int i = 0; i < enemies; i++)
        {
            //Enemy spawned at position (x, y, z).
            Instantiate(enemyPrefab, spawnPos.position, Quaternion.identity); // Spawns enemy
        }
    }
}
