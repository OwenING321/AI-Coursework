using UnityEngine;

public class AllyAgent : SteeringAgent
{
	
	private Transform allyPosition;
    public bool isGuard = false;

	
	private AlignBehaviour alignBehaviour;
	private FleeBehaviour fleeBehaviour;

    
    private enum AllyState {

		DEFAULT,
		GUARD,
		COWARD


	}
    protected override void InitialiseFromAwake()
	{
		allyPosition = transform;
		alignBehaviour = gameObject.AddComponent<AlignBehaviour>();
		fleeBehaviour = gameObject.AddComponent<FleeBehaviour>();
       

        alignBehaviour.enabled = false;
		fleeBehaviour.enabled = false;
    }
	//Create a Finite State Machine, Default and then Guard Behaviour
	protected override void CooperativeArbitration()
	{

        AllyState allyState = AllyState.DEFAULT;


        if (isGuard)
		{
			allyState = AllyState.GUARD;
			
			Debug.Log(allyState);
		}


            //Change Agent to GuardAgent?

            

			switch (allyState)
			{

				case AllyState.DEFAULT:

               
                //Default Behaviour

                break; 

				case AllyState.GUARD:

				alignBehaviour.enabled = true; //Align with Leader
			

                //Guard Behaviour
                //	Align with 
                break;

				case AllyState.COWARD:

                fleeBehaviour.enabled = true;

                break;
                
            }
			
		base.CooperativeArbitration();

	
	}

	
}
