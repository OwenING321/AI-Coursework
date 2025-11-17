using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class OSearchBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    AllyAgent allyAgent;
    void Start()
    {
        allyAgent = GetComponent<AllyAgent>();
    }

    // Update is called once per frame
    void Update()
    {
       
        if (allyAgent.isCoward) {

            Debug.Log("Coward is Searching");
        }
    }
}
