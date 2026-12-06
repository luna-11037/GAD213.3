using UnityEngine;

public class EnemyLevi : EnemyBase
{
    [SerializeField] private float killTime = 10f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= killTime)
        {
            Kill();
        }
    }

    public override void Flash()
    {
        Debug.Log("LEVI FLASHED");
        Leave();
    }
}