using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Unity.PlasticSCM.Editor.WebApi;
using Unity.VisualScripting;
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
    private bool hasAssignedCowards = false;
    

    public static LeaderAgent Instance; 
   
    private int guardCount = 2;
    protected override void InitialiseFromAwake()
    {
        allyPosition = transform;
        gameObject.AddComponent<SeekToMouse>();
        hasAssignedGuards = false;
        hasAssignedCowards = false;
        

    }

   

    // THE LEADER ASSIGNS ALL ROLES
    private void AssignGuards()
    {
        var guards = GetNearestAgents(transform.position, GameData.Instance.allies, Random.Range(2, 3), this); //Get the 2 nearst Guards but Experimenting with 1-3 guards
        

        foreach (var guard in guards)
        {


            AllyAgent ally = guard as AllyAgent;

            ally.isGuard = true;
            ally.currentState = AllyAgent.AllyState.GUARD;
           
  
        }

    }

    private void AssignCowards()
    {
        

        var cowards = GetFurthestAgents(transform.position, GameData.Instance.allies, Random.Range(3,3), this); //Get the 2 furthest Cowards but Experimenting with 1-3 cowards

        Debug.Log("Coward: " + cowards + " at position " + transform.position);

        foreach (var coward in cowards)
        {

            AllyAgent ally = coward as AllyAgent;

            ally.isCoward = true;
            ally.currentState = AllyAgent.AllyState.COWARD;

            // Instead could i set up a flag so when the Attack State is true there is a random chance the Cowards can run?

        }

    }

    //Every role not assigned is a normal ally who searches - attacks - searches repeat.


    protected override void CooperativeArbitration()
    {
       
        base.CooperativeArbitration();

        

        if (Health <= 0f)
        {
             OnDeath();
        }


        if (!hasAssignedGuards)
        {
                Instance = this; // I want to access Leader globally (MAINLY FOR HIS POSITION)
                AssignGuards();
            hasAssignedGuards = true;

        }
       
        if (!hasAssignedCowards)
        {
            AssignCowards();
            hasAssignedCowards = true;
        }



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

    private void OnDeath()
    {
        Debug.Log("DEAD");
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
    public static List<SteeringAgent> GetNearestAgents(Vector3 position, List<SteeringAgent> agents, int count, SteeringAgent thisAgent = null) 
    {

     
        List<SteeringAgent> filteredAgents = new List<SteeringAgent>();
        List<SteeringAgent> nearestAgents = new List<SteeringAgent>();

        Debug.Log("Filtered agents");

        foreach (var agent in agents)
        {
            if (agent.Health >= 0f && agent != thisAgent) //Check if closest agent isnt either dead and/or itself 
            {
                filteredAgents.Add(agent); //add the agents that made it past the check into a list
                
            }

            filteredAgents.Sort((a, b) => ((a.transform.position - position).sqrMagnitude). // Compare 2 agents and calculate the distance to the leader
            CompareTo((b.transform.position - position).sqrMagnitude));

        }

        for (int i = 0; i < Mathf.Min(count, filteredAgents.Count); i++) // Adds the first agents from the filitered list
        {
            nearestAgents.Add(filteredAgents[i]); //add the closest filtered agenrs to nearest list
        }
      
        return nearestAgents;


    
    }

    // THEN I WANT TO CREATE A GET FURTHERST AGENT THING TO MAKE COWARDS -- EVERYONE SHOULD BE ALLYAGENT TO BEGIN WITH
    public static List<SteeringAgent> GetFurthestAgents(Vector3 position, List<SteeringAgent> agents, int count, SteeringAgent thisAgent = null)
    {


        List<SteeringAgent> filteredAgents = new List<SteeringAgent>();
        List<SteeringAgent> furthestAgents = new List<SteeringAgent>();

        Debug.Log("Filtered agents");

        foreach (var agent in agents)
        {
            if (agent.Health >= 0f && agent != thisAgent) //Check if furthest agent isnt either dead and/or itself 
            {
                filteredAgents.Add(agent); //add the agents that made it past the check into a list

            }

            filteredAgents.Sort((a, b) => ((a.transform.position - position).sqrMagnitude). // Compare 2 agents and calculate the distance to the leader
            CompareTo((b.transform.position - position).sqrMagnitude));

        }

        for (int i = 0; i < Mathf.Min(count, filteredAgents.Count); i++) // Adds the last agents from the filitered list
        {
            int index = filteredAgents.Count - 1 - i;
            furthestAgents.Add(filteredAgents[index]); //add the closest filtered agenrs to nearest list
        }

        return furthestAgents;



    }
}
