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
       var AllySteeringAgent = steeringAgent as AllyAgent;
        
        wanderTarget = wanderTarget.normalized * circleRadius;

        Vector3 circleCenter = steeringAgent.transform.position + steeringAgent.transform.up * circleDistance;

        Vector3 randomoffset = Random.insideUnitCircle * jitter; 

        wanderTarget += randomoffset;
        wanderTarget = Vector3.ClampMagnitude(wanderTarget, circleRadius);

        Vector3 target = wanderTarget + circleCenter;

      
            wanderTarget = Random.insideUnitCircle * circleRadius;
            target = wanderTarget + circleCenter;

            targetX = Mathf.RoundToInt(target.x);
            targetY = Mathf.RoundToInt(target.y);
            
      
       if (!map.IsNavigatable(targetX, targetY)){


            wanderTarget = Random.insideUnitCircle * circleRadius;
            target = wanderTarget + circleCenter;
        }

        Vector3 desiredVelocity = (target - steeringAgent.transform.position).normalized * SteeringAgent.MaxCurrentSpeed;

   
       
        return desiredVelocity - steeringAgent.CurrentVelocity;
       

    }
}
