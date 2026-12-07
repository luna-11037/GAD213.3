using UnityEngine;

public class CandyPickup : MonoBehaviour
{
    private void OnMouseDown()
    {
        CandyManager.Instance.AddCandy(1);
        Destroy(gameObject);
    }
}
