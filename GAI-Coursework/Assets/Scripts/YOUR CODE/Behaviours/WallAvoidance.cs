using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class WallAvoidance : SteeringBehaviour
{
    private int targetX;
    private int targetY;

    private Map map;
    private Vector3 avoidVelocity;
    private float avoidWeight = 4f;
    private AllyAgent allyAgent;

    

    private void Awake()
    {
        map = GameData.Instance.Map;
        allyAgent = GetComponent<AllyAgent>();
    }

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        allyAgent = steeringAgent as AllyAgent;

        

        //Wall Avoidance
        Vector3 seeFutherAhead = steeringAgent.transform.position + steeringAgent.CurrentVelocity.normalized * 1.25f; //look ahead in the direction of movement (1.25 units ahead)


        targetX = Mathf.FloorToInt(seeFutherAhead.x); //Convert world position to grid position (Mention struggles with RoundToInt) 
        targetY = Mathf.FloorToInt(seeFutherAhead.y);

        

        if (!map.IsNavigatable(targetX, targetY))
        {
            Vector3 away = (steeringAgent.transform.position - seeFutherAhead).normalized; //Flee from the wall

            avoidVelocity = away * SteeringAgent.MaxCurrentSpeed;
            steeringAgent.transform.up = away; //Faces away from wall so wander doesnt get stuck (Mention Stuggles with how the agent faces)

            Vector3 steerAway = (avoidVelocity * avoidWeight)  - steeringAgent.CurrentVelocity;
            

             allyAgent.WallHitCounter(); // Add to wall hit counter (Function in AllyAgent)



            return steerAway; // Return the desired velocity change
        }

      
        return Vector3.zero; //no avoidance needed
    }

   


}
