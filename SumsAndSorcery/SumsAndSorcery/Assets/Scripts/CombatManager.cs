/**********************************************************************
 * Author/Editor:  Tre Hamilton (CS), Noah Stern (GD & IT)                                                                                                             
 * Creation Date:  November 17, 2026
 * Last Modified:  November 29, 2026
 * Project:        Sums & Sorcery
 * Filename:       CombatManager.cs
 * Purpose:        
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using UnityEngine;
using UnityEngine.SceneManagement;

public class CombatManager : MonoBehaviour
{
    //The win and loss screens
    [SerializeField] private GameObject _winScreen;
    [SerializeField] private GameObject _loseScreen;

    private Player _player;
    //private List<Enemy> _enemy; THE CORRECT VERSION, but not for the prototype
    [SerializeField] private GameObject _enemyPrefab;
    private Enemy _enemy;
    //private expressionManager _expressionManager;
    public int turnNumber { get; private set; }
    //private TurnState _currentTurn;
    private bool _isCombatActive;


    //Call when scene starts
    private void Start()
    {
        StartCombat();
    }//end Start


    public void StartCombat() 
    {
        //Get the player and enemys
        _player = FindAnyObjectByType<Player>();
        _player.ResetBlock();
        if (_player == null)
        {
            Debug.LogError("Player could not be found");
            return;
        }

        GameObject enemyObject = Instantiate(_enemyPrefab);

        _enemy = enemyObject.GetComponentInChildren<Enemy>();

        _enemy.MakeEnemy();

       //_enemy = FindAnyObjectByType<Enemy>();

        if (_enemy == null)
        {
            Debug.LogError("enemy could not be found");
            return;
        }

        //Reset combat trackers (turn number and combat active boolean)
        turnNumber = 1;
        _isCombatActive = true;

        //Debug.Log("is combat active: " + _isCombatActive);

        StartPlayerTurn();
    }//end StartCombat

    public void EndCombat() 
    {
        if( _isCombatActive  == false)
        {
            return;
        }//end if

        _isCombatActive = false;
        RunState.CompleteCurrentNode();

        //If that was the boss, put the win screen up
        if (RunState.RunCompleted == true)
        {
            _winScreen.SetActive(true);
            return;
        }//end if

        SceneManager.LoadScene("Map");

    }//end EndCombat

    public void StartPlayerTurn() 
    {
        
        if(_isCombatActive == false ||  _player == null)
        {
            return;
        }//end if

        _player.RestoreEnergy();

        //Debug.Log("Player Turn: " + turnNumber);
    }

    public void EndPlayerTurn() 
    {
        if(CheckVictoryConditions() == true)
        {
            EndCombat();
            return;
        }//end if

        if(CheckDefeatConditions() == true)
        {
            _isCombatActive = false;
            _loseScreen.SetActive(true);
            //Debug.Log("Player lost");
            return;
        }//end if

        //Start the enemy's turn
        StartEnemyTurn();

    }//end EndPlayerTurn

    //Added an int amount
    public void ExecuteAttack(CharacterBase attacker, CharacterBase target, int amount) 
    {
        if (_isCombatActive == false || attacker == null || target == null)
        {
            return;
        }//end if

        target.TakeDamage(amount);

        Debug.Log("Attack just dealt: " + amount);

        if(CheckVictoryConditions() == true)
        {
            EndCombat();
        }//end if
    }//end ExecuteAttack

    //Added int amount
    public void ExecuteDefend(CharacterBase defender, int amount) 
    {
        if(_isCombatActive == false || defender == null)
        {
            return;
        }//end if

        defender.Block(amount);

        Debug.Log(defender + " gained " + amount + " block");
    }//end ExecuteDefend

    public bool CheckVictoryConditions() 
    {
        if (_enemy != null && _enemy.IsAlive() == false)
        {
            return true;
        }//end if
        else
        {
            return false;
        }//end else
    }//end CheckVictoryConditions

    public bool CheckDefeatConditions() 
    {
        if(_player != null && _player.IsAlive() == false)
        {
            return true;
        }//end if
        else
        {
            return false;
        }//end else
    }//end CheckDefeatConditions


    public void StartEnemyTurn()
    {
        if(_isCombatActive == false || _enemy == null)
        {
            return;
        }//end if

        _enemy.Attack(_player);

        if(CheckDefeatConditions() == true)
        {
            _loseScreen.SetActive(true);
            //Debug.Log("Player lost");
            _isCombatActive = false;
            return;
        }//end if

        //Reset the player's block, increment the turn number start the player's turn
        _player.ResetBlock();
        turnNumber++;
        StartPlayerTurn();


    }//end StartEnemyTurn
    
}//end CombatManager

/**********************************************************************/
/*
/* MODIFICATION HISTORY
/*
/**********************************************************************/
/* Author:     Noah Stern, Tre Hamilton                                                   
/* Date:       November 29, 2026
/* Update:     Implemented basic prototype variants of methods
/* Time Spent: 50 minutes
/*
/**********************************************************************/