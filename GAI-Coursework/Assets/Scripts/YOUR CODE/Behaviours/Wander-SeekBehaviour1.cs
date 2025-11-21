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
    private AllyAgent allyAgent;
    private bool inRange;
   
    private void Awake()
    {
        cowardAgent = GetComponent<CowardAgent>();
        map = GameData.Instance.Map;
        

    }


    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {

        var ally = steeringAgent as AllyAgent;
        if (ally == null || ally.nearestEnemyAgent == null || map == null)
            return Vector3.zero;

        Vector3 toEnemy = (ally.nearestEnemyAgent.transform.position - steeringAgent.transform.position).normalized;
        Vector3 nextPos = steeringAgent.transform.position + toEnemy * SteeringAgent.MaxCurrentSpeed * Time.deltaTime;

        int x = Mathf.RoundToInt(nextPos.x);
        int y = Mathf.RoundToInt(nextPos.y);

        if (!map.IsNavigatable(x, y))
        {
            Debug.Log($"{name} blocked while seeking — holding position");
            return Vector3.zero;
        }

        Vector3 desiredVelocity = toEnemy * SteeringAgent.MaxCurrentSpeed;
        Debug.DrawRay(steeringAgent.transform.position, desiredVelocity, Color.red);
        return desiredVelocity - steeringAgent.CurrentVelocity;

    }
}
