using System.Net;
using UnityEngine;
using UnityEngine.Animations;

public class AttackBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    AllyAgent allyAgent;
    private float distanceToShoot = 15f;
    private float distanceToLook = 20f;
    private float distanceToMelee = 2f;
    private bool IsAimingEnemy = false;

    void Start()
    {
        allyAgent = GetComponent<AllyAgent>();

    }

    // Update is called once per frame
    void Update()
    {

        float distance = Vector3.Distance(transform.position, allyAgent.nearestEnemyAgent.transform.position);

        //Look at Enemy

        if (distance <= distanceToLook)
        {
            IsAimingEnemy = true;

            Vector3 directionToEnemy = (allyAgent.nearestEnemyAgent.transform.position - transform.position).normalized;

            float angle = Mathf.Atan2(directionToEnemy.y, directionToEnemy.x) * Mathf.Rad2Deg; //convert directon into an angle
            transform.rotation = Quaternion.Euler(0, 0, angle - 90);

            //Shoot AllyGun

            if (distance <= distanceToShoot)
            {
            
                    allyAgent.AttackWith(Attack.AttackType.AllyGun);

            }

            //Use Melee
            if (distance <= distanceToMelee)
            {
                allyAgent.AttackWith(Attack.AttackType.Melee);

            }


        }
    }

}