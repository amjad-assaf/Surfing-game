using UnityEngine;
using TMPro;
using UnityEngine.Rendering;
public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI ScoreText; // this is defining the text from unity into the code
    int score = 0; // to keep tracking of the score
    
    public void CalculateScore(int AdditionalScore) // this method is for calculating the score for the player and show it on the screen, additional score is when the player did a flip it add 100, or he won a level it add 200
    {
        score += AdditionalScore; // adds up the score total
        ScoreText.text = "Score: " + score; // display the score on the screen 
    }





}
