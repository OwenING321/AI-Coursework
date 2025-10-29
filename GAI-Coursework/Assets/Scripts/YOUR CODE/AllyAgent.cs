using UnityEngine;

public class AllyAgent : SteeringAgent
{
	
	private Transform allyPosition;
    public bool isGuard = false;
	public bool isCoward = false;
	public bool isDefault = false;

	
	private AlignBehaviour alignBehaviour;
	private FleeBehaviour fleeBehaviour;
	public SteeringAgent nearestEnemyAgent;
  
    
    public enum AllyState {

		DEFAULT,
		GUARD,
		COWARD


	}
    public AllyState currentState = AllyState.DEFAULT;


    protected override void InitialiseFromAwake()
	{
		allyPosition = transform;
		alignBehaviour = gameObject.AddComponent<AlignBehaviour>();
		fleeBehaviour = gameObject.AddComponent<FleeBehaviour>();
		isDefault = true;
       

        alignBehaviour.enabled = false;
		fleeBehaviour.enabled = false;
    }
	//Create a Finite State Machine, Default and then Guard Behaviour
	protected override void CooperativeArbitration()
	{

        //Change Agent to GuardAgent?

        switch (currentState)
        {
           
            case AllyState.DEFAULT:
                alignBehaviour.enabled = false;
                fleeBehaviour.enabled = false;
                break;

            case AllyState.GUARD:
                alignBehaviour.enabled = true;
                fleeBehaviour.enabled = false;
                break;

            case AllyState.COWARD:
               // Debug.Log("Am i Muted");
                alignBehaviour.enabled = false;
                fleeBehaviour.enabled = true;
                break;
        }


        base.CooperativeArbitration();

	
	}

	
}
