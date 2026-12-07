using UnityEngine;
using TMPro;

public class CandyManager : MonoBehaviour
{
    public static CandyManager Instance;

    [SerializeField] private TMP_Text candyText;

    public int candyAmount;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        candyAmount = 3;
        UpdateCandyUI();
    }

    public void GiveCandy(int amount)
    {
        if (candyAmount >= amount)
        {
            candyAmount -= amount;
            UpdateCandyUI();
        }
    }

    public void UpdateCandyUI()
    {
        candyText.text = "Candy: " + candyAmount;
    }

    public void AddCandy(int amount)
    {
        candyAmount += amount;
        UpdateCandyUI();
    }
}