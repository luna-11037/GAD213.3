using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public int enemyIndex;
    public int spawnpointIndex;

    protected bool enemyLeft;

    protected virtual void Tame()
    {
    }

    public virtual void Flash()
    {
    }

    protected virtual void Leave()
    {
        if (EnemySpawner.Instance.gameOver)
        {
            return;
        }
        enemyLeft = true;
        Despawn();
    }

    public void Despawn()
    {
        Debug.Log("DESPAWNING: " + gameObject.name);

        EnemySpawner.Instance.Despawn(enemyIndex, spawnpointIndex);
        Destroy(gameObject);
    }

    protected virtual void Kill()
    {
        if(enemyLeft)
        {
            return;
        }

        EnemySpawner.Instance.gameOver = true;
        EnemySpawner.Instance.DespawnAllExcept(gameObject);
        GameManager.Instance.deathScreen.active = true;
    }
}