using System.Collections.Generic;
using UnityEngine;


public class GameManager : MonoBehaviour
{
    
    public static GameManager instance;
    [Header("Prefabs")]
    public GameObject prefabPlayer;
    public GameObject prefabPawn;
    [Header("Up-to-date Lists")]
    public List<Controller> players;
    public List<Pawn> tanks;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

        }
        else
        {
            Destroy(gameObject);
        }
        tanks = new List<Pawn>();
        players = new List<Controller>();

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartGame();
    }

    public void StartGame() 
    {
        //do everything we need for the game
        //spawn Player
        spawnPlayer();
       
        
        


    }

    
    public void spawnPlayer()
    {
        //spawn tank pawn
        Pawn tempTankPawn = spawnTank(prefabPawn);

        //spawn a player contorller(and storr it in a list)
        Controller tempPlayerController = spawnPlayerController(prefabPlayer);


        //have the player possess the pawn
        tempPlayerController.Possess(tempTankPawn);
        
        CameraController camController = Camera.main.GetComponent<CameraController>();
        camController.StartCamera(tempTankPawn);

    }
    public Pawn spawnTank(GameObject prefab)
    {
        GameObject tempTankObject = Instantiate<GameObject>(prefab, Vector3.zero, Quaternion.identity);
        return tempTankObject.GetComponent<Pawn>();
        
    }

    public Controller spawnPlayerController(GameObject prefab)
    {
        GameObject tempPlayer = Instantiate<GameObject>(prefab, Vector3.zero, Quaternion.identity);
        return tempPlayer.GetComponent<Controller>();
    }
}
