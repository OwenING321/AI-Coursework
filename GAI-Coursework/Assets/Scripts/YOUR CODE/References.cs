/*
List references here in Harvard format:


Reynolds, C. (1999) Steering Behaviors For Autonomous Characters. Available at: https://www.red3d.com/cwr/steer/gdc99 used for a base understanding of all steering behaviours (Accessed: 27th October, 29th October, 6th November 2025).

   Unity Documentation: https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Mathf.Atan2.html used for the guards facing the enemies (Accessed: 13th November 2025).

Random.insideUnitCircle: https://discussions.unity.com/t/help-with-random-insideunitcircle/872941 used for generating random points within a circle for wander behaviour (Accessed: 14th November 2025).

Unity Documentation: https://learn.unity.com/tutorial/wander-o5 used for Wander behaviour and understanding it more (Accessed: 19th November 2025).

Stack OverFlow: https://stackoverflow.com/questions/37858551/implement-percent-chance-in-c-sharp used for % chance implementation (Accessed: 21st November 2025).

Blending Steering Behaviors: https://slsdo.github.io/steering-behaviors/#:~:text=The%20simplest%20way%20to%20combine,based%20on%20the%20agent%27s%20surroundings. used for understanding blending steering behaviours (Accessed: 1st December 2025).

Floor to int: https://docs.unity3d.com/6000.2/Documentation/ScriptReference/Mathf.FloorToInt.html used for converting world position to grid position (Accessed: 1st December 2025).

Mathf.Rad2Deg https://stackoverflow.com/questions/59373421/converting-radians-to-degrees-with-c-sharp used for converting radians to degrees - was suggested to use by AI (Accessed: 27th November 2025).


AI References:

AI was used as an assistant in understanding and implementing certain parts of the code. Below are specific references to where AI was used:

Separation script: https://copilot.microsoft.com   ' seperationForce += offset.normalized / (distance * distance); ' AI helped me to understand and included the "+=" as originally it was '=' which didnt work as well (Accessed: 25th November 2025).

Random.insideUnitCircle: https://copilot.microsoft.com  used for helping me understand how to use Random.insideUnitCircle (Accessed: 14th November 2025).

AI StartCoroutine : https://chat.openai.com  Suggested using StartCoroutine for the return to search state after a delay (Accessed: 5th December 2025).


*/