using UnityEngine;
using System.Collections;

public class PowerUpSpawner : MonoBehaviour
{
    public GameObject healthPowerUp;
    public GameObject shieldPowerUp;
    public GameObject multiPowerUp;
    public GameObject damagePowerUp;

    public float minX = -7f;
    public float maxX = 7f;
    public float spawnY = 6f;

    public float minDelay = 8f;
    public float maxDelay = 15f;

    void Start()
    {
        StartCoroutine(SpawnPowerUps());
    }

    IEnumerator SpawnPowerUps()
    {
        while (true)
        {
            float delay = Random.Range(minDelay, maxDelay);

            yield return new WaitForSeconds(delay);

            SpawnPowerUp();
        }
    }

    void SpawnPowerUp()
    {
        float x = Random.Range(minX, maxX);
        Vector3 spawnPosition = new Vector3(x, spawnY, 0);

        int pick = Random.Range(0, 4);
        GameObject powerUp = healthPowerUp;

        if (pick == 1) powerUp = shieldPowerUp;
        else if (pick == 2) powerUp = multiPowerUp;
        else if (pick == 3) powerUp = damagePowerUp;

        Instantiate(powerUp, spawnPosition, Quaternion.identity);
    }
}
