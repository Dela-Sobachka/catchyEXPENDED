using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject[] objectPrefabs;
    public float spawnInterval = 1.5f;
    public float spawnWidth = 8f;
    public float gravityScale = 1f;

    public void UpdateSpawner(GameObject[] newPrefabs, float newInterval, float newGravity)
    {
        objectPrefabs = newPrefabs;
        spawnInterval = newInterval;
        gravityScale = newGravity;

        CancelInvoke("SpawnObject");
        InvokeRepeating("SpawnObject", 1f, spawnInterval);
    }

    void SpawnObject()
    {
        if (!GameManager.instance.isPlaying) return;
        if (objectPrefabs.Length == 0) return;

        int randomIndex = Random.Range(0, objectPrefabs.Length);
        GameObject objectToSpawn = objectPrefabs[randomIndex];
        float randomX = Random.Range(-spawnWidth, spawnWidth);
        Vector3 spawnPosition = new Vector3(randomX, transform.position.y, 0);

        GameObject spawnedObj = Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);

        Rigidbody2D rb = spawnedObj.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = gravityScale;
        }
    }
}