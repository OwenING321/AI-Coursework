using UnityEngine;

public class AllyAgent : SteeringAgent
{
	
	private Transform allyPosition;
    public bool isGuard = false;
	public bool isDefault = false;

	public bool isCoward = false;
	
	private AlignBehaviour alignBehaviour;
	private FleeBehaviour fleeBehaviour;
 //   private SearchBehaviour searchBehaviour;
    public WanderBehaviour wanderBehaviour;
    //private GuardAgent guardAgent;
	public SteeringAgent nearestEnemyAgent;
    private GuardShooting guardShooting;

  
    
    public enum AllyState {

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
		alignBehaviour = gameObject.AddComponent<AlignBehaviour>();
		fleeBehaviour = gameObject.AddComponent<FleeBehaviour>();
        wanderBehaviour = gameObject.AddComponent<WanderBehaviour>();
        guardShooting = gameObject.AddComponent<GuardShooting>();
      //  guardAgent = gameObject.AddComponent<GuardAgent>();

       // searchBehaviour = gameObject.AddComponent<SearchBehaviour>();

        isDefault = true;

        // searchBehaviour.enabled = false;
        wanderBehaviour.enabled = false;
        alignBehaviour.enabled = false;
        fleeBehaviour.enabled = false;
		guardShooting.enabled = false;
       // guardAgent.enabled = false;
    }
	
	protected override void CooperativeArbitration()
	{

        nearestEnemyAgent = GetNearestAgent(transform.position, GameData.Instance.enemies);

        switch (currentState)
        {
           
            case AllyState.SEARCH:
                
              //  searchBehaviour.enabled = true;
                alignBehaviour.enabled = false;
                fleeBehaviour.enabled = false;
                break;

            case AllyState.GUARD:

                //  searchBehaviour.enabled = false;
              
                alignBehaviour.enabled = true;
                fleeBehaviour.enabled = false;
                

                if (GetComponent<AlignBehaviour>() == null) { 
                gameObject.AddComponent<AlignBehaviour>();
                }

                if (GetComponent<GuardAgent>() == null)
                {
                    gameObject.AddComponent<GuardAgent>();
                }

                if (GetComponent<SeperationScript>() == null)
                {
                    gameObject.AddComponent<SeperationScript>();
                }   

            

                break;

            case AllyState.COWARD:  
               
                
                alignBehaviour.enabled = false;
                if (GetComponent<SeperationScript>() == null)
                {
                    gameObject.AddComponent<SeperationScript>();
                }
                break;


            case AllyState.ATTACK:
             //   wanderBehaviour.enabled = false;
              //  searchBehaviour.enabled = false;
                alignBehaviour.enabled = false;
                fleeBehaviour.enabled = false;
                break;
        }


        base.CooperativeArbitration();

	
	}

	
}
