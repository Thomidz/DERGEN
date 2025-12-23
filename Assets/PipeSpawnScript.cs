using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 2f;
    public float startDelay = 1.2f;   // ✅ delay awal 3 detik
    public float heightoffset = 10f;

    private float timer = 0f;

    void Update()
    {
        // ⏳ TUNGGU 3 DETIK PERTAMA
        if (Time.time < startDelay)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            spawnPipe();
            timer = 0f;
        }
    }

    void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightoffset;
        float highestPoint = transform.position.y + heightoffset;

        Instantiate(
            pipe,
            new Vector3(
                transform.position.x,
                Random.Range(lowestPoint, highestPoint),
                0
            ),
            transform.rotation
        );
    }
}
