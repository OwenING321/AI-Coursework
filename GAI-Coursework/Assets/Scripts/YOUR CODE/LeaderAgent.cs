using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEditor.Experimental.GraphView;
using UnityEngine;


public class LeaderAgent : SteeringAgent
{ 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Attack.AttackType attackType = Attack.AttackType.AllyGun;
   private AllyAgent allyAgent;
    private SteeringAgent nearestAlly;
      private Transform allyPosition;
    private bool hasAssignedGuards = false;
   
   
    private int guardCount = 2;
    protected override void InitialiseFromAwake()
    {
        allyPosition = transform;
        gameObject.AddComponent<SeekToMouse>();
        hasAssignedGuards = false;

         

        //   allyAgent = gameObject.GetComponent<>();  
        //   var guards = allyAgent.AllyState.

    }

    private void AssignGuards()
    {
        var guards = GetNearestAgents(transform.position, GameData.Instance.allies, 2, this); //Get the 2 nearst Guards
        Debug.Log("Guard: " + guards + " at position " + transform.position);

        foreach (var guard in guards)
        {


            AllyAgent ally = guard as AllyAgent;

            ally.isGuard = true;
            ally.currentState = AllyAgent.AllyState.GUARD;


        }

    }
     protected override void CooperativeArbitration()
    {
       
        base.CooperativeArbitration();

        if (!hasAssignedGuards)
        {
          
                AssignGuards();
                hasAssignedGuards = true;
            
           

        }
       


        /* if (!allyAgent.isGuard)
         {
             for (int activeGuards = 0; activeGuards < guardCount; activeGuards++)
             {
                 Debug.Log("Searching for Awesome");
                 nearestAlly = GetNearestAgent(transform.position, GameData.Instance.allies);//Finds the 2 closest allies to player

                 allyAgent.currentState = AllyAgent.AllyState.GUARD;


             }
         }
        */


        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            attackType = Attack.AttackType.Melee;
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            attackType = Attack.AttackType.AllyGun;
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            attackType = Attack.AttackType.Rocket;
        }
        if (Input.GetKey(KeyCode.Space))
        {
            if (attackType == Attack.AttackType.Rocket && GameData.Instance.AllyRocketsAvailable <= 0)
            {
                attackType = Attack.AttackType.AllyGun;
            }

            AttackWith(attackType);
        }
        if (Input.GetMouseButtonDown(1))
        {
            SteeringVelocity = Vector3.zero;
            CurrentVelocity = Vector3.zero;
            var seekToMouse = GetComponent<SeekToMouse>();
            seekToMouse.enabled = !seekToMouse.enabled;
        }

      
    }

    protected override void UpdateDirection()
    {
        if (GetComponent<SeekToMouse>().enabled)
        {
            base.UpdateDirection();
        }
        else
        {
            var mouseInWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseInWorld.z = 0.0f;
            transform.up = Vector3.Normalize(mouseInWorld - transform.position);
        }
    }
    public static List<SteeringAgent> GetNearestAgents(Vector3 position, List<SteeringAgent> agents, int count, SteeringAgent excludeAgent = null) //Script for getting the nearest Agents
    {

     
        List<SteeringAgent> filteredAgents = new List<SteeringAgent>();
        List<SteeringAgent> nearestAgents = new List<SteeringAgent>();

        Debug.Log("Filtered agents");

        foreach (var agent in agents)
        {
            if (agent.Health >= 0f && agent != excludeAgent) //Check if closest agent isnt either dead and/or itself 
            {
                filteredAgents.Add(agent); //add the agents that made it past the check into a list
                Debug.Log("Filtered agents count: " + filteredAgents.Count);
            }

            filteredAgents.Sort((a, b) => ((a.transform.position - position).sqrMagnitude). // Compare 2 agents and calculate the distance to the leader
            CompareTo((b.transform.position - position).sqrMagnitude));

        }

        for (int i = 0; i < Mathf.Min(count, filteredAgents.Count); i++) // Adds the first agents from the filitered list
        {
            nearestAgents.Add(filteredAgents[i]); //add the closest filtered agenrs to nearest list
        }
        foreach (var agent in nearestAgents)
        {
            Debug.Log("Nearest agent: " + agent.name + " at " + agent.transform.position);
        }

        return nearestAgents;


    
    }

}
