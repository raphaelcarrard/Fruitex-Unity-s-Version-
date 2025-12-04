using UnityEngine;

public class Fruit : MonoBehaviour
{

    [Header("Prefabs")]
    public GameObject halfPrefabLeft;
    public GameObject halfPrefabRight;
    public GameObject juiceParticlePrefab;

    [Header("Physics")]
    public float spawnUpForceMin = 6f;
    public float spawnUpForceMax = 9f;
    public float spawnUpTorqueMin = -10f;
    public float spawnUpTorqueMax = 10f;

    [Header("Score")]
    public int scoreValue = 1;

    [HideInInspector]
    public bool IsSliced = false;

    Rigidbody2D rb;
    CircleCollider2D col;
    SpriteRenderer sr;

    public bool isBomb = false;

    private float minY = -7f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = rb.GetComponent<CircleCollider2D>();
        sr = col.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!isBomb && !IsSliced && transform.position.y < minY)
        {
            GameManager.instance?.LoseLife();
            Destroy(gameObject);
        }
    }

    public float GetRadius()
    {
        if (col)
        {
            return col.radius * Mathf.Max(transform.localScale.x, transform.localScale.y);
        }
        if (sr)
        {
            return Mathf.Max(sr.bounds.extents.x, sr.bounds.extents.y);
        }
        return 0.5f;
    }

    public void Initialize(Vector2 initVelocity)
    {
        if (rb)
        {
            rb.linearVelocity = initVelocity;
        }
        float torque = Random.Range(spawnUpTorqueMin, spawnUpTorqueMax);
        if (rb)
        {
            rb.AddTorque(torque);
        }
    }

    public void Slice(Vector2 linePointA, Vector2 linePointB)
    {
        if (IsSliced)
        {
            return;
        }
        if (isBomb)
        {
            if (IsSliced)
            {
                return;
            }
            IsSliced = true;
            GameManager.instance?.LoseLife();
            if (juiceParticlePrefab)
            {
                var p = Instantiate(juiceParticlePrefab, transform.position, Quaternion.identity);
                Destroy(p, 2f);
            }
            AudioManager.instance?.PlayBombSound();
            Destroy(gameObject, 0.05f);
            return;
        }
        if (col)
        {
            col.enabled = false;
        }
        if (sr)
        {
            sr.enabled = false;
        }
        if (juiceParticlePrefab)
        {
            var p = Instantiate(juiceParticlePrefab, transform.position, Quaternion.identity);
            Destroy(p, 2f);
        }
        if (halfPrefabLeft)
        {
            var left = Instantiate(halfPrefabLeft, transform.position, transform.rotation);
            NotifyHalf(left, true);
        }
        if (halfPrefabRight)
        {
            var right = Instantiate(halfPrefabRight, transform.position, transform.rotation);
            NotifyHalf(right, false);
        }
        AudioManager.instance?.PlaySliceSound();
        GameManager.instance?.AddScore(scoreValue);
        Destroy(gameObject, 0.05f);
    }

    void NotifyHalf(GameObject half, bool left)
    {
        Rigidbody2D halfRb = half.GetComponent<Rigidbody2D>();
        if (halfRb != null)
        {
            Vector2 dir = (left) ? Vector2.left : Vector2.right;
            float force = Random.Range(2f, 5f);
            Vector2 randomUp = Vector2.up * Random.Range(1f, 3f);
            halfRb.AddForce((dir * force) + randomUp, ForceMode2D.Impulse);
            halfRb.AddTorque(Random.Range(-8f, 8f));
        }
        Destroy(half, 4f);
    }
}
