using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 10f;

    public float spawnX = 32f;
    public float minY = -2f;
    public float maxY = 2f;

    public float minDistanceY = 1.5f; // ✅ jarak visual aman

    private List<GameObject> activeEnemies = new List<GameObject>();

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitUntil(() => activeEnemies.Count == 0);
            yield return new WaitForSeconds(spawnInterval);

            int spawnCount = Random.Range(1, 3); // 1 atau 2

            List<float> usedY = new List<float>();

            for (int i = 0; i < spawnCount; i++)
            {
                float y = GetRandomYFarFromOthers(usedY);
                usedY.Add(y);
                SpawnEnemy(y);
            }
        }
    }

    float GetRandomYFarFromOthers(List<float> usedY)
    {
        float y;
        int attempt = 0;

        do
        {
            y = Random.Range(minY, maxY);
            attempt++;
        }
        while (!IsFarEnough(y, usedY) && attempt < 20);

        return y;
    }

    bool IsFarEnough(float y, List<float> usedY)
    {
        foreach (float otherY in usedY)
        {
            if (Mathf.Abs(y - otherY) < minDistanceY)
                return false;
        }
        return true;
    }

    void SpawnEnemy(float y)
    {
        Vector2 pos = new Vector2(spawnX, y);
        GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);
        activeEnemies.Add(enemy);
        StartCoroutine(RemoveWhenDestroyed(enemy));
    }

    IEnumerator RemoveWhenDestroyed(GameObject enemy)
    {
        yield return new WaitUntil(() => enemy == null);
        activeEnemies.Remove(enemy);
    }
}
  