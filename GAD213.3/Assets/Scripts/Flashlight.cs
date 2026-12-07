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
                EnemyBase enemy = hit.collider.GetComponentInParent<EnemyBase>();

                if (enemy != null)
                {
                    enemy.Flash();
                }
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                EnemyBelz belz = hit.collider.GetComponentInParent<EnemyBelz>();

                if (belz != null)
                {
                    belz.GiveCandy();
                }

                EnemyLucy lucy = hit.collider.GetComponentInParent<EnemyLucy>();

                if (lucy != null)
                {
                    lucy.GiveCandy();
                }
            }

        }
    }
}