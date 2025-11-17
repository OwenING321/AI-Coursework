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
        wanderBehaviour.enabled = false;
        searchBehaviour.enabled = false;
        fleeBehaviour.enabled = false;
    }

    void Update()
    {
        if (allyAgent.nearestEnemyAgent == null)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, allyAgent.nearestEnemyAgent.transform.position);

        Debug.Log($"Current State: {currentPhase}, Timer: {stateTimer}");




        switch (currentPhase)
        {

            case CowardState.SEARCHING:

               
               DisableBehaviours();
                Search();

                if (distance <= distanceUntilRun && !hasFled)
                {
                    currentPhase = CowardState.FLEEING;
                    stateTimer = fleeDuration;
                    hasFled = true;
                }
                break;

            case CowardState.FLEEING:

                DisableBehaviours();
                Flee(); 

                stateTimer -= Time.deltaTime;
                Debug.Log($"Flee Timer: {stateTimer}");

                if (stateTimer <= 0)
                {

                    currentPhase = CowardState.WANDERING;
                    stateTimer = wanderDuration;
                }

                break;

            case CowardState.WANDERING:
               

              DisableBehaviours();
                Wander();

                Debug.Log($"Wander Timer: {stateTimer}");
                stateTimer -= Time.deltaTime;

                if (stateTimer <= 0)
                {
                    wanderBehaviour.enabled = false;
                    hasFled = false;
                    currentPhase = CowardState.SEARCHING;
                }

                break;
        }

    }


    private void DisableBehaviours()
    {
        if (searchBehaviour != null) searchBehaviour.enabled = false;
        if (fleeBehaviour != null) fleeBehaviour.enabled = false;
        if (wanderBehaviour != null) wanderBehaviour.enabled = false;
    }

    private void Search() { 

        if (searchBehaviour == null)
        {
            searchBehaviour = gameObject.AddComponent<OSearchBehaviour>(); 
        }
        searchBehaviour.enabled = true;

    }

    private void Flee()
    {

        if (fleeBehaviour == null)
        {
            fleeBehaviour = gameObject.AddComponent<FleeBehaviour>();
        }
        fleeBehaviour.enabled = true;
        
       

      
    }

    private void Wander()
    {

        if (wanderBehaviour == null)
        {
            wanderBehaviour = gameObject.AddComponent<WanderBehaviour>();
        }
        wanderBehaviour.enabled = true;


     
    }
}



