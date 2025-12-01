using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class AllyAgent : SteeringAgent
{

    private Transform allyPosition;
     public bool isGuard = false;
    public bool isDefault = false;
    public bool isCoward = false;
     private LeaderAgent leaderAgent;
   
    private float cowardCooldown = 0f;

    [Header("For Every Agent")]

    private SeperationScript seperationScript;
     public SteeringAgent nearestEnemyAgent;
    private WallAvoidance wallAvoidance;

    [Header("Search Behaviour")]

    private WanderSeekBehaviour wanderSeekBehaviour;
    private SeekBehaviour seekBehaviour;
    private float stuckTimer = 0f;
    private float WallHitCount = 0f;
    private float WallHitTimer = 0f;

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
        COWARD,
        FOLLOW_LEADER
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

         if (wallAvoidance == null)
         {
             wallAvoidance = gameObject.AddComponent<WallAvoidance>();  //Always avoid walls
         }
        wallAvoidance.enabled = true;

    

        if (wanderSeekBehaviour != null) wanderSeekBehaviour.enabled = false;
        if (attackBehaviour != null) attackBehaviour.enabled = false;
        if (seekBehaviour != null) seekBehaviour.enabled = false;

        switch (currentState)
        {
            case AllyState.SEARCH:
              

                Search(distanceToNearestEnemy);

                if (CurrentVelocity.magnitude < 1f) // if not moving
                {
                    stuckTimer += Time.deltaTime;
                   
                }
                else
                {
                    stuckTimer = 0f;
                }

                if (stuckTimer >= 3f) // if stuck for more than 3 seconds
                {
                    Debug.Log("COMING TO LEADER " + stuckTimer);
                    currentState = AllyState.FOLLOW_LEADER;
                    stuckTimer = 0f;
                    
                }

                if (WallHitTimer > 0)
                {
                    WallHitTimer -= Time.deltaTime;
                    if (WallHitTimer <= 0)
                    {
                        WallHitCount = 0; // reset if timer runs out
                    }
                }

                if ( WallHitCount >= 4)
                {
                    currentState = AllyState.FOLLOW_LEADER; //Go to leader if stuck against wall

                }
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

                if (CurrentVelocity.magnitude < 1f) // if not moving
                {
                    stuckTimer += Time.deltaTime;

                }
                else
                {
                    stuckTimer = 0f;
                }

                if (stuckTimer >= 3f) // if stuck for more than 3 seconds
                {
                    Debug.Log("COMING TO LEADER " + stuckTimer);
                    currentState = AllyState.FOLLOW_LEADER;
                    stuckTimer = 0f;
                   
                }


                break;

            case AllyState.ATTACK:

              

                Attack(distanceToNearestEnemy);

                if (lookAtBehaviour == null)
                {
                    lookAtBehaviour = gameObject.AddComponent<LookAtBehaviour>();  //Always avoid walls
                }
                lookAtBehaviour.enabled = true;

                if (distanceToNearestEnemy >= 7f)
                {
                    currentState = AllyState.SEARCH;
                    lookAtBehaviour.enabled = false;

                }

                if (CurrentVelocity.magnitude < 1f) // if not moving
                {
                    stuckTimer += Time.deltaTime;

                }
                else
                {
                    stuckTimer = 0f;
                }

                if (stuckTimer >= 3f) // if stuck for more than 3 seconds
                {
                    Debug.Log("COMING TO LEADER " + stuckTimer);
                    currentState = AllyState.FOLLOW_LEADER;
                    stuckTimer = 0f;
                    
                }


                if (isCoward)
                { 

                    if (cowardCooldown <= 0)
                    {
                        

                        int chanceOfFleeing = Random.Range(0, 100);


                        if (chanceOfFleeing < 30)
                        {

                            currentState = AllyState.COWARD;
                            cowardAgent.currentPhase = CowardAgent.CowardState.FLEEING;



                        }
                        cowardCooldown = 1f;
                    }
                    else
                    {

                        cowardCooldown -= Time.deltaTime;
                    }
                }

                break;

            case AllyState.FOLLOW_LEADER:

                FollowLeader();
                StartCoroutine(ReturnToSearchState(5f)); // return to search state after 5 seconds

                break;
            
        }

        base.CooperativeArbitration();
    }

    protected override void UpdateDirection()
    {
        if (currentState == AllyState.FOLLOW_LEADER && LeaderAgent.Instance != null)
        {
            Vector3 toLeader = LeaderAgent.Instance.transform.position - transform.position;
            if (toLeader.magnitude > 0.1f)
                transform.up = toLeader.normalized;
        }
        else
        {
            base.UpdateDirection(); // fallback to default (e.g. velocity or mouse)
        }
    }



    private void Attack(float distanceToNearestEnemy)
    {
        if (attackBehaviour == null)
        {
            attackBehaviour = gameObject.AddComponent<AttackBehaviour>();
        }
        attackBehaviour.enabled = true;

        if (lookAtBehaviour == null)
        {
            lookAtBehaviour = gameObject.AddComponent<LookAtBehaviour>();  //If enemy is in range, always look at them  
        }

        lookAtBehaviour.enabled = true;

        // CurrentVelocity = Vector3.zero;
        //  SteeringVelocity = Vector3.zero;

    }

    private void Search(float distanceToNearestEnemy)
    {
        if (wanderSeekBehaviour == null)
        {
            wanderSeekBehaviour = gameObject.AddComponent<WanderSeekBehaviour>(); // Wander with weight towards seeking enemies
        }
        wanderSeekBehaviour.enabled = true;

    }

    private void FollowLeader()
    {

        wallAvoidance.enabled = false;

        if (seekBehaviour == null)
        {
            seekBehaviour = gameObject.AddComponent<SeekBehaviour>(); // Wander with weight towards seeking enemies
        }
        seekBehaviour.enabled = true;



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



    private IEnumerator ReturnToSearchState(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        WallHitCount = 0f;
        currentState = AllyState.SEARCH;
    }

    public void WallHitCounter()
    {
        WallHitCount++;  //Increment wall hit count when hitting a wall
        WallHitTimer = 3f;
    }
}
