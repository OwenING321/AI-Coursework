using Unity.Hierarchy;
using UnityEngine;

public class WanderBehaviour : SteeringBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private float circleRadius = 5f;
    private float circleDistance = 10f;
    private float jitter = 1f;
    private Vector3 wanderTarget;
    private CowardAgent cowardAgent; 
    
  

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        var AllySteeringAgent = steeringAgent as AllyAgent;
        
        wanderTarget = wanderTarget.normalized * circleRadius;

        Vector3 circleCenter = steeringAgent.transform.position + steeringAgent.transform.up * circleDistance;

        Vector3 randomoffset = Random.insideUnitCircle * jitter; 

        wanderTarget += randomoffset;
        wanderTarget = Vector3.ClampMagnitude(wanderTarget, circleRadius);

        Vector3 target = wanderTarget + circleCenter;

        Vector3 desiredVelocity = (target - steeringAgent.transform.position).normalized * SteeringAgent.MaxCurrentSpeed;

        var test = desiredVelocity - steeringAgent.CurrentVelocity;
       
        return desiredVelocity - steeringAgent.CurrentVelocity;
       

    }
}
