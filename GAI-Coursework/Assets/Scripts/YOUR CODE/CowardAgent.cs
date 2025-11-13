using NUnit.Framework.Constraints;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class CowardAgent : MonoBehaviour
{
    private AllyAgent allyAgent;
    private FleeBehaviour fleeBehaviour;
    private WanderBehaviour wanderBehaviour;

    private bool hasFled = false;
    private float stateTimer = 0f;
    private float fleeDuration = 3f;
    private float wanderDuration = 5f;
    public float distanceUntilRun = 15f;

    private enum CowardState
    { 
      FLEEING,
      WANDERING 
    }
    private CowardState currentPhase;

    void Awake()
    {
        allyAgent = GetComponent<AllyAgent>();
        fleeBehaviour = GetComponent<FleeBehaviour>();
        wanderBehaviour = GetComponent<WanderBehaviour>();
    }

    void LateUpdate()
    {
        if (allyAgent.nearestEnemyAgent == null) return;

        float distance = Vector3.Distance(transform.position, allyAgent.nearestEnemyAgent.transform.position);

        if (distance <= distanceUntilRun && !hasFled)
        {
            if (Random.Range(0, 100) > 10)
            {
                currentPhase = CowardState.FLEEING;
                stateTimer = fleeDuration;
                hasFled = true;
            }
        }

        switch (currentPhase)
        {
            case CowardState.FLEEING:
                fleeBehaviour.enabled = true;
                wanderBehaviour.enabled = false;
                stateTimer -= Time.deltaTime;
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



