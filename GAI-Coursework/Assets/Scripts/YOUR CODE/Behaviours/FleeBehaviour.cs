using UnityEngine;
using UnityEngine.UIElements;
using static AllyAgent;

public class FleeBehaviour : SteeringBehaviour
{

    private bool isFleeing;
    public float fleeDuration = 3f;
    public float fleeTimer = 0f;
    private AllyAgent allyAgent;
    private CowardAgent cowardAgent;
    private Map map;

    private void Awake()
    {
        cowardAgent = GetComponent<CowardAgent>();
        map = GameData.Instance.Map;
    }


    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
       allyAgent = steeringAgent as AllyAgent;


        var nearestUnit = allyAgent.nearestEnemyAgent;

        Vector3 fleeDirection = (steeringAgent.transform.position -  nearestUnit.transform.position).normalized;

        //Check if the next area is navigatable
        Vector3 nextPos = transform.position + fleeDirection.normalized * SteeringAgent.MaxCurrentSpeed * Time.deltaTime;

        int x = Mathf.FloorToInt(nextPos.x);
        int y = Mathf.FloorToInt(nextPos.y);

        if (!map.IsNavigatable(x, y))
        {

            fleeDirection = Quaternion.Euler(0, 90, 0) * fleeDirection;

        }


        desiredVelocity = fleeDirection * SteeringAgent.MaxCurrentSpeed; //Flee Logic

        steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;

   

        return steeringVelocity;
    }
}
