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

        Vector3 circleCenter = steeringAgent.transform.position + steeringAgent.transform.up * circleDistance; //Set the circle centre to be ahead of the agent 

        Vector3 randomoffset = Random.insideUnitCircle * jitter; //Apply random jitter

        wanderTarget += randomoffset;
        wanderTarget = Vector3.ClampMagnitude(wanderTarget, circleRadius); // clamp the jittering to be within the circle radius

        Vector3 target = wanderTarget + circleCenter;

        Vector3 weightVelocity = (target - steeringAgent.transform.position).normalized * SteeringAgent.MaxCurrentSpeed; //Wander desired velocity




        // Seek


        var nearestEnemy = AllySteeringAgent.nearestEnemyAgent;

        var seekVelocity =( nearestEnemy.transform.position -steeringAgent.transform.position).normalized * SteeringAgent.MaxCurrentSpeed; //Seek desired velocity

        if (nearestEnemy != null)
        {
            float distance = Vector3.Distance(steeringAgent.transform.position, nearestEnemy.transform.position); //Give more weight to seek based on distance

            if (distance < 10.0f)
            {
                seekWeight = 1.5f;
                wanderWeight = 0.2f; //GO RIGHT TO TARGET 
                
            }
            if (distance < 20.0f)
            {
                seekWeight = 1.5f;
                wanderWeight = 1.5f;

            }
            if (distance < 25f)
            {
                seekWeight = 1f;
                wanderWeight = 2f;
                
            }
            else
            {
                seekWeight = 1f;
                wanderWeight = 3f;
                

            }

        }

        //  Weighted Sum 

        
        Vector3 desiredVelocity = (wanderWeight * weightVelocity) + (seekWeight * seekVelocity); // combine the behaviours together

        return desiredVelocity - steeringAgent.CurrentVelocity;

        


    }
}

