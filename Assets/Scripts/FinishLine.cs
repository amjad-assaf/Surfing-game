using UnityEngine;
using UnityEngine.SceneManagement;
public class FinishLine : MonoBehaviour
{
    [SerializeField] float restartDelay = 1f; //to control when to restart the level
    [SerializeField] ParticleSystem WinEffect; // win effect plays when the player won the level
    ScoreManager scoreManager; // this is for when the player win we add an extra 200 bonus 
    void Start()
    {
         scoreManager = FindFirstObjectByType <ScoreManager> (); // there is only one scoring system

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        int PlayerLayer = LayerMask.NameToLayer("Player");// Convert the layer named in the quotes to number which in this case is the player        
        if(collision.gameObject.layer == PlayerLayer) //This statement gets the layer from the colliding object with the finish line and compare it to the player layer if true the player wins if false discard
        {
            WinEffect.Play(); // start playing visual effects for the player to see he won the level
            Invoke("ReloadScene",restartDelay);// to give the player sometime to see he won the level
            scoreManager.CalculateScore(200); // adds a score of 200 just because he won the level
        }

    }

 void ReloadScene() //for the invoke method to reset the level
    {
     SceneManager.LoadScene(0);
    }



}
