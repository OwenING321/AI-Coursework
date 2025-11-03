using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;


public class LeaderAgent : SteeringAgent
{ 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Attack.AttackType attackType = Attack.AttackType.AllyGun;
   private AllyAgent allyAgent;
    private SteeringAgent nearestAlly;
      private Transform allyPosition;
   
   
    private int guardCount = 2;
    protected override void InitialiseFromAwake()
    {
        allyPosition = transform;
        gameObject.AddComponent<SeekToMouse>();  //Currently working on maybe having states being initilised from the leader? ill need to think about it when im more in it.
        //   allyAgent = gameObject.GetComponent<>();  
        //   var guards = allyAgent.AllyState.

    }
     protected override void CooperativeArbitration()
    {
       
        base.CooperativeArbitration();
       
         if (!allyAgent.isGuard)
         {
             for (int activeGuards = 0; activeGuards < guardCount; activeGuards++)
             {
                 Debug.Log("Searching for Awesome");
                 nearestAlly = GetNearestAgent(transform.position, GameData.Instance.allies);//Finds the 2 closest allies to player

                 allyAgent.currentState = AllyAgent.AllyState.GUARD;


             }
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
