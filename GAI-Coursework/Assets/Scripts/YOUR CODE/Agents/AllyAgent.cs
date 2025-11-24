using UnityEngine;


public class AllyAgent : SteeringAgent
{



    private Transform allyPosition;
    public bool isGuard = false;
    public bool isDefault = false;
    public bool isCoward = false;
    private LeaderAgent leaderAgent;
   
    private float cowardCooldown = 0f;



    [Header("General")]

    private SeperationScript seperationScript;
    public SteeringAgent nearestEnemyAgent;

    [Header("Search Behaviour")]

    private WanderSeekBehaviour wanderSeekBehaviour;

    [Header("Guard Behaviour")]

    private GuardAgent guardAgent;
    private AlignBehaviour alignBehaviour;
    private GameData gameData;


    [Header("Coward Behaviour")]

    private CowardAgent cowardAgent;

    [Header("Attack Behaviour")]

    private AttackBehaviour attackBehaviour;
    private LookAtBehaviour lookAtBehaviour;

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
        gameData = GetComponent<GameData>();
    }



    protected override void CooperativeArbitration()
    {
        nearestEnemyAgent = GetNearestAgent(transform.position, GameData.Instance.enemies);
        float distanceToNearestEnemy = Vector3.Distance(transform.position, nearestEnemyAgent.transform.position);

        if (seperationScript == null)
        {
            seperationScript = gameObject.AddComponent<SeperationScript>(); //Always seperate allies
        }
        seperationScript.enabled = true;

        if (lookAtBehaviour == null)
        {
            lookAtBehaviour = gameObject.AddComponent<LookAtBehaviour>();  //If enemy is in range, always look at them
        }
        lookAtBehaviour.enabled = true;


        DisableBehaviours(); //Reset behaviouers before changing state

        switch (currentState)
        {
            case AllyState.SEARCH:

                Search(distanceToNearestEnemy);

                if (distanceToNearestEnemy <= 15f)
                {
                    currentState = AllyState.ATTACK; //Attack when in range!
                }
                break;

            case AllyState.GUARD:

                    Guard(); //If the leader has no health, coward state
                    
                break;


            case AllyState.COWARD:
                
              
                    Coward();
                


                break;

            case AllyState.ATTACK:

                Attack(distanceToNearestEnemy);



                if (distanceToNearestEnemy >= 15f)
                {

                    currentState = AllyState.SEARCH;
                }

                if (isCoward)
                { 

                    if (cowardCooldown <= 0)
                    {
                        Debug.Log("coward Cooldown " + cowardCooldown);

                        int chanceOfFleeing = Random.Range(0, 100);


                        if (chanceOfFleeing < 30)
                        {

                            currentState = AllyState.COWARD;
                            cowardAgent.currentPhase = CowardAgent.CowardState.FLEEING;



                        }
                        cowardCooldown = 2f;
                    }
                    else
                    {

                        cowardCooldown -= Time.deltaTime;
                    }
                }

                break;

            
        }

        base.CooperativeArbitration();
    }



    private void Attack(float distanceToNearestEnemy)
    {
        if (attackBehaviour == null)
        {
            attackBehaviour = gameObject.AddComponent<AttackBehaviour>();
        }
        attackBehaviour.enabled = true;

        CurrentVelocity = Vector3.zero;
        SteeringVelocity = Vector3.zero;

    }

    private void Search(float distanceToNearestEnemy)
    {
        if (wanderSeekBehaviour == null)
        {
            wanderSeekBehaviour = gameObject.AddComponent<WanderSeekBehaviour>(); // Wander with weight towards seeking enemies
        }
        wanderSeekBehaviour.enabled = true;

    }

    private void Coward()
    {
        if (cowardAgent == null)
        {
            cowardAgent = gameObject.AddComponent<CowardAgent>();
        }
        cowardAgent.enabled = true;

        //If a guard has turned to coward, remove guard status

        if(guardAgent != null)
        {
            guardAgent.enabled = false;
        }
        if( alignBehaviour != null)
        {
            alignBehaviour.enabled = false;
        }
    }

    private void Guard()
    {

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

    }

    private void DisableBehaviours()
    {
        // Disable all behaviours

        if(wanderSeekBehaviour != null) wanderSeekBehaviour.enabled = false;
        
       





    }
}
