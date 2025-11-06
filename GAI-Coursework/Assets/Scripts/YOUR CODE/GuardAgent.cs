using Unity.VisualScripting;
using UnityEngine;

public class GuardAgent : AllyAgent
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private AlignBehaviour alignBehaviour;
   


    protected override void InitialiseFromAwake()
    {
      

    }

    void Start()
    {
        alignBehaviour = gameObject.AddComponent<AlignBehaviour>();
    }

    // Update is called once per frame
    void Update()
    {
        //if (leader != null) { Align, if not, coward?)
    }
}
