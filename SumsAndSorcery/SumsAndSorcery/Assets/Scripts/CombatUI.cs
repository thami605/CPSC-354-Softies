/**********************************************************************
 * Author/Editor:  Noah Stern (IT & GD)                                                                                                              
 * Creation Date:  November 29, 2026
 * Last Modified:  November 29, 2026
 * Project:        Sums & Sorcery
 * Filename:       CombatUI.cs
 * Purpose:        Used to update the Combat UI
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/

using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

public class CombatUI : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Image _healthFiller;
    [SerializeField] private TMP_Text _currHealthText;
    [SerializeField] private TMP_Text _currBlockText;
    [SerializeField] private TMP_Text _currEnergyText;

    [SerializeField] private TMP_Text _currTurnText;

    [SerializeField] private Button _attackButton;
    [SerializeField] private Button _blockButton;
    [SerializeField] private Button _castButton;

    private Player _player;
    private Enemy _enemy;
    private CombatManager _combatManager;
    private ExpressionManager _expressionManager;
    private CardManager _cardManager;

    private bool _isBlocking = false;

    private void Start()
    {
        Debug.Log("start was called");
        _player = FindAnyObjectByType<Player>();
        _enemy = FindAnyObjectByType<Enemy>();
        _combatManager = FindAnyObjectByType<CombatManager>();
        _expressionManager = FindAnyObjectByType<ExpressionManager>();
        _cardManager = FindAnyObjectByType<CardManager>();
    }
    private void Update()
    {
        if (_enemy == null)
        {
            _enemy = FindAnyObjectByType<Enemy>();
        }
        //Update the Health Bar
        UpdateHealth();

        //Update the Block
        UpdateBlock();

        //update the Energy
        UpdateEnergy();

        //Update the turn Counter
        UpdateTurn();
    }//end start

    public void UpdateHealth()
    {
        if (_player == null)
        {
            return;
        }//end if

        float healthPercentage = (float)_player.currentHealth / _player.maxHealth;

        _healthFiller.fillAmount = healthPercentage;

        _currHealthText.text = _player.currentHealth + "/" + _player.maxHealth;
    }//end UpdateHealth

    public void UpdateBlock()
    {
        if (_player == null)
        {
            return;
        }//end if

        _currBlockText.text = _player.block.ToString();
    }//end UpdateBlock

    public void UpdateEnergy()
    {
        if (_player == null)
        {
            return;
        }//end if

        _currEnergyText.text = _player.currentEnergy + "/" + _player.maxEnergy;
    }//end UpdateEnergy

    public void UpdateTurn()
    {
        if (_player == null)
        {
            return;
        }//end if

        _currTurnText.text = "Turn " + _combatManager.turnNumber;
    }//end UpdateTurn

    public void SetAttacking()
    {
        _isBlocking = false;
        Debug.Log("Attacking");
    }//end SetAttacking

    public void SetBlocking()
    {
        _isBlocking = true;
        Debug.Log("Defending");
    }//end SetBlocking

    public void Cast()
    {
        if( _player == null || _combatManager == null)
        {
            return;
        }//end if

        if (_player.currentEnergy <= 0)
        {
            Debug.Log("Player out of energy");
            return;
        }//end if

        int total = _expressionManager.Calculate();

        if(_isBlocking == true)
        {
            _combatManager.ExecuteDefend(_player, total); //only does 5 right now, needs to be updated to accept the sum
            UpdateBlock();
            _player.SpendEnergy(1);//COMBAT UI TESTING
            UpdateEnergy(); //same
        }//end if
        else
        {
            _combatManager.ExecuteAttack(_player, _enemy, total);
            _player.SpendEnergy(1); //COMBAT UI TESTING
            UpdateEnergy();//same
        }//end else

        _cardManager.ClearExpression();
    }//end Cast

    public void DrawCard()
    {
        //check if the player has energy
        if (_player.currentEnergy < 1)
        {
            Debug.Log("Not enough energy to draw a card!");
            return;
        }

        //spend an energy
        if (_player.SpendEnergy(1) == false)
        {
            return;
        }

        //draw the card
        _cardManager.DrawCard();
    }//end DrawCard

}//end CombatUI
