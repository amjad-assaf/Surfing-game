using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{   
    [SerializeField] ParticleSystem LossEffect; // this is for when the player crash his head the game shows visual apperance 
    PlayerController Movement;//to make sure the player doesn't move after crash

    void Start()
    {
     Movement = FindFirstObjectByType<PlayerController>(); // because there is only one player is controlling the game
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        int FloorLayer = LayerMask.NameToLayer("Floor");// Convert the layer named in the quotes to number which in this case is the Floor

        if(collision.gameObject.layer == FloorLayer) //this if statement is for when the player's head crashes into the floor it reload to level 1, play loss effect and dissable player movement after crashing
        {
            Movement.DisableControll(); // this is where we invoke and modify the can control bool 
            LossEffect.Play();// start to play the visual effect
            Invoke("ReloadScene",2f);// this is for when the player crashes it restart from level 1
        }
    }
    void ReloadScene() // this method is used for the invoke method and as the name says it reload the scene
    {
     SceneManager.LoadScene(0);
    }
}
