using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform[] spawnpoints;
    [SerializeField] private GameObject[] enemyPrefabs;

    private bool[] availableSpawnpoints;
    private bool[] enemySpawned;

    public static EnemySpawner Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        availableSpawnpoints = new bool[spawnpoints.Length];
        enemySpawned = new bool[enemyPrefabs.Length];

        for (int i = 0; i < spawnpoints.Length; i++)
        {
            availableSpawnpoints[i] = true;
        }

        SpawnRandomEnemy();
        SpawnRandomEnemy();
    }

    public void SpawnRandomEnemy()
    {
        int enemyIndex = Random.Range(0, enemyPrefabs.Length);

        if (enemySpawned[enemyIndex])
        {
            SpawnRandomEnemy();
            return;
        }

        for (int i = 0; i < spawnpoints.Length; i++)
        {
            if (availableSpawnpoints[i])
            {
                availableSpawnpoints[i] = false;
                enemySpawned[enemyIndex] = true;

                GameObject newEnemy = Instantiate(enemyPrefabs[enemyIndex],
    spawnpoints[i].position,
    spawnpoints[i].rotation);

                EnemyBase enemy = newEnemy.GetComponent<EnemyBase>();

                enemy.enemyIndex = enemyIndex;
                enemy.spawnpointIndex = i;

                return;
            }
        }
    }

    public void Despawn(int enemyIndex, int spawnpointIndex)
    {
        enemySpawned[enemyIndex] = false;
        availableSpawnpoints[spawnpointIndex] = true;
    }
}