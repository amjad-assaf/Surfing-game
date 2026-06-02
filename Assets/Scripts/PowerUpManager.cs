using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    [SerializeField] PowerUpSO powerUp;
    
    PlayerController Movement;
    SpriteRenderer PerkRenderer;
    float TimeLeft;
    void Start()
    {
        Movement = FindFirstObjectByType<PlayerController>();
        PerkRenderer = GetComponent <SpriteRenderer> ();
        TimeLeft = powerUp.GetTime();
    }
    void Update()
    {
        CountDownTimer();
    }
    void CountDownTimer()
    {
        if (!PerkRenderer.enabled)
        {
            
            if(TimeLeft > 0)
            {
            
            TimeLeft -= Time.deltaTime;
            if(TimeLeft <=0 )
            {
                Movement.DeactivatePowerUp(powerUp);
            }
            }
            
            
        }

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        int PlayerLayer = LayerMask.NameToLayer("Player");
    
        if(collision.gameObject.layer == PlayerLayer && PerkRenderer.enabled ) // this if statement check the player has triggerd the perk or not and have the perk already equiped or not 
        {
            PerkRenderer.enabled = false; // this is to hide the perk icon from the screen
            Movement.ActivatePowerUp(powerUp);
        }
        
        
    }





}
