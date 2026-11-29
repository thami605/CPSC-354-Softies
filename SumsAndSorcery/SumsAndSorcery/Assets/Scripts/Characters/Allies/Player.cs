using UnityEngine;

public class Player : CharacterBase
{
    private int _currentEnergy;
    private int _maxEnergy;
    private int _currentGold;
    private Deck deck;
    //private Hand hand;


    public void MakePlayer()
    {
        MakeCharacter(60);

        _maxEnergy = 10;
        _currentEnergy = 10;

        _currentGold = 0;
    }//end MakePlayer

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

    }//end RestoreEnergy

    public void GainGold(int amount)
    {

    }//end GainGold

    public bool SpendGold(int amount)
    {
        return true;//temp return
    }//end SpendGold

    public void AddCard() //needs card Card in param
    {

    }//end AddCard
}

/**********************************************************************/
/*
/* MODIFICATION HISTORY
/*
/**********************************************************************/
/* Author:     Tre Hamilton                                                   
/* Date:       November 17, 2026
/* Update:     Created class with basic structure from Class diagram
/* Time Spent: 10 minutes
/*
/**********************************************************************/