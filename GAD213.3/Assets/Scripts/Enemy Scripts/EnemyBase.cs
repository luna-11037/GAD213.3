
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    public GameObject enemyCharacter;
    public static EnemyBase Instance;

    private void Awake()
    {
        if (Instance == null) { 

            Instance = this; }
        else
        {
            Destroy(gameObject);
        }
    }

    protected virtual void Tame()
    {
    }

    protected virtual void Leave()
    {
        Destroy(gameObject);
    }

    protected virtual void Kill()
    {
        Destroy(gameObject);
    }
}
