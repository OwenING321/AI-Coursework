using UnityEngine;

public class CowardAgent : AllyAgent
{
    private FleeBehaviour fleeBehaviour;
    public bool hasFled = false;
   
    protected override void InitialiseFromAwake()
    {

        base.InitialiseFromAwake();
        fleeBehaviour = GetComponent<FleeBehaviour>();
        currentState = AllyState.DEFAULT; // Start as default
       
    }
   
    protected override void CooperativeArbitration()
    {
        
        nearestEnemyAgent = GetNearestAgent(transform.position, GameData.Instance.enemies);

        if (nearestEnemyAgent != null && (nearestEnemyAgent.transform.position - transform.position).magnitude <= 25.0f)
        {
            if (!hasFled) { //Only flee once

            int randomChanceofRunning = Random.Range(0, 100);

            Debug.Log(randomChanceofRunning + " Coward at 67");

            if (randomChanceofRunning < 10 )
            {
                //Debug.Log("Anyone home");
                currentState = AllyState.COWARD;
                fleeBehaviour.fleeTimer = fleeBehaviour.fleeDuration; // Flee for 5 seconds
                hasFled = true;

            }
            }

        }
        base.CooperativeArbitration();
    }


}
 

 


