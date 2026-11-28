using UnityEngine;

public class LootSpawner : MonoBehaviour
{
    [Header("Loot Settings")]
    [SerializeField] private GameObject[] lootPrefabs;
    [SerializeField] private int spawnCount = 15;
    [SerializeField] private float spawnRadius = 80f;
    [SerializeField] private float spawnHeight = 1.0f;

    private void Start()
    {
        SpawnLoot();
    }

    public void SpawnLoot()
    {
        if (lootPrefabs == null || lootPrefabs.Length == 0)
            return;

        for (int i = 0; i < spawnCount; i++)
        {
            Vector2 rnd = Random.insideUnitCircle * spawnRadius;
            Vector3 pos = transform.position + new Vector3(rnd.x, spawnHeight, rnd.y);
            GameObject prefab = lootPrefabs[Random.Range(0, lootPrefabs.Length)];

            if (prefab != null)
                Instantiate(prefab, pos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
        }
    }
}
