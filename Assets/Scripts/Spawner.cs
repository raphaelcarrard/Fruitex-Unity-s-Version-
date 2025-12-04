using UnityEngine;

public class Spawner : MonoBehaviour
{

    public GameObject[] fruitPrefabs;
    public float spawnInterval = 0.8f;
    public float xRange = 2.5f;
    public float spawnY = -6f;
    public float upForceMin = 6f;
    public float upForceMax = 9f;
    public float horizontalForceRange = 2.5f;
    public Transform spawnParent;
    float timer = 0f;
    public GameObject bombPrefab;
    public float bombChance = 0.15f;

    void Update()
    {
        timer -= Time.deltaTime;
        if(timer <= 0f)
        {
            SpawnOne();
            timer = spawnInterval;
        }
    }

    void SpawnOne()
    {
        GameObject prefab;
        if (Random.value < bombChance)
        {
            prefab = bombPrefab;
        }
        else
        {
            prefab = fruitPrefabs[Random.Range(0, fruitPrefabs.Length)];
        }
        if (fruitPrefabs == null || fruitPrefabs.Length == 0)
        {
            return;
        }
        Vector3 pos = new Vector3(Random.Range(-xRange, xRange), spawnY, 0f);
        var go = Instantiate(prefab, pos, Quaternion.identity, spawnParent);
        Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
        if (rb)
        {
            float up = Random.Range(upForceMin, upForceMax);
            float horiz = Random.Range(-horizontalForceRange, horizontalForceRange);
            rb.linearVelocity = new Vector2 (horiz, up);
            rb.AddTorque(Random.Range(-10f, 10f));
        }
    }
}
