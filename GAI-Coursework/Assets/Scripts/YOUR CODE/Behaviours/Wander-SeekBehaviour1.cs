using Unity.Hierarchy;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class WanderSeekBehaviour : SteeringBehaviour
{
    private bool isFleeing;
    public float fleeDuration = 3f;
    public float fleeTimer = 0f;
    private CowardAgent cowardAgent;
    private Map map;
    private WanderBehaviour wanderBehaviour;
    private SeekBehaviour seekBehaviour;
    private AllyAgent allyAgent;

    [SerializeField] private float wanderWeight = 1f;
    [SerializeField] private float seekWeight = 1f;

    [SerializeField] private float maxSeekDistance = 25f;
    [SerializeField] private float minSeekDistance = 5f; // Distance threshold to switch between fleeing and seeking
    void Awake()
    {
        allyAgent = GetComponent<AllyAgent>();
        wanderBehaviour = GetComponent<WanderBehaviour>();
        seekBehaviour = GetComponent<SeekBehaviour>();

        if (wanderBehaviour == null) wanderBehaviour = gameObject.AddComponent<WanderBehaviour>();
        if (seekBehaviour == null) seekBehaviour = gameObject.AddComponent<SeekBehaviour>();
    }

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        if (allyAgent == null || allyAgent.nearestEnemyAgent == null)
            return wanderBehaviour.UpdateBehaviour(steeringAgent);

        float distance = Vector3.Distance(transform.position, allyAgent.nearestEnemyAgent.transform.position);

        // Calculate seek weight based on distance
        float t = Mathf.InverseLerp(maxSeekDistance, minSeekDistance, distance);
        float currentSeekWeight = Mathf.Lerp(0f, seekWeight, t);
        float currentWanderWeight = wanderWeight * (1f - t);

        Vector3 wanderForce = wanderBehaviour.UpdateBehaviour(steeringAgent) * currentWanderWeight;
        Vector3 seekForce = seekBehaviour.UpdateBehaviour(steeringAgent) * currentSeekWeight;

        Vector3 combined = wanderForce + seekForce;

        Debug.DrawRay(transform.position, combined, Color.cyan);
        return combined;
    }
}

