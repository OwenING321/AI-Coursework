using UnityEngine;

public class SeekBehaviour : SteeringBehaviour
{

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {

        var targetAgent = (steeringAgent as AllyAgent)?.nearestEnemyAgent;
        if (targetAgent == null)
            return Vector3.zero;

        Vector3 desiredVelocity = (targetAgent.transform.position - steeringAgent.transform.position).normalized * SteeringAgent.MaxCurrentSpeed;


        return desiredVelocity - steeringAgent.CurrentVelocity;
    }

    }
   
