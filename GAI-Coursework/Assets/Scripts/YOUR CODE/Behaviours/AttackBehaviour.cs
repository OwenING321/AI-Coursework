using System.Net;
using UnityEngine;
using UnityEngine.Animations;

public class AttackBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    AllyAgent allyAgent;
    private float distanceToShoot = 15f;
    private float distanceToMelee = 2f;
   

    void Start()
    {
        allyAgent = GetComponent<AllyAgent>();

    }

    // Update is called once per frame
    void Update()
    {
        if (allyAgent == null || allyAgent.nearestEnemyAgent == null) { 
            return;
        }

        float distance = Vector3.Distance(transform.position, allyAgent.nearestEnemyAgent.transform.position);

        Vector3 directonToEnemy = (allyAgent.nearestEnemyAgent.transform.position - transform.position).normalized;


                //Use Melee if close 
                if (distance <= distanceToMelee && allyAgent.CanAttack(Attack.AttackType.Melee))
               {
                  allyAgent.AttackWith(Attack.AttackType.Melee);

               }
                 if (distance <= distanceToShoot && allyAgent.CanAttack(Attack.AttackType.AllyGun)) {

                    allyAgent.AttackWith(Attack.AttackType.AllyGun);

                } //Use Gun if not close enough for Melee
            
        

  
    }
    

}