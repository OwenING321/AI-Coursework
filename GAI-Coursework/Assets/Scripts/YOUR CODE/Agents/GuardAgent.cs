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

    void Update()
    {
        Vector3 directonToEnemy = (allyAgent.nearestEnemyAgent.transform.position - transform.position).normalized;

        transform.up = directonToEnemy; // Look at enemy

        IsAimingEnemy = false;

        if (allyAgent.nearestEnemyAgent == null) return;

        float distance = Vector3.Distance(transform.position, allyAgent.nearestEnemyAgent.transform.position);


        if (distance <= distanceToShoot) // if in range, shoot
        {
            if (GameData.Instance.AllyRocketsAvailable > 0)
            {
                allyAgent.AttackWith(Attack.AttackType.Rocket);
            }
            else
            {
                allyAgent.AttackWith(Attack.AttackType.AllyGun);
            }


        }

    }

}
