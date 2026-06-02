using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float TourqueAmount = 1f; // Rotation Speed serialized because we want to test things in the editor 
    [SerializeField] float NormalSpeed = 15f; // to toggle the speed between normal and Boost when the condition is met
    [SerializeField] float BoostSpeed = 25f;
    [SerializeField] ParticleSystem PowerUpeffect; // this is for when the player is having a power up, it starts an visual effect for that
    [SerializeField] ScoreManager scoreManager; // to keep track of the score
    [SerializeField] float BoostGravity = 2.0f; // to toggle between normal and boosted gravity
    [SerializeField] float NormalGtavity = 1.1f;
    InputAction MoveAction;// declaring the type for the moving part
    Rigidbody2D PlayerRigidBody;// declaring rigidbody2D to apply the rotation to it rather than access the rotation directly to not cause conflicts with the colliders 
    Vector2 MoveVector; // Declaring MoveVector to hold the value of moveaction variable
    SurfaceEffector2D surfaceEffector2D; // To access the speed because the speed is in it
    bool CanControll = true; // To check if the player crashed or not if true he cant control
    float previousRotaion; // this variable purpose is to hold the value of the current angle in the frame
    float totalRotation; //  is to calculate the rotation angle
    int ActivatePowerUpCount; // to keep track of how many powerup is active
    //------------------------------------------------------------------------------------
    void Start()
    {
        MoveAction = InputSystem.actions.FindAction("Move"); // Setting the MoveAction to use the input system action specific to Move part of the input actions
        PlayerRigidBody = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindFirstObjectByType<SurfaceEffector2D>(); // to get the Effector and set the value for it
    }
    //------------------------------------------------------------------------------------
    void Update()
    {
        if(CanControll) // checks constantly if the player is allowed to move every frame 
        {
        RotatePlayer();
        BoostPlayer();
        CalculateFlips();
        }
        
    }
    //------------------------------------------------------------------------------------
    void RotatePlayer() //this method is for rotation only
    {
    MoveVector = MoveAction.ReadValue<Vector2>(); // Setting the value of Moveaction to MoveVector
        
    if(MoveVector.x > 0) //this if check whether the player is pressing the left key if true it will rotate the player counter clockwise
    {
        PlayerRigidBody.AddTorque(-TourqueAmount);
    }
    else if(MoveVector.x < 0) //this if check whether the player is pressing the right key if true it will rotate the player  clockwise
    {
        PlayerRigidBody.AddTorque(TourqueAmount);
    }
    }
    //------------------------------------------------------------------------------------
    void BoostPlayer() // this method is for Boost and normal speed and checking if the condition is met
    {
        if (MoveVector.y > 0) // this if check whether the player is pressing the up key if true modify the speed to Boost speed else is normal speed
        {
            surfaceEffector2D.speed = BoostSpeed;
        }  
        else if(MoveVector.y < 0)
        {
            surfaceEffector2D.speed = NormalSpeed;
            PlayerRigidBody.gravityScale = BoostGravity;
        }
        else if(MoveVector.y == 0)
        {
            surfaceEffector2D.speed = NormalSpeed;
            PlayerRigidBody.gravityScale = NormalGtavity;
        }

    }
    public void DisableControll() // this method is to modify the can controll method from true to false
    {
        CanControll = false;
    }
    void CalculateFlips() // this method is for counting the players flips and converting them into score
    {
        float CurrentRotaion = transform.rotation.eulerAngles.z; // this is to get the current rotation in the game
        totalRotation += Mathf.DeltaAngle( previousRotaion , CurrentRotaion ); // to modify the total rotation, i used mathf.deltaAngle to have the shortest angle between 2 angles and store it into variable we can use in the next if statement
        if(totalRotation > 360 || totalRotation < -360) // this if statement compare the angle of the player to 360,-360 to check if he did a flip, true reset the rotation back to 0 and add the score by 100
        {
         scoreManager.CalculateScore(100); 
        totalRotation = 0;
        }
        previousRotaion =CurrentRotaion; // this variable store the value of the angle of the frame to the next frame to compare them
       
        
    }
    public void ActivatePowerUp(PowerUpSO powerup)
    {
        PowerUpeffect.Play(); // plays viusal effect for the player to see when he has a powerup
        ActivatePowerUpCount++; // increase the power up count by one
        if(powerup.GetPowerupType() == "Speed") // this if statement check what type is the perk is equiped, if speed modify normal and boost speed
        {
            NormalSpeed += powerup.GetValueChange();
            BoostSpeed += powerup.GetValueChange();
        }
        else if (powerup.GetPowerupType() == "Torque") // check if torque modify the tourque
        {
            TourqueAmount += powerup.GetValueChange();
        }


    }
    public void DeactivatePowerUp(PowerUpSO powerUp)
    {   
        ActivatePowerUpCount--; // decrease the total of power ups the player has
        if(ActivatePowerUpCount == 0)
        {
            PowerUpeffect.Stop();
        }
          if(powerUp.GetPowerupType() == "Speed") // this if statement check what type is the perk is equiped, if speed modify normal and boost speed
        {
            NormalSpeed -= powerUp.GetValueChange();
            BoostSpeed -= powerUp.GetValueChange();
        }
        else if (powerUp.GetPowerupType() == "Torque") // check if torque modify the tourque
        {
            TourqueAmount -= powerUp.GetValueChange();
        }

    }



}