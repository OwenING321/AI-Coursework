using UnityEngine;

public class SeperationScript : SteeringBehaviour
{


    // This script is for making sure the allies dont hide in each other

    public float separationRadius = 2.0f;
    public float separationStrength = 5.0f;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        Vector3 separationForce = Vector3.zero;

        foreach (var ally in GameData.Instance.allies) //goes through all allies
        {
           
             Vector3 offset = (steeringAgent.transform.position - ally.transform.position); 

            float distance = offset.magnitude;
           
            if (distance < separationRadius && distance > 0f)
            {
                // Apply inverse-square weighting
                separationForce = offset.normalized / (distance * distance);
            }
        }

        separationForce *= separationStrength;
        return separationForce;
    }

}
