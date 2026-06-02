using UnityEngine;

[CreateAssetMenu(fileName = "PowerUpSO", menuName = "Scriptable Objects/PowerUpSO")]
public class PowerUpSO : ScriptableObject
{
    [SerializeField] string PowerUpType; //to store what is the type of the power/perk you want equip the player with
    [SerializeField] float ValueChange; // normally when you equip the player with a perk/power you change the value of something
    [SerializeField] float time; // how the perk is gonna last in seconds
    public string GetPowerupType() // to let other scripts access the type of perk that is eqquiped to the player
    {
        return PowerUpType;
    }
    public float GetValueChange() // to let other scripts access the change of value
    {
        return ValueChange;
    }
    public float GetTime() // to let other scripts access the time
    {
        return time;
    }



}
