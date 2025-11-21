 using UnityEngine;

public class LookAtBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private float distanceToLook = 20f;
    private AllyAgent allyAgent;

    void Start()
    {
        allyAgent = GetComponent<AllyAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(transform.position, allyAgent.nearestEnemyAgent.transform.position);

        if (distance <= distanceToLook)
        {
            Vector3 directionToEnemy = (allyAgent.nearestEnemyAgent.transform.position - transform.position).normalized;

            float angle = Mathf.Atan2(directionToEnemy.y, directionToEnemy.x) * Mathf.Rad2Deg; //convert directon into an angle
            transform.rotation = Quaternion.Euler(0, 0, angle - 90);
        }
    }
}
