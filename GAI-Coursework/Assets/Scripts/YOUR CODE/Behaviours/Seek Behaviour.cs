using UnityEngine;

public class SeekBehaviour : SteeringBehaviour
{

    AllyAgent allyAgent;
    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        var allyAgent = steeringAgent as AllyAgent;

        Vector3 desiredVelocity = Vector3.zero;

        if (allyAgent.currentState != AllyAgent.AllyState.FOLLOW_LEADER)
        {
            var targetAgent = (steeringAgent as AllyAgent).nearestEnemyAgent;

           desiredVelocity = (targetAgent.transform.position - steeringAgent.transform.position).normalized * SteeringAgent.MaxCurrentSpeed;

        }
        else if (allyAgent.currentState == AllyAgent.AllyState.FOLLOW_LEADER)
        {

            var leaderAgent = LeaderAgent.Instance;

            desiredVelocity = (leaderAgent.transform.position - steeringAgent.transform.position).normalized * SteeringAgent.MaxCurrentSpeed;
        }

        return desiredVelocity - steeringAgent.CurrentVelocity;
    }

    }
   
