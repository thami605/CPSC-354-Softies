/**********************************************************************
 * Author/Editor:  Tre Hamilton (CS), Noah Stern (IT & GD)                                                                                                              
 * Creation Date:  November 17, 2026
 * Last Modified:  November 29, 2026
 * Project:        Sums & Sorcery
 * Filename:       Player.cs
 * Purpose:        Holds and updates the Player's stats
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using UnityEngine;

public class Player : CharacterBase
{
    private int _currentEnergy;
    private int _maxEnergy;
    private int _currentGold;
    private Deck deck;
    //private Hand hand;


    //publicly accessible variants of variables
    public int currentEnergy => _currentEnergy;
    public int maxEnergy => _maxEnergy;
    public int currentGold => _currentGold;



    // HELLO HELLO THE PLAYERPREFAB IS GOING TO NEED TO BE UPDATED WHEN CARD LOGIC IS IMPLEMENTED
    //...probably
    public void MakePlayer()
    {
        MakeCharacter(60);

        _maxEnergy = 10;
        _currentEnergy = 10;

        _currentGold = 0;

        InitializeDeck();
    }//end MakePlayer

    private void InitializeDeck()
    {
        deck = new Deck();
        for (int i = 0; i < 7; i++)
        {
            // Add cards to the deck here
            // Example: deck.AddCard(new Card("CardName", cost, effect));
        }
        
    }
    public void PlayCard()//needs card Card in params
    {

    }//end PlayCard

    public bool DrawCard()
    {
        return true; //temp return
    }//end DrawCard

    public bool PurchaseDar()
    {
        return true;//temp return
    }//end PurchaseDar

    public void RestoreEnergy()
    {
        _currentEnergy = _maxEnergy;
    }//end RestoreEnergy

    public bool SpendEnergy(int amount)
    {
        if (amount <= 0 || amount > _currentEnergy)
        {
            return false;
        }//end if

        _currentEnergy -= amount;
        return true;
    }//end SpendEnergy

    public void GainGold(int amount)
    {
        if (amount > 0)
        {
            _currentGold += amount;
        }//end if
    }//end GainGold

    public bool SpendGold(int amount)
    {
        if (amount <= 0 || amount > _currentGold)
        {
            return false;
        }//end if
        _currentGold -= amount;
        return true;
    }//end SpendGold

    public void AddCard() //needs card Card in param
    {

    }//end AddCard
}//end Player

/**********************************************************************
 *
 * MODIFICATION HISTORY
 *
 **********************************************************************/
/**********************************************************************
 * Author:     Tre Hamilton, Noah Stern                                                   
 * Date:       November 29, 2026
 * Update:     Implemented each function to create a prefab
 * Time Spent: 30 minutes
 *
 **********************************************************************/
 /**********************************************************************
 * Author:     Tre Hamilton
 * Date:       December 1, 2026
 * Update:     Added card initialization and deck creation to player 
 *             prefab
 * Time Spent: 30 minutes
 *
 **********************************************************************/