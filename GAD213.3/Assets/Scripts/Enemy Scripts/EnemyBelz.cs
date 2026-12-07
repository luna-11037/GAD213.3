using UnityEngine;

public class EnemyBelz : EnemyBase
{
    [SerializeField] private int requiredCandy = 2;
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

    public void GiveCandy()
    {
        if (CandyManager.Instance.candyAmount >= requiredCandy)
        {
            CandyManager.Instance.GiveCandy(requiredCandy);
            Leave();
        }
    }
}