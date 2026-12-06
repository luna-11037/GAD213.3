using UnityEngine;

public class Flashlight : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log("Hit: " + hit.collider.name);

                EnemyBase enemy = hit.collider.GetComponentInParent<EnemyBase>();

                if (enemy != null)
                {
                    Debug.Log("Enemy type: " + enemy.GetType().Name);
                    Debug.Log("Enemy detected!");
                    enemy.Flash();
                }
            }
        }
    }
}