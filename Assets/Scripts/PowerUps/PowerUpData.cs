using UnityEngine;


public enum PowerUpType
{
    Shield,

    Magnet,

    DoubleScore,

    SlowMotion,

    Invincible,

    Heal
}


[CreateAssetMenu(
    fileName = "PowerUpData",
    menuName = "PowerUps/PowerUp Data")]
public class PowerUpData : ScriptableObject
{
    [Header("Information")]
    [SerializeField]
    private string powerUpName;


    [TextArea]
    [SerializeField]
    private string description;


    [SerializeField]
    private Sprite icon;



    [Header("Settings")]
    [SerializeField]
    private PowerUpType type;


    [SerializeField]
    private float duration = 5f;


    [SerializeField]
    private float value = 1f;



    [Header("Spawn Settings")]
    [SerializeField]
    [Range(1, 100)]
    private int spawnWeight = 10;




    //---------------------------------
    // PROPERTIES
    //---------------------------------


    public string PowerUpName =>
        powerUpName;


    public string Description =>
        description;


    public Sprite Icon =>
        icon;


    public PowerUpType Type =>
        type;


    public float Duration =>
        duration;


    public float Value =>
        value;


    public int SpawnWeight =>
        spawnWeight;

}