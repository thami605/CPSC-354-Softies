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
        if( _player == null || _combatManager == null || _cardManager == null)
        {
            return;
        }//end if

        //Don't let the player act once the fight is over (or during the enemy's turn)
        if (_combatManager.isCombatActive == false)
        {
            return;
        }//end if

        //Need at least one card in the expression to cast
        if (_cardManager.HasCardsInExpression() == false)
        {
            Debug.Log("Place a card in the expression before casting!");
            return;
        }//end if

        //The cast costs the total energy cost of every card in the expression
        int cost = _cardManager.GetExpressionCost();

        if (cost > _player.currentEnergy)
        {
            Debug.Log("Not enough energy to cast! Cost: " + cost + ", Energy: " + _player.currentEnergy);
            return;
        }//end if

        //Subtraction can make the result 0 or negative, which would do nothing, so don't waste the energy
        if (_expressionManager.Calculate() <= 0)
        {
            Debug.Log("The expression's result is 0 or less, so casting it would do nothing!");
            return;
        }//end if

        //SpendEnergy rejects 0, so only spend when the cast actually costs something
        if (cost > 0 && _player.SpendEnergy(cost) == false)
        {
            return;
        }//end if

        int total = _expressionManager.Calculate();

        //Clear the expression BEFORE resolving, since killing the enemy can end the combat
        _cardManager.ClearExpression();

        if(_isBlocking == true)
        {
            _combatManager.ExecuteDefend(_player, total);
        }//end if
        else
        {
            _combatManager.ExecuteAttack(_player, _enemy, total);
        }//end else

        UpdateBlock();
        UpdateEnergy();
    }//end Cast

    //Drawing is free, but the hand has a max size
    public void DrawCard()
    {
        if (_cardManager == null || _combatManager == null || _combatManager.isCombatActive == false)
        {
            return;
        }//end if

        _cardManager.DrawCard();
    }//end DrawCard

}//end CombatUI
