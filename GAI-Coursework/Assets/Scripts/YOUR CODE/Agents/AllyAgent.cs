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

    public WanderSeekBehaviour wanderSeekBehaviour; // public so cowardAgent can access it
    private SeekBehaviour seekBehaviour;
    private float stuckTimer = 0f;
    private float WallHitCount = 0f;
    private float WallHitTimer = 0f;
    private bool hasHitWall = false;

    [Header("Guard Behaviour")]

    private GuardAgent guardAgent;
    private AlignBehaviour alignBehaviour;
    private GameData gameData;


    [Header("Coward Behaviour")]

    private CowardAgent cowardAgent;

    [Header("Attack Behaviour")]

    private AttackBehaviour attackBehaviour;
    public LookAtBehaviour lookAtBehaviour; // public so cowardAgen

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



        if (wanderSeekBehaviour != null) {
            wanderSeekBehaviour.enabled = false;
        }

        if (seekBehaviour != null) {
            seekBehaviour.enabled = false; 
        }

        switch (currentState)
        {
            case AllyState.SEARCH:


                Search();
                StuckChecker();     // Checks if stuck in walls (if so, go to leader)
                WallhitChecker();  // Checks if has hit the wall too many times within a certain time to get out of that area


                if (distanceToNearestEnemy <= 7f)
                {
                    currentState = AllyState.ATTACK; //Attack when in range
                }
                break;

            case AllyState.GUARD:

                Guard();

                break;


            case AllyState.COWARD:


                Coward();   // Activate Coward Behaviours (Search, Flee, Wander)
                StuckChecker();     // Checks if stuck in walls (if so, go to leader)
                WallhitChecker();  // Checks if has hit the wall too many times within a certain time to get out of that area




                break;

            case AllyState.ATTACK:

                Attack();
                StuckChecker();       // Checks if stuck in walls (if so, go to leader)
                WallhitChecker();

                if (distanceToNearestEnemy >= 7f)
                {
                    currentState = AllyState.SEARCH; //Return to search when enemy out of range
                    lookAtBehaviour.enabled = false;

                }



                if (isCoward)
                {

                    if (cowardCooldown <= 0) // Cooldown is used so the chance of fleeing is checking a value every second rather than every frame
                    {


                        int chanceOfFleeing = Random.Range(0, 100);


                        if (chanceOfFleeing < 30) // 30% chance of turning into a coward (if was initiated as a coward by leader)
                        {

                            currentState = AllyState.COWARD;
                            cowardAgent.currentPhase = CowardAgent.CowardState.FLEEING;
                            lookAtBehaviour.enabled = false;
                        }
                        cowardCooldown = 1f; // 1 second cooldown so the check isnt done every frame
                    }
                    else
                    {
                        cowardCooldown -= Time.deltaTime;
                    }
                }

                break;

            case AllyState.FOLLOW_LEADER:

                FollowLeader();
                WallhitChecker();
                StuckChecker();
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



    private void Attack()
    {
        if (attackBehaviour == null)
        {
            attackBehaviour = gameObject.AddComponent<AttackBehaviour>(); //If enemy is in range, attack them
        }
        attackBehaviour.enabled = true;

        if (lookAtBehaviour == null)
        {
            lookAtBehaviour = gameObject.AddComponent<LookAtBehaviour>();  //If enemy is in range, look at them  
        }

        lookAtBehaviour.enabled = true;



    }

    private void Search()
    {
        if (wanderSeekBehaviour == null)
        {
            wanderSeekBehaviour = gameObject.AddComponent<WanderSeekBehaviour>(); // Wander with weight towards seeking enemies
        }
        wanderSeekBehaviour.enabled = true;

        if (attackBehaviour != null)
        { 
            attackBehaviour.enabled = false;
        }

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

        if (guardAgent != null)
        {
            guardAgent.enabled = false;
        }
        if (alignBehaviour != null)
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

    private void StuckChecker()
    {

        if (CurrentVelocity.magnitude < 1f) // if not moving
        {
            stuckTimer += Time.deltaTime; //Stuck timer ticks

        }
        else
        {
            stuckTimer = 0f; // Reset stuck timer
        }

        if (stuckTimer >= 4f) // if stuck for more than 3 seconds follow leader to get unstuck
        {

            currentState = AllyState.FOLLOW_LEADER;
            stuckTimer = 0f;

        }
    }

    private void WallhitChecker()
    {
        if (WallHitTimer > 0) // Check if hit walls
        {
            WallHitTimer -= Time.deltaTime;

            if (WallHitTimer <= 0)
            {
                hasHitWall = false; // reset if timer runs out so they arent always going to the leader
            }
        }

        if (WallHitCount >= 2)
        {
            currentState = AllyState.FOLLOW_LEADER; //Go to leader if stuck against wall
            WallHitCount = 0;
        }

    }
    public void WallHitCounter()
    {
        if (!hasHitWall)
        {
            WallHitCount++;  //Increment wall hit count when hitting a wall
            WallHitTimer = 3f;
            hasHitWall = true;
        }
        else if (hasHitWall)
        {
            if (WallHitTimer == 0)
            {
                hasHitWall = false;
            }


        }
    }
}
