using UnityEngine;
using System.Collections;

public class EnemyBase : MonoBehaviour
{
    public int enemyIndex;
    public int spawnpointIndex;

    protected bool enemyLeft;

    [SerializeField] private GameObject light;
    [SerializeField] private float lightTimer = 0.3f;

    protected void Start()
    {
        light.active = false;
    }
    protected virtual void Tame()
    {
    }

    public virtual void Flash()
    {
        light.active = true;
        StartCoroutine(FlashVisual());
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
        EnemySpawner.Instance.Despawn(enemyIndex, spawnpointIndex);
        Destroy(gameObject);
    }

    protected virtual void Kill()
    {
        if (enemyLeft)
        {
            return;
        }

        EnemySpawner.Instance.gameOver = true;
        EnemySpawner.Instance.DespawnAllExcept(gameObject);
        GameManager.Instance.deathScreen.active = true;
    }

    protected IEnumerator FlashVisual()
    {
        yield return new WaitForSeconds(lightTimer);
        light.active = false;
    }
}