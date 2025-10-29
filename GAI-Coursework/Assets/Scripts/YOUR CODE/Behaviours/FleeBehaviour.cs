using UnityEngine;
using UnityEngine.UIElements;

public class FleeBehaviour : SteeringBehaviour
{

    private bool isFleeing;
    public float fleeDuration = 1f;
    public float fleeTimer = 0f;
    private AllyAgent allyAgent;
    private CowardAgent cowardAgent;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        allyAgent = steeringAgent as AllyAgent;

        if (!this.enabled)
        {
            return Vector3.zero;
        }


        var AllySteeringAgent = steeringAgent as AllyAgent;
        Vector3 targetPosition = transform.position;
        var nearestUnit = AllySteeringAgent.nearestEnemyAgent;



        fleeTimer -= Time.deltaTime;
        Debug.Log(fleeTimer);
        if (fleeTimer <= 0f) {

            AllySteeringAgent.currentState = AllyAgent.AllyState.DEFAULT;
            cowardAgent.hasFled = false;
            this.enabled = false;
           

        }

    



        targetPosition = nearestUnit.transform.position;
            desiredVelocity = Vector3.Normalize(transform.position - targetPosition) * SteeringAgent.MaxCurrentSpeed; //Flee Logic
            steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
           
        
        return steeringVelocity;
    }
}
