/**********************************************************************
 * Author/Editor:  Tre Hamilton (CS)                                                                                                              
 * Creation Date:  December 1, 2026
 * Last Modified:  December 1, 2026
 * Project:        Sums & Sorcery
 * Filename:       CardUI.cs
 * Purpose:        The CardUI class is responsible for managing the 
 *                 visual representation of a card in the game. It 
 *                 handles the setup of the card's image based on the 
 *                 associated Card ScriptableObject.
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardUI : MonoBehaviour
{
    [SerializeField] private Image cardImage;
    public Card Card { get; private set; } // Reference to the associated Card)

    public void Setup(Card card)
    {
        Card = card;
        Debug.Log($"Setting up card: {card.cardName}");
        if (cardImage != null)
        {
            cardImage.sprite = card.cardSprite;
        }
        else
        {
            Debug.LogError("Card image is not assigned in the inspector.");
        }
    }
}

/**********************************************************************
 *
 * MODIFICATION HISTORY
 *
 **********************************************************************/
/**********************************************************************
 * Author:     Tre Hamilton                                                   
 * Date:       December 1, 2026
 * Update:     Created class with basic structure from Class diagram
 * Time Spent: 10 minutes
 *
 **********************************************************************/