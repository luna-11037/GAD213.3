using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class EnemyLevi : EnemyBase
{
    [SerializeField] private float killTime = 10f;

    [SerializeField] private EnemyTimerBar timerBar;
    private float timer;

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
        Leave();
    }
}