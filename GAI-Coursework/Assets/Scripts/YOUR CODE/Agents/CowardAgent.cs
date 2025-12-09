using NUnit.Framework.Constraints;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Unity.VisualScripting;
using UnityEngine;
using static AllyAgent;
public class CowardAgent : MonoBehaviour
{
    private AllyAgent allyAgent;
    private FleeBehaviour fleeBehaviour;
    private WanderBehaviour wanderBehaviour;
   
      
    private bool hasFled = false;
    private float stateTimer = 5f;
    private float wanderDuration = 5f;
    public float distanceUntilRun = 15f;

    public enum CowardState
    { 
      FLEEING,
      WANDERING,
      SEARCHING
    }
    public CowardState currentPhase = CowardState.SEARCHING;

    void Awake()
    {
        allyAgent = GetComponent<AllyAgent>();
        fleeBehaviour = GetComponent<FleeBehaviour>();
        wanderBehaviour = GetComponent<WanderBehaviour>();
       

        wanderBehaviour.enabled = false;
        fleeBehaviour.enabled = false;
    }

    void Update()
    {
        if (allyAgent.nearestEnemyAgent == null)
        {
            return;
        }

        float distanceToEnemy = Vector3.Distance(transform.position, allyAgent.nearestEnemyAgent.transform.position);

        switch (currentPhase)
        {

            case CowardState.SEARCHING:  //COWARD STATES - SEARCHING, FLEEING, WANDERING.

                DisableBehaviours(); //disables irrelavent behaviours

                Search();  // Adds the wander/seek behaviour

                if (distanceToEnemy <= distanceUntilRun && !hasFled)
                {
                    allyAgent.currentState = AllyAgent.AllyState.ATTACK; //act as a normal ally but is still a coward with the isCoward flag.
                    
                }
          
                break;


            case CowardState.FLEEING:  // fleeing is activated from the attack state

                DisableBehaviours();
                Flee(); //Flees from enemies

                stateTimer -= Time.deltaTime;
                

                if (stateTimer <= 0)
                {

                    currentPhase = CowardState.WANDERING; //Flee for 5 seconds then wander
                    stateTimer = wanderDuration;
                }

                break;

            case CowardState.WANDERING:
               

              DisableBehaviours();
                Wander();

              
                stateTimer -= Time.deltaTime;

                if (stateTimer <= 0)
                {
                    wanderBehaviour.enabled = false;
                    hasFled = false;
                    currentPhase = CowardState.SEARCHING; //Aimlessly wander for 5 seconds then wander with seek
                }

                break;
        }

    }


    private void DisableBehaviours()
    {
        if (allyAgent.wanderSeekBehaviour != null) { allyAgent.wanderSeekBehaviour.enabled = false; }
        if (fleeBehaviour != null) { fleeBehaviour.enabled = false; }
        if (wanderBehaviour != null) { wanderBehaviour.enabled = false; }
    }

    private void Search() { 

        if (allyAgent.wanderSeekBehaviour == null)
        {
            allyAgent.wanderSeekBehaviour = gameObject.AddComponent<WanderSeekBehaviour>(); 
        }
        allyAgent.wanderSeekBehaviour.enabled = true;

    }

    private void Flee()
    {

        if (fleeBehaviour == null)
        {
            fleeBehaviour = gameObject.AddComponent<FleeBehaviour>();
        }
        fleeBehaviour.enabled = true;
        


        hasFled = true;

    }

    private void Wander()
    {

        if (wanderBehaviour == null)
        {
            wanderBehaviour = gameObject.AddComponent<WanderBehaviour>();
        }
        wanderBehaviour.enabled = true;

        if (allyAgent.lookAtBehaviour == null)
        {
            allyAgent.lookAtBehaviour.enabled = true;
        }

    }
}



