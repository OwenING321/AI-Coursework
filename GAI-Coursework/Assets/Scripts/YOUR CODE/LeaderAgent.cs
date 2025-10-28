using UnityEngine;

public class LeaderAgent : AllyAgent
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Vector3 startPosition;
    private SteeringAgent nearestAlly;
    
   
    private int guardCount = 2;
    protected override void InitialiseFromAwake()
    {
        //Find the closest 2 allies and make them align with him

        startPosition = transform.position;
        Debug.Log("hi?");
        gameObject.AddComponent<SeekToMouse>();

    }




    void Start()
    {
        CooperativeArbitration();
    }

     protected override void CooperativeArbitration()
    {

        if (!isGuard)
        {
            for (int activeGuards = 0; activeGuards <= guardCount; activeGuards++)
            {
                Debug.Log("Searching for Awesome");
                nearestAlly = GetNearestAgent(transform.position, GameData.Instance.allies);//Finds the 2 closest allies to player
                isGuard = true;


            }
        }
        base.CooperativeArbitration();


    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
