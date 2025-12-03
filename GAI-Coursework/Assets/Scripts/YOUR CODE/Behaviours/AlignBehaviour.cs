using System.Runtime.CompilerServices;
using UnityEngine;

public class AlignBehaviour : SteeringBehaviour
{
    protected float leaderRadius = 10.0f; //Added arival method so the Guards arent hidden behind the leader

    protected float guardRadius = 1.0f;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {

        Vector3 leaderPosition = LeaderAgent.Instance.transform.position;

        // Get the desired velocity for seek and limit to maxSpeed
        desiredVelocity = Vector3.Normalize(leaderPosition - transform.position) * SteeringAgent.MaxCurrentSpeed;

        float distance = (leaderPosition - transform.position).magnitude;

        if (distance < leaderRadius)
        {
            desiredVelocity *= SteeringAgent.MaxCurrentSpeed * (distance / leaderRadius); //gradually slow down when in the leaders radius 
        }
        else
        {
            desiredVelocity *= SteeringAgent.MaxCurrentSpeed;
        }
        // Calculate steering velocity
        steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
        return steeringVelocity;



    }
}
