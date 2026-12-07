using UnityEngine;
using UnityEngine.UI;

public class EnemyTimerBar : MonoBehaviour
{
    [SerializeField] private Slider timerBar;

    public void UpdateBar(float timeLeft, float maxTime)
    {
        timerBar.value = timeLeft / maxTime;
    }
}
