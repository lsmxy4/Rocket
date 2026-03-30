using UnityEngine;

public class StarMovement : MonoBehaviour
{
    public GameObject starPrefab;

    public bool isSpawner = true;
    public float spawnInterval = 0.5f;
    public float minX = -8f;
    public float maxX = 8f;
    public float spawnY = 6f;

    public float fallSpeed = 2f;
    public float destroyY = -6f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (isSpawner)
        {
            InvokeRepeating(nameof(SpawnStar), 1f, spawnInterval);
            transform.position = new Vector3(0f, 4f, 0f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!isSpawner
)
        {
            transform.Translate
            (Vector3.down * fallSpeed * Time.deltaTime);
            if
            (transform.position.y < destroyY
            )
            {
                Destroy(gameObject);
            }
        }
    }
    void SpawnStar()
    {
        if (starPrefab == null) return;
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0f);
        GameObject newStar = Instantiate(starPrefab, spawnPosition, Quaternion.identity);
        StarMovement starScript = newStar.GetComponent<StarMovement>();
        if (starScript != null)
        {
            starScript.isSpawner = false;
        }
    }
}
