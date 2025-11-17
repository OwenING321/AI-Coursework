using UnityEngine;


public class AllyAgent : SteeringAgent
{
    private Transform allyPosition;
    public bool isGuard = false;
    public bool isDefault = false;
    public bool isCoward = false;

    private AlignBehaviour alignBehaviour;
    private FleeBehaviour fleeBehaviour;
    public WanderBehaviour wanderBehaviour;
    private GuardAgent guardAgent;
    public SteeringAgent nearestEnemyAgent;
    private SeperationScript seperationScript;
    private CowardAgent cowardAgent;
    private OSearchBehaviour searchBehaviour;

    public enum AllyState
    {
        SEARCH,
        ATTACK,
        WANDER,
        GUARD,
        COWARD
    }

    public AllyState currentState = AllyState.SEARCH;

    protected override void InitialiseFromAwake()
    {
        allyPosition = transform;
        isDefault = true;
    }

    protected override void CooperativeArbitration()
    {
        nearestEnemyAgent = GetNearestAgent(transform.position, GameData.Instance.enemies);

        switch (currentState)
        {
            case AllyState.SEARCH:
                //  enable behaviors for SEARCH state
                if (searchBehaviour == null)
                {
                    searchBehaviour = gameObject.AddComponent<OSearchBehaviour>();
                }
                    searchBehaviour.enabled = true;
                

                if (alignBehaviour != null)
                {
                    alignBehaviour.enabled = false;
                }

                if (fleeBehaviour != null)
                {
                    fleeBehaviour.enabled = false;
                }
                break;

            case AllyState.GUARD:
                // Initialize and enable behaviors for GUARD state

                if (guardAgent == null)
               {
                   guardAgent = gameObject.AddComponent<GuardAgent>();
                }
                guardAgent.enabled = true;

                if (alignBehaviour == null)
                {
                    alignBehaviour = gameObject.AddComponent<AlignBehaviour>();
                }
                alignBehaviour.enabled = true;

                if (seperationScript == null)
                {
                    seperationScript = gameObject.AddComponent<SeperationScript>();
                }
                seperationScript.enabled = true;

                break;


            case AllyState.COWARD:
                // Initialize and enable behaviors for COWARD state
                if (seperationScript == null)
                {
                    seperationScript = gameObject.AddComponent<SeperationScript>();
                }
                seperationScript.enabled = true;

                if (cowardAgent == null)
                {
                    cowardAgent = gameObject.AddComponent<CowardAgent>();
                }
                cowardAgent.enabled = true;

                if (alignBehaviour != null)
                {
                    alignBehaviour.enabled = false;
                }
                break;

            case AllyState.ATTACK:
                // Initialize and enable behaviors for ATTACK state

             
               
                fleeBehaviour.enabled = true;

                if (alignBehaviour != null)
                {
                    alignBehaviour.enabled = false;
                }

                if (wanderBehaviour != null)
                {
                    wanderBehaviour.enabled = false;
                }

                //Stop Fleeing
                if (isCoward) // These bool flags represent the roles assigned by the LeaderAgent
                {
                    int randomChance = Random.Range(0, 100);
                    if (randomChance < 10) 
                    {
                   
                        currentState = AllyState.COWARD;
                    }
                    
                        

                }

                break;

            
        }

        base.CooperativeArbitration();
    }
}
