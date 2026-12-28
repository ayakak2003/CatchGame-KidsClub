using UnityEngine;

public class FlagSpawner : MonoBehaviour
{
    public GameObject flagPrefab;
    public float spawnInterval = 1.5f;
    public float limitX = 8f;
    public float spawnY = 6f;

    void Start()
    {
        // Call SpawnFlag after 1 second, then every spawnInterval seconds
        InvokeRepeating("SpawnFlag", 1f, spawnInterval);
    }

    void SpawnFlag()
    {
        float randomX = Random.Range(-limitX, limitX);
        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);

        Instantiate(flagPrefab, spawnPosition, Quaternion.identity);
    }
}
