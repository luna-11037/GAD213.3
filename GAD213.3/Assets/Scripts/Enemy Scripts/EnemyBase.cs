using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public int enemyIndex;
    public int spawnpointIndex;

    protected virtual void Tame()
    {
    }

    public virtual void Flash()
    {
    }

    protected virtual void Leave()
    {
        EnemySpawner.Instance.Despawn(enemyIndex, spawnpointIndex);
        Destroy(gameObject);
    }

    protected virtual void Kill()
    {
        EnemySpawner.Instance.Despawn(enemyIndex, spawnpointIndex);
        Destroy(gameObject);
    }
}