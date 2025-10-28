using UnityEngine;

public class AllyAgent : SteeringAgent
{
	private Attack.AttackType attackType = Attack.AttackType.AllyGun;
	private Transform allyPosition;
    public bool isGuard = false;

	private enum AllyState {

		DEFAULT,
		GUARD,


	}
    protected override void InitialiseFromAwake()
	{
		allyPosition = transform;

		gameObject.AddComponent<SeekToMouse>();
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

					//Guard Behaviour

					break;

                
            }
			
	

		
	
		base.CooperativeArbitration();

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
			if(attackType == Attack.AttackType.Rocket && GameData.Instance.AllyRocketsAvailable <= 0)
			{
				attackType = Attack.AttackType.AllyGun;
			}

			AttackWith(attackType);
		}
		if(Input.GetMouseButtonDown(1))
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
}
