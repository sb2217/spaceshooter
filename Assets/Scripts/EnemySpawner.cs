using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject redEnemy;
    public GameObject purpleEnemy;

    public float minX = -7f;
    public float maxX = 7f;
    public float spawnY = 6f;

    public float spawnDelay = 2f;

    private bool spawning = true;

    void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        while (spawning)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(spawnDelay);
        }
    }

    void SpawnEnemy()
    {
        float x = Random.Range(minX, maxX);
        Vector3 spawnPosition = new Vector3(x, spawnY, 0);

        GameObject enemy = redEnemy;

        if (Random.Range(0, 2) == 1)
        {
            enemy = purpleEnemy;
        }

        Instantiate(enemy, spawnPosition, Quaternion.identity);
    }

    public void StopSpawning()
    {
        spawning = false;
    }
}
