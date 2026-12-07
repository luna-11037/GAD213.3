using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform[] spawnpoints;
    [SerializeField] private GameObject[] enemyPrefabs;

    public bool gameOver;

    public int lucyPreviousMethod = 0;
    public int lucyCount = 0;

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

        gameOver = false;

        for (int i = 0; i < spawnpoints.Length; i++)
        {
            availableSpawnpoints[i] = true;
        }

        SpawnRandomEnemy();
        SpawnRandomEnemy();
    }

    public void SpawnRandomEnemy()
    {
        if (gameOver)
        {
            return;
        }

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

        RespawnEnemy();
    }

    public void DespawnAllExcept(GameObject enemyToKeep)
    {
        EnemyBase[] enemies = FindObjectsByType<EnemyBase>(FindObjectsSortMode.None);

        foreach (EnemyBase enemy in enemies)
        {
            if (enemy.gameObject != enemyToKeep)
            {
                enemy.Despawn();
            }
        }
    }

    public void RespawnEnemy()
    {
        StartCoroutine(SpawnDelay());
    }

    private IEnumerator SpawnDelay()
    {
        yield return new WaitForSeconds(1f);
        SpawnRandomEnemy();
    }
}