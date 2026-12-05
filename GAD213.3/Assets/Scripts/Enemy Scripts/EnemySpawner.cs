using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform[] spawnpoints;
    private bool[] availableSpawnpoints;

    public static EnemySpawner Instance;

    //Also add a despawn function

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

        for (int i = 0; i < spawnpoints.Length; i++)
        {
            availableSpawnpoints[i] = true;
        }
    }

    private void Update()
    {
        for (int i = 0; i < spawnpoints.Length; i++)
        {
            if (availableSpawnpoints[i])
            {
                EnemyBase enemy = EnemyBase.Instance;
                Spawn(enemy.enemyCharacter);
            }
        }

        return;
    }

    public void Spawn(GameObject enemyToSpawn)
    {
        for (int i = 0; i < spawnpoints.Length; i++)
        {
            if (availableSpawnpoints[i])
            {
                availableSpawnpoints[i] = false;

                Instantiate(enemyToSpawn, spawnpoints[i].position, spawnpoints[i].rotation);
                return;
            }
        }
    }
}