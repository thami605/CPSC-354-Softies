/**********************************************************************
 * Author/Editor:  Tre Hamilton (CS)                                                                                                              
 * Creation Date:  November 17, 2026
 * Last Modified:  November 17, 2026
 * Project:        Sums & Sorcery
 * Filename:       Deck.cs
 * Purpose:        
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using System.Collections.Generic;
using UnityEngine;

public class Deck : MonoBehaviour
{
    //Lists of cards to store information on cards in the deck (drawpile), the discard pile,
    // exhausted cards, and the cards in hand
    private List<Card> _drawPile = new List<Card>();
    private List<Card> _discardPile = new List<Card>();
    private List<Card> _exhaustPile = new List<Card>();
    private List<Card> _handPile = new List<Card>();


    //The deck the player starts with
    [SerializeField] private Card[] _startingDeck;

    //Initializes the starting deck
    private void Awake()
    {
        //Loop through each card and put it in the draw pile
        foreach(Card card in _startingDeck)
        {
            _drawPile.Add(card);
        }//end foreach

        //Shuffle the deck
        ShuffleDeck();
    }//end Awake


    //Shuffles the deck
    public void ShuffleDeck()
    {
        //Fisher-Yates shuffle. Starts at the LAST index (Count - 1). It used to start at Count,
        //which is out of range, so the very first swap threw an exception and the deck was never shuffled.
        for(int i = getDrawPileCount() - 1; i > 0; i--)
        {

            int random = Random.Range(0, i + 1);

            Card tempCard = _drawPile[i];
            _drawPile[i] = _drawPile[random];
            _drawPile[random] = tempCard;
        }//end for
         //eventually substitute this for an in place shuffle method, just a basic one for now
        Debug.Log("Deck shuffled!");
    }//end ShuffleDeck

    //Draws a card
    public Card DrawCard()
    {
        //If the draw pile is empty, shuffle the discard pile into the deck
        if(_drawPile.Count == 0)
        {
            _drawPile.AddRange(_discardPile);
            _discardPile.Clear();

            ShuffleDeck();
        }//end if

        //If there is still nothing to draw (every card is in hand/expression), stop
        if(_drawPile.Count == 0)
        {
            Debug.Log("No cards left to draw!");
            return null;
        }//end if

        //Get the drawn card and remove it from the draw pile
        Card cardDrawn = _drawPile[0];
        _drawPile.RemoveAt(0);

        //Add the card drawn to the hand and return it
        _handPile.Add(cardDrawn);
        return cardDrawn;
    }//end DrawCard

    //moves a card to discard pile
    public void DiscardCard(Card card)
    {
        //If there isnt a card or it fails, stop
        if(card == null || _handPile.Remove(card) == false)
        {
            return;
        }//end if

        //add it to the discard pile
        _discardPile.Add(card);
    }//end DiscardCard

    //exhausts a card (moves it to exhaust pile)
    public void ExhaustCard(Card card)
    {
        //If there isnt a card or it fails, stop
        if (card == null || _handPile.Remove(card) == false)
        {
            return;
        }//end if

        //add it to the exhaust pile
        _exhaustPile.Add(card);
    }//end ExhaustCard

    public void AddCardToDeck(Card card)
    {
        //if there is no card or its empty, stop
        if(card == null)
        {
            return;
        }//end if

        _drawPile.Add(card);
    }//end AddCardToDeck

    public void RemoveCardFromDeck(Card card)
    {
        //if there is no card or its empty, stop
        if (card == null)
        {
            return;
        }//end if

        //Remove the card from whichever pile has it
        _drawPile.Remove(card);
        _discardPile.Remove(card);
        _exhaustPile.Remove(card);
        _handPile.Remove(card);
    }//end RemoveCardFromDeck

    public int getDrawPileCount() { return _drawPile.Count; }
    public int getDiscardPileCount() { return _discardPile.Count; }
    public int getExhaustPileCount() { return _exhaustPile.Count; }
    public int getHandPileCount() { return _handPile.Count;  }
    public int getTotalDeckCount() { return _drawPile.Count + _discardPile.Count + _exhaustPile.Count + _handPile.Count;  }
}//end Deck


/**********************************************************************/
/*
/* MODIFICATION HISTORY
/*
/**********************************************************************/
/* Author:     Tre Hamilton, Noah Stern                                                   
/* Date:       December 2, 2026
/* Update:     Implemented Deck Logic
/* Time Spent: 30 minutes
/*
/**********************************************************************/