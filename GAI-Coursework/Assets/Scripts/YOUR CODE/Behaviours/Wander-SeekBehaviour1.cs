using System.Runtime.CompilerServices;
using Unity.Hierarchy;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class WanderSeekBehaviour : SteeringBehaviour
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

    public float seekWeight = 1f;
    public float wanderWeight = 2f;
    public float avoidWeight =  4f;
    private Vector3 avoidVelocity;
    private AllyAgent allyAgent;
 

    private void Awake()
    {
        cowardAgent = GetComponent<CowardAgent>();
        map = GameData.Instance.Map;
    }


    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {

        //Wander 


        var AllySteeringAgent = steeringAgent as AllyAgent;

        wanderTarget = wanderTarget.normalized * circleRadius;

        Vector3 circleCenter = steeringAgent.transform.position + steeringAgent.transform.up * circleDistance;

        Vector3 randomoffset = Random.insideUnitCircle * jitter;

        wanderTarget += randomoffset;
        wanderTarget = Vector3.ClampMagnitude(wanderTarget, circleRadius);

        Vector3 target = wanderTarget + circleCenter;


        wanderTarget = Random.insideUnitCircle * circleRadius;
        target = wanderTarget + circleCenter;

        Vector3 desiredVelocity = (target - steeringAgent.transform.position).normalized * SteeringAgent.MaxCurrentSpeed;




        //Wall Avoidance
/*
        Vector3 worldPosition = steeringAgent.transform.position + steeringAgent.CurrentVelocity; //get position

        targetX = Mathf.FloorToInt(worldPosition.x); //Convert world position to grid position
        targetY = Mathf.RoundToInt(worldPosition.y);

        

        if (!map.IsNavigatable(targetX, targetY))
        {
            Vector3 away = (steeringAgent.transform.position - worldPosition).normalized; //Flee from the wall
            avoidVelocity = away * SteeringAgent.MaxCurrentSpeed;
        }
        else
        {
            avoidVelocity = Vector3.zero; //Reset avoid velocity if no wall
        }

    */

        // Seek
        var nearestEnemy = AllySteeringAgent.nearestEnemyAgent;
        var seekVelocity =( nearestEnemy.transform.position -steeringAgent.transform.position).normalized * SteeringAgent.MaxCurrentSpeed;

        if (nearestEnemy != null)
        {
            float distance = Vector3.Distance(steeringAgent.transform.position, nearestEnemy.transform.position); //Give more weight to seek based on distance

            if (distance < 10.0f)
            {
                seekWeight = 1;
                wanderWeight = 0.2f; //GO RIGHT TO TARGET
                
            }
            if (distance < 20.0f)
            {
                seekWeight = 2f;
                wanderWeight = 2f;

             

            }
            else if (distance < 25f)
            {
                seekWeight = 1.5f;
                wanderWeight = 2.5f;
                
            }
            else
            {
                seekWeight = 0.5f;
                wanderWeight = 3f;
                

            }

        }




        // --- Weighted Sum ---

        

        Vector3 blended = (wanderWeight * desiredVelocity) + (seekWeight * seekVelocity); // combine the behaviours together

        return blended - steeringAgent.CurrentVelocity;

        


    }
}

