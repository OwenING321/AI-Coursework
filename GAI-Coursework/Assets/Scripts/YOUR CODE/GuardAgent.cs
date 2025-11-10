using Unity.VisualScripting;
using UnityEngine;

public class GuardAgent : AllyAgent
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private AlignBehaviour alignBehaviour;
    private float distanceToShoot = 10f;
    private Attack.AttackType attackType = Attack.AttackType.AllyGun;
    private bool inDistance = false;

    protected override void InitialiseFromAwake()
    {
        inDistance = false;

    }

    void Start()
    {
        Debug.Log("Hi?");
    }

    private void Update()
    {
        if (inDistance)
        {
            Vector3 directionToEnemy = nearestEnemyAgent.transform.position - transform.position;

            if (directionToEnemy.sqrMagnitude > 0.01f)
            {
                // Align the guard to face the enemy
                SetTargetDirection(directionToEnemy.normalized);
                Debug.Log("Set target direction");
            }

        }
    }

    protected override void CooperativeArbitration()
    {
        //This script should be attached only when the guards are selected.
        base.CooperativeArbitration();

        if (nearestEnemyAgent != null && (nearestEnemyAgent.transform.position - transform.position).magnitude <= distanceToShoot)
        {
            inDistance = true; //Look at enemy

            Debug.Log("WWW");
            
            if(GameData.Instance.AllyRocketsAvailable > 0)  //When in range shoot rockets, if no rockets, shoot gun.  
            {
                attackType = Attack.AttackType.Rocket;
                AttackWith(Attack.AttackType.Rocket);
            }
            else { attackType = Attack.AttackType.AllyGun; AttackWith(Attack.AttackType.AllyGun); }


                              




        }
        else { inDistance = false; }

           

    }

    public void SetTargetDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude > 0.01f)
        {
           direction = direction.normalized;
        }
    }
    
}
