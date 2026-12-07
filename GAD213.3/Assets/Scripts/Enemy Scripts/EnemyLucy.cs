
using UnityEngine;

public class EnemyLucy : EnemyBase
{
    [SerializeField] private int requiredCandy = 2;

    private int previousMethod = 0;
    private int count = 0;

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
        CheckMethod(1);
    }

    public void GiveCandy()
    {
        if (CandyManager.Instance.candyAmount >= requiredCandy)
        {
            CandyManager.Instance.GiveCandy(requiredCandy);
            CheckMethod(2);
        }
    }

    private void CheckMethod(int method)
    {
        if (previousMethod == method)
        {
            count++;
        }
        else
        {
            count = 1;
        }

        previousMethod = method;

        if (count == 3)
        {
            Kill();
        }
        else
        {
            Leave();
        }
    }
}
