using UnityEngine;

public class SnowTrail : MonoBehaviour
{
    [SerializeField] ParticleSystem SnowEffect; // for the snow effect particles 
    /*
    *************************************************************************
    This script is to create snow effect after the player when the player is in contact with the floor
    *************************************************************************
    */
   
    void OnCollisionEnter2D(Collision2D collision) // this method is for when the player IS colliding with/ is on the floor it create a snow trail effect after the player
    {
        int FloorLayer = LayerMask.NameToLayer("Floor");// Convert the layer named in the quotes to number which in this case is the Floor
        if(collision.gameObject.layer == FloorLayer) 
        {
            SnowEffect.Play(); // trigger the snow visual effect
        }
        


    }
    void OnCollisionExit2D(Collision2D collision) // this method is when the player STOPED colliding with/ isn't on the floor it stoped/ disabled the snow effect
    {
    int FloorLayer = LayerMask.NameToLayer("Floor");// Convert the layer named in the quotes to number which in this case is the Floor

    if(collision.gameObject.layer == FloorLayer)
    {
        SnowEffect.Stop(); // stop the visual effect from triggering 
    }
    }
}
