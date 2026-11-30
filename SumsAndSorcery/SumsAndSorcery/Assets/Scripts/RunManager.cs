/**********************************************************************
 * Author/Editor:  Noah Stern (IT & GD)                                                                                                              
 * Creation Date:  November 29, 2026
 * Last Modified:  November 29, 2026
 * Project:        Sums & Sorcery
 * Filename:       RunManager.cs
 * Purpose:        Used to keep track of and Create runs
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using UnityEngine;

public class RunManager : MonoBehaviour
{
    //The player Prefab
    [SerializeField]
    private GameObject _prefabPlayer;

    //The current player object
    public Player thePlayer { get; private set; }

    //Starts a new run
    public void StartNewRun()
    {
        //Destroy the player if it exists already
        if (thePlayer != null)
        {
            Destroy(thePlayer.transform.root.gameObject);
        }

        //Generate a new map
        RunState.MapNewRun();

        //Check if the prefab exists
        if (_prefabPlayer == null)
        {
            Debug.LogError("Player Prefab has not been assigned!");
            return;
        }

        //Create the player prefab
        GameObject playerObject = Instantiate(_prefabPlayer);

        //Get the Player script from the prefab
        thePlayer = playerObject.GetComponentInChildren<Player>();

        //Check if the Player script exists
        if (thePlayer == null)
        {
            Debug.LogError("Player script could not be found in the prefab!");
            Destroy(playerObject);
            return;
        }

        //Initialize the player's starting stats
        thePlayer.MakePlayer();

        //Keep the player between scenes
        DontDestroyOnLoad(playerObject);
    }//end StartNewRun

}//end RunManager

/**********************************************************************/
/*
/* MODIFICATION HISTORY
/*
/**********************************************************************/
/* Author:     Noah Stern                                                   
/* Date:       November 29, 2026
/* Update:     Created and instantiated
/* Time Spent: 10 minutes
/*
/**********************************************************************/