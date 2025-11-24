using UnityEngine;

public class SeperationScript : SteeringBehaviour
{


    // This script is for making sure the allies dont hide in each other

    public float seperationRadius = 4.0f;
    public float seperationStrength = 7.0f;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        Vector3 seperationForce = Vector3.zero;

        foreach (var ally in GameData.Instance.allies) //goes through all allies
        {
           
             Vector3 offset = (steeringAgent.transform.position - ally.transform.position); 

            float distance = offset.magnitude;
           
            if (distance < seperationRadius && distance > 0f)
            {
                // Apply inverse-square weighting
                seperationForce = offset.normalized / (distance * distance);
            }
        }

        seperationForce *= seperationStrength;
        return seperationForce;
    }

}
