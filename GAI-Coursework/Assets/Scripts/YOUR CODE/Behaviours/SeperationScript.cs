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
           
             Vector3 offset = (steeringAgent.transform.position - ally.transform.position); //subtract this agent pos from ally pos to get a vector pointing away from ally

            float distance = offset.magnitude;
           
            if (distance < seperationRadius && distance > 0f)
            {
                // Apply inverse-square weighting
                seperationForce += offset.normalized / (distance * distance); // 1/r^2 - Normalise the offset to get direction and divide by distance squared
            }
        }

        seperationForce *= seperationStrength;
        return seperationForce;
    }

}
