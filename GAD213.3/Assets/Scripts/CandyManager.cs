
using UnityEngine;
using TMPro;
using System.Collections;

public class CandyManager : MonoBehaviour
{
    public static CandyManager Instance;

    [SerializeField] private TMP_Text candyText;

    [Header("Stan's Candy Event")]
    [SerializeField] private GameObject candyPrefab;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private int candyCount = 4;
    [SerializeField] private float collectTime = 5f;
    [SerializeField] private Transform[] candySpawnpoints;

    private GameObject[] spawnedCandies;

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

    public void AddCandy(int amount)
    {
        candyAmount += amount;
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

    public void StartCandyEvent()
    {
        StartCoroutine(CandyEvent());
    }

    private IEnumerator CandyEvent()
    {
        spawnedCandies = new GameObject[candySpawnpoints.Length];

        for (int i = 0; i < candySpawnpoints.Length; i++)
        {
            spawnedCandies[i] = Instantiate(
                candyPrefab,
                candySpawnpoints[i].position,
                Quaternion.identity
            );
        }

        yield return new WaitForSeconds(collectTime);

        foreach (GameObject candy in spawnedCandies)
        {
            if (candy != null)
            {
                Destroy(candy);
            }
        }
    }

}
