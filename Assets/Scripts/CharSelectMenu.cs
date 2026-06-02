using System;
using UnityEngine;

public class CharSelectMenu : MonoBehaviour
{

    [SerializeField] GameObject ScoreCanvas; //this is to initialize the score canvas
    [SerializeField] GameObject DinoSprite; // to toggle between the Dino and frog we need to initialize them
    [SerializeField] GameObject FrogSprite;
    void Start()
    {
        Time.timeScale =0; // i want to stop the game to let the player chose the character they would like so i stopped the game 
    }

    void BeginGame() // this method is for when the player is ready and chose the character it will resume the game and show the score text and hide the selection menu
    {
        Time.timeScale = 1f;
        ScoreCanvas.SetActive(true); // this is to show the score menu
        gameObject.SetActive(false); // this will disable the selection menu, the way it is refrenced> it will be held by the serialize field so you can access it by the game object refrence
    }
    public void ChooseDino()
    {
        DinoSprite.SetActive(true); // assuming the player chose the Dino i set it to apper visually to the player
        BeginGame(); // this will call the beging game method and will resume the game

    }
    public void ChoseFrog()
    {
        FrogSprite.SetActive(true); // assuming the player chose the Frog i set it to apper visually to the player
        BeginGame(); // this will call the beging game method and will resume the game
    }





}
