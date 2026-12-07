using UnityEngine;

public class EnemyStan : EnemyBase
{
    [SerializeField] private float timer = 5f;

    private float currentTime;

    private void Update()
    {
        currentTime += Time.deltaTime;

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
