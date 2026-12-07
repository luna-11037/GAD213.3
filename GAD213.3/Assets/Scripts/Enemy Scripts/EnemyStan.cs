using UnityEngine;

public class EnemyStan : EnemyBase
{
    [SerializeField] private float timer = 5f;

    private float currentTime;
    [SerializeField] private EnemyTimerBar timerBar;

    private void Update()
    {
        currentTime += Time.deltaTime;

        timerBar.UpdateBar(timer - currentTime, timer);

        if (currentTime >= timer)
        {
            CandyManager.Instance.StartCandyEvent();
            Leave();
        }
    }

    public override void Flash()
    {
        CandyManager.Instance.GiveCandy(1);
        Leave();
    }
}
