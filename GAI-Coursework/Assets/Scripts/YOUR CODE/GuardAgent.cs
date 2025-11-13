using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class GuardAgent: MonoBehaviour
{
    private AllyAgent allyAgent;
    private float distanceToShoot = 10f;
    private float distanceToLook = 15f;

    public bool IsAimingEnemy { get; private set; }

    void Awake()
    {
        allyAgent = GetComponent<AllyAgent>();
    }

    void LateUpdate()
    {
        IsAimingEnemy = false;

        if (allyAgent.nearestEnemyAgent == null) return;

        float distance = Vector3.Distance(transform.position, allyAgent.nearestEnemyAgent.transform.position);

        if (distance <= distanceToLook)
        {
            IsAimingEnemy = true;

            Vector3 directionToEnemy = (allyAgent.nearestEnemyAgent.transform.position - transform.position).normalized;
            float angle = Mathf.Atan2(directionToEnemy.y, directionToEnemy.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90);

            if (distance <= distanceToShoot)
            {
                if (GameData.Instance.AllyRocketsAvailable > 0)
                    allyAgent.AttackWith(Attack.AttackType.Rocket);
                else
                    allyAgent.AttackWith(Attack.AttackType.AllyGun);
            }
        }
    }

}
