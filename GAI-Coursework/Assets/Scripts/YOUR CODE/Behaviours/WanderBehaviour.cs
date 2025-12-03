using Unity.Hierarchy;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class WanderBehaviour : SteeringBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private float circleRadius = 5f;
    private float circleDistance = 10f;
    private float jitter = 1f;
    private Vector3 wanderTarget;
    private CowardAgent cowardAgent; 
    private Map map;
    private int targetX;
    private int targetY;

    private void Awake()
    {
        cowardAgent = GetComponent<CowardAgent>();
        map = GameData.Instance.Map;
    }


    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
       
        
        wanderTarget = wanderTarget.normalized * circleRadius;

        Vector3 circleCenter = steeringAgent.transform.position + steeringAgent.transform.up * circleDistance;//Set the circle centre to be ahead of the agent 

        Vector3 randomoffset = Random.insideUnitCircle * jitter;  //Apply random jitter

        wanderTarget += randomoffset;
        wanderTarget = Vector3.ClampMagnitude(wanderTarget, circleRadius);// clamp the jittering to be within the circle radius

        Vector3 target = wanderTarget + circleCenter;


        Vector3 desiredVelocity = (target - steeringAgent.transform.position).normalized * SteeringAgent.MaxCurrentSpeed;

   
       
        return desiredVelocity - steeringAgent.CurrentVelocity;
       

    }
}
