
using UnityEngine;

public class EnemyLucy : EnemyBase
{
    [SerializeField] private int requiredCandy = 2;

    [SerializeField] private float killTime = 10f;

    private float timer;

    [SerializeField] private EnemyTimerBar timerBar;

    private void Update()
    {
        timer += Time.deltaTime;

        timerBar.UpdateBar(killTime - timer, killTime);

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
        if (EnemySpawner.Instance.lucyPreviousMethod == method)
        {
            EnemySpawner.Instance.lucyCount++;
        }
        else
        {
            EnemySpawner.Instance.lucyCount = 1;
        }

        EnemySpawner.Instance.lucyPreviousMethod = method;

        if (EnemySpawner.Instance.lucyCount >= 3)
        {
            Kill();
        }
        else
        {
            Leave();
        }
    }
}
