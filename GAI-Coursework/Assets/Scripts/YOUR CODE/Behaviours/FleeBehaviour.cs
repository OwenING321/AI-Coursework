using UnityEngine;
using UnityEngine.UIElements;
using static AllyAgent;

public class FleeBehaviour : SteeringBehaviour
{

    private bool isFleeing;
    public float fleeDuration = 3f;
    public float fleeTimer = 0f;
    private AllyAgent allyAgent;
    private CowardAgent cowardAgent;
    

  
    
    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        allyAgent = steeringAgent as AllyAgent;

        var AllySteeringAgent = steeringAgent as AllyAgent;
        Vector3 targetPosition = transform.position;
        var nearestUnit = AllySteeringAgent.nearestEnemyAgent;


        targetPosition = nearestUnit.transform.position;
            desiredVelocity = Vector3.Normalize(transform.position - targetPosition) * SteeringAgent.MaxCurrentSpeed; //Flee Logic
            steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
           
        
        return steeringVelocity;
    }
}
