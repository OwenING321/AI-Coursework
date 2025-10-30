using NUnit.Framework.Constraints;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class CowardAgent : AllyAgent
{
    private FleeBehaviour fleeBehaviour;
    public bool hasFled = false;

    public enum CowardState
    {
        FLEEING,
        WANDERING,
       
    }

    private CowardState currentPhase;

    private float stateTimer = 0f;
    private float fleeDuration = 3f;
    private float wanderDuration = 5f;
    private bool shouldFlee = false;
    protected override void InitialiseFromAwake()
    {

        base.InitialiseFromAwake();
        fleeBehaviour = GetComponent<FleeBehaviour>();
        currentState = AllyState.SEARCH; // Start Searching for enemies
        var renderer = GetComponent<SpriteRenderer>();


    }

    protected override void CooperativeArbitration()
    {
        Debug.Log("state timer " + stateTimer);
        Debug.Log("Coward State " + currentPhase);
        Debug.Log("Prime State " + currentState);

        switch (currentState)

          
        {
            case AllyState.SEARCH:

                wanderBehaviour.enabled = false;
                fleeBehaviour.enabled = false;
                

                if (nearestEnemyAgent != null && (nearestEnemyAgent.transform.position - transform.position).magnitude <= 25.0f)
                {
                    if (!hasFled)
                    {
                        int randomChanceofRunning = Random.Range(0, 100);
                        if (randomChanceofRunning > 10)
                        {
                            currentState = AllyState.COWARD;
                            currentPhase = CowardState.FLEEING;
                            stateTimer = fleeDuration;
                            hasFled = true;
                        }
                    }
                }

                break;


            case AllyState.COWARD:
                switch (currentPhase)
                {

                    case CowardState.FLEEING:
                        wanderBehaviour.enabled = false;
                        fleeBehaviour.enabled = true;

                        stateTimer -= Time.deltaTime;
                        if (stateTimer <= 0)
                        {
                            currentPhase = CowardState.WANDERING;
                            stateTimer = wanderDuration;
                        }

                    break;

                    case CowardState.WANDERING:

                        wanderBehaviour.enabled = true;
                        fleeBehaviour.enabled = false;

                        stateTimer -= Time.deltaTime;
                        
                        if (stateTimer <= 0)
                        {
                            GetComponent<Renderer>().sortingOrder = 5;

                            wanderBehaviour.enabled = false;
                            
                            currentState = AllyState.SEARCH;

                        }

                    break;


                }
                break;
           

                
        }

      
        base.CooperativeArbitration();
    }


}
 

 


