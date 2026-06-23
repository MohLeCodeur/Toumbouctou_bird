using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject prefab;
    public float spawnRate = 1f;
    public float minHeight = -1f;
    public float maxHeight = 1f;

    private float timer;

    private void OnEnable()
    {
        timer = spawnRate; // Spawn immediately at start
    }

    private void Update()
    {
        float currentSpawnRate = spawnRate;
        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null)
        {
            // Spawn faster as score increases, down to a minimum of 0.8 seconds
            currentSpawnRate = Mathf.Max(spawnRate - (gm.GetScore() * 0.05f), 0.8f);
        }

        timer += Time.deltaTime;

        if (timer >= currentSpawnRate)
        {
            Spawn();
            timer = 0f;
        }
    }

    private void Spawn()
    {
        if (prefab != null)
        {
            GameObject pipes = Instantiate(prefab, transform.position, Quaternion.identity);
            pipes.transform.position += Vector3.up * Random.Range(minHeight, maxHeight);
        }
    }
}
