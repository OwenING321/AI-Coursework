using NUnit.Framework.Constraints;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class CowardAgent : MonoBehaviour
{
    private AllyAgent allyAgent;
    private FleeBehaviour fleeBehaviour;
    private WanderBehaviour wanderBehaviour;
    private OSearchBehaviour searchBehaviour;

    private bool hasFled = false;
    private float stateTimer = 0f;
    private float fleeDuration = 3f;
    private float wanderDuration = 5f;
    public float distanceUntilRun = 15f;

    private enum CowardState
    { 
      FLEEING,
      WANDERING,
      SEARCHING
    }
    private CowardState currentPhase = CowardState.SEARCHING;

    void Awake()
    {
        allyAgent = GetComponent<AllyAgent>();
        fleeBehaviour = GetComponent<FleeBehaviour>();
        wanderBehaviour = GetComponent<WanderBehaviour>();
    }
    
        void Update()
    {
        if (allyAgent.nearestEnemyAgent == null) { 
        currentPhase = CowardState.SEARCHING;
        
        };

        float distance = Vector3.Distance(transform.position, allyAgent.nearestEnemyAgent.transform.position);
        Debug.Log("distance " + distance + " distance Until you can run " + distanceUntilRun);
        Debug.Log("Current State" + currentPhase);

        if (distance >= distanceUntilRun && !hasFled || allyAgent.nearestEnemyAgent == null)
        {
           currentPhase = CowardState.SEARCHING;
        }

        if (distance <= distanceUntilRun && !hasFled) // && Random chance was hit?)
        {
         
                currentPhase = CowardState.FLEEING;
                stateTimer = fleeDuration;
                hasFled = true;
           

        }

        switch (currentPhase)
        {

            case CowardState.SEARCHING:

                if (searchBehaviour != null)
                {
                    searchBehaviour = gameObject.AddComponent<OSearchBehaviour>(); //If not close enough, search
                }
                searchBehaviour.enabled = true;


                break;

            case CowardState.FLEEING:

                searchBehaviour.enabled = false;
                fleeBehaviour.enabled = true;
                wanderBehaviour.enabled = false;
                stateTimer -= Time.deltaTime;
                Debug.Log("State Timer " + stateTimer);

                if (stateTimer <= 0)
                {
                    currentPhase = CowardState.WANDERING;
                    stateTimer = wanderDuration;
                }
                break;

            case CowardState.WANDERING:
                fleeBehaviour.enabled = false;
                wanderBehaviour.enabled = true;
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0)
                {
                    wanderBehaviour.enabled = false;
                    hasFled = false;

                }
                break;
        }

    }
}



