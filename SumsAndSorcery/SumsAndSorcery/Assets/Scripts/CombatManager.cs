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
    private Player _player;
    //private List<Enemy> _enemy; THE CORRECT VERSION, but not for the prototype
    [SerializeField] private GameObject _enemyPrefab;
    private Enemy _enemy;
    //private expressionManager _expressionManager;
    public int turnNumber { get; private set; }
    //private TurnState _currentTurn;
    private bool _isCombatActive;
    public bool isCombatActive => _isCombatActive;

    //Victory / defeat screen (built in code)
    private CombatResultScreen _resultScreen;


    //Call when scene starts
    private void Start()
    {
        _resultScreen = CombatResultScreen.Create();
        CombatInfoHUD.Create();

        StartCombat();
    }//end Start


    public void StartCombat() 
    {
        //Get the player and enemys
        _player = FindAnyObjectByType<Player>();
        if (_player == null)
        {
            Debug.LogError("Player could not be found");
            return;
        }
        _player.ResetBlock();

        GameObject enemyObject = Instantiate(_enemyPrefab);

        _enemy = enemyObject.GetComponentInChildren<Enemy>();

       //_enemy = FindAnyObjectByType<Enemy>();

        if (_enemy == null)
        {
            Debug.LogError("enemy could not be found");
            return;
        }

        //The last node on the map is the boss, which gets boosted stats
        _enemy.MakeEnemy(IsBossEncounter());

        //Reset combat trackers (turn number and combat active boolean)
        turnNumber = 1;
        _isCombatActive = true;

        Debug.Log("is combat active: " + _isCombatActive);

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

        //Beating the boss finishes the run, otherwise go back to the map
        if (RunState.RunCompleted == true)
        {
            Debug.Log("Run complete!");
            _resultScreen.ShowRunVictory(turnNumber);
        }//end if
        else
        {
            _resultScreen.ShowEnemyDefeated(turnNumber);
        }//end else
    }

    //Called when the player dies
    public void LoseCombat()
    {
        if (_isCombatActive == false)
        {
            return;
        }//end if

        _isCombatActive = false;
        Debug.Log("Player lost");
        _resultScreen.ShowDefeat(turnNumber);
    }//end LoseCombat

    //Checks if the map node we entered is the boss node
    private bool IsBossEncounter()
    {
        int index = RunState.CurrentNodeIndex;

        if (index < 0 || index >= RunState.Nodes.Count)
        {
            return false;
        }//end if

        return RunState.Nodes[index].encounterType == "Boss";
    }//end IsBossEncounter

    public void StartPlayerTurn() 
    {
        
        if(_isCombatActive == false ||  _player == null)
        {
            return;
        }//end if

        _player.RestoreEnergy();

        //Each turn gets a new expression (new operators)
        ExpressionManager expressionManager = FindAnyObjectByType<ExpressionManager>();
        if (expressionManager != null)
        {
            expressionManager.RandomizeExpressions();
        }//end if

        Debug.Log("Player Turn: " + turnNumber);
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
            LoseCombat();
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
            LoseCombat();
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