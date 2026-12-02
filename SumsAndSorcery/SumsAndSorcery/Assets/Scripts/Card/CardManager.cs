/**********************************************************************
 * Author/Editor:  Tre Hamilton (CS)                                                                                                              
 * Creation Date:  December 1, 2026
 * Last Modified:  December 1, 2026
 * Project:        Sums & Sorcery
 * Filename:       CardManager.cs
 * Purpose:        Manages the card UI, interactions, and integration 
 *                 with expressions. 
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/

using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic; // For List and Queue

public class CardManager : MonoBehaviour
{
    [SerializeField] private Transform canvasTransform; // Parent for the cards
    [SerializeField] private GameObject cardUIPrefab; // The card UI prefab
    [SerializeField] private Deck deck; //The deck
    //[SerializeField] private Card[] cards; // Array of Scriptable Objects representing cards
    [SerializeField] private ExpressionManager expressionManager; // Reference to the ExpressionManager

    //private Queue<Card> cardDeck; // Queue to manage the deck of cards
    private List<GameObject> activeCards; // List to track active card UI elements
    private Card selectedCard; // Currently selected card


    private Card[] cardsInExpression = new Card[3];//Cards in the expression

    private GameObject[] cardsInExpressionUI = new GameObject[3]; //the UI of the cards in the expression

    /// <summary>
    /// Initializes the card UI and positions the first 7 cards on the canvas.
    /// </summary>
    private void Start()
    {
        //cardDeck = new Queue<Card>(cards); // Initialize the deck with all cards
        activeCards = new List<GameObject>();

        // Draw the first 7 cards
        for (int i = 0; i < 7; i++)
        {
            DrawCard();
        }
    }

    void Update()
    {
        //handle UI updates for cards inside the canvas
        UpdateCardPositions();
    }

    /// <summary>
    /// Draws a card from the deck and adds it to the canvas.
    /// </summary>
    public void DrawCard()
    {
        Card card = deck.DrawCard();

        if (card == null)
        {
            return;
        }//end if

        /*if (cardDeck.Count <= 0)
        {
            Debug.LogWarning("No more cards to draw!");
            return;
        }

        // Dequeue the next card from the deck
        Card card = cardDeck.Dequeue();*/

        // Instantiate the card UI and get its RectTransform
        GameObject cardUI = Instantiate(cardUIPrefab, canvasTransform);
        RectTransform cardRect = cardUI.GetComponent<RectTransform>();

        if (cardRect == null)
        {
            Debug.LogError("Card prefab does not have a RectTransform component!");
            Destroy(cardUI); // Clean up the instantiated object
            return;
        }

        // Position the card dynamically based on the number of active cards
        PositionCard(cardRect);

        // Set up the card UI component
        if (!SetupCardUI(cardUI, card))
        {
            Destroy(cardUI); // Clean up the instantiated object if setup fails
            return;
        }

        // Add click listener and track the card
        AddClickListener(cardUI, card);
        activeCards.Add(cardUI);
    }//end DrawCard

    /// <summary>
    /// Positions a card dynamically based on the number of active cards.
    /// </summary>
    /// <param name="cardRect">The RectTransform of the card.</param>
    private void PositionCard(RectTransform cardRect)
    {
        float spacing = 150; // Adjust spacing as needed
        float startX = -(activeCards.Count * spacing) / 2;
        cardRect.localPosition = new Vector3(startX + (activeCards.Count * spacing), 0, 0);
    }

    /// <summary>
    /// Sets up the CardUI component for the card.
    /// </summary>
    /// <param name="cardUI">The card UI GameObject.</param>
    /// <param name="card">The card data to associate with the UI.</param>
    /// <returns>True if setup was successful, false otherwise.</returns>
    private bool SetupCardUI(GameObject cardUI, Card card)
    {
        CardUI cardUIComponent = cardUI.GetComponent<CardUI>();
        if (cardUIComponent != null)
        {
            cardUIComponent.Setup(card);
            return true;
        }

        Debug.LogError("Card prefab does not have a CardUI component!");
        return false;
    }

    private void UpdateCardPositions()
    {
        RectTransform canvasRect = canvasTransform.GetComponent<RectTransform>();
        if (canvasRect == null)
        {
            Debug.LogError("Canvas does not have a RectTransform component!");
            return;
        }

        float canvasWidth = canvasRect.rect.width - 200; // Get the width of the canvas
        float cardWidth = 200f; // Approximate width of a card (adjust as needed)
        float maxSpacing = 500f; // Maximum spacing between cards
        float spacing = Mathf.Min(maxSpacing, canvasWidth / Mathf.Max(1, activeCards.Count)); // Dynamically calculate spacing

        float startX = -(activeCards.Count - 1) * spacing / 2; // Center the cards within the canvas

        for (int i = 0; i < activeCards.Count; i++)
        {
            RectTransform cardRect = activeCards[i].GetComponent<RectTransform>();
            if (cardRect != null)
            {
                // Calculate the new position for each card
                float targetX = startX + (i * spacing);
                cardRect.localPosition = new Vector3(targetX, 0, 0);
            }
            else
            {
                Debug.LogError($"Active card at index {i} does not have a RectTransform component!");
            }
        }
    }

    /// <summary>
    /// Adds a click listener to a card UI element.
    /// </summary>
    /// <param name="cardUI">The card UI GameObject.</param>
    /// <param name="card">The card associated with the UI.</param>
    private void AddClickListener(GameObject cardUI, Card card)
    {
        EventTrigger trigger = cardUI.AddComponent<EventTrigger>();
        EventTrigger.Entry entry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerClick
        };
        entry.callback.AddListener((data) => OnCardClicked(card));
        trigger.triggers.Add(entry);
    }

    /// <summary>
    /// Handles the event when a card is clicked.
    /// </summary>
    /// <param name="card">The clicked card.</param>
    private void OnCardClicked(Card card)
    {
        selectedCard = card;
        Debug.Log($"Card {card.cardName} selected.");
    }

    /// <summary>
    /// Handles the event when an expression slot is clicked.
    /// </summary>
    /// <param name="slotIndex">The index of the clicked expression slot.</param>
    public void OnExpressionSlotClicked(int slotIndex)
    {
        if (selectedCard != null)
        {
            AddCardToExpression(selectedCard, slotIndex);
            //selectedCard = null; // Clear the selection after adding
        }
        else
        {
            Debug.LogWarning("No card selected to add to expression.");
        }
    }

    /// <summary>
    /// Adds a card to the specified expression slot.
    /// </summary>
    /// <param name="card">The card to add.</param>
    /// <param name="slotIndex">The index of the expression slot.</param>
    private void AddCardToExpression(Card card, int slotIndex)
    {
        //If its an invalid slot, the stop
        if(slotIndex < 0 || slotIndex >= cardsInExpression.Length)
        {
            return;
        }//end if

        //Check if that slot is already full
        if (cardsInExpression[slotIndex] != null)
        {
            Debug.Log("spot was already occupied at: " + slotIndex);
            return;
        }//end if

        //Make the UI for the card, then check its not null
        GameObject UICard = FindCardUI(card);

        if (UICard == null)
        {
            Debug.Log("couldnt find the card UI");
            return;
        }//end if

        //Assign the card to the expression in logic and UI
        cardsInExpression[slotIndex] = card;
        cardsInExpressionUI[slotIndex] = UICard;

        //move the UI card to the expression slot
        Vector3 slotSpot = IndexToExpressionTransform(slotIndex);
        UICard.GetComponent<RectTransform>().localPosition = slotSpot;

        //remove it from the hand
        activeCards.Remove(UICard);

        //update the expression
        expressionManager.SetOperandValues(slotIndex, card.damageMax);

        //clear the selected card
        selectedCard = null;

        Debug.Log(card.cardName + " placed in expression slot " + slotIndex);

        //OLD ADDCARDTOEXPRESSION
        /*Vector3 slotPosition = IndexToExpressionTransform(slotIndex);
        GameObject cardUI = FindCardUI(card);

        cardUI.GetComponent<RectTransform>().localPosition = slotPosition;
        activeCards.Remove(cardUI);
        //Debug.Log($"Added card {card.cardName} to expression slot {slotIndex} at position {slotPosition}.");
        expressionManager.SetOperandValues(slotIndex, card.damageMax); // Update the operand value */
    }//end AddCardToExpression

    /// <summary>
    /// Finds the UI GameObject associated with a specific card.
    /// </summary>
    /// <param name="card">The card to find the UI for.</param>
    /// <returns>The GameObject of the card UI, or null if not found.</returns>
    private GameObject FindCardUI(Card card)
    {
        foreach (Transform child in canvasTransform)
        {
            CardUI cardUI = child.GetComponent<CardUI>();
            if (cardUI != null && cardUI.Card == card)
            {
                return child.gameObject;
            }
        }
        return null;
    }

    /// <summary>
    /// Converts an expression slot index to its corresponding position on the canvas.
    /// </summary>
    /// <param name="slotIndex">The index of the expression slot.</param>
    /// <returns>The position of the expression slot.</returns>
    private Vector3 IndexToExpressionTransform(int slotIndex)
    {
        switch (slotIndex)
        {
            case 0:
                Debug.Log("Expression slot 0 clicked.");
                return new Vector3(-770, 1939, 0);
            case 1:
                Debug.Log("Expression slot 1 clicked.");
                return new Vector3(-251, 1939, 0);
            case 2:
                Debug.Log("Expression slot 2 clicked.");
                return new Vector3(281, 1939, 0);
            default:
                Debug.LogError("Invalid expression slot index.");
                return Vector3.zero;
        }
    }

    //fully clears the expression
    public void ClearExpression()
    {
        //loop through the full expression slots
        for (int i = 0; i < cardsInExpression.Length; i++)
        {
            //if its empty dont bother
            if(cardsInExpression[i] == null)
            {
                continue;
            }//end if

            //Move it to the discard pile
            deck.DiscardCard(cardsInExpression[i]);

            //get rid of the cards UI
            Destroy(cardsInExpressionUI[i]);

            //Clear the cardsInExpression variables
            cardsInExpression[i] = null;
            cardsInExpressionUI[i] = null;
        }//end foreach

        expressionManager.ResetOperands();
    }//end ClearExpression
}

/**********************************************************************
 *
 * MODIFICATION HISTORY
 *
 **********************************************************************/
/**********************************************************************
 * Author:     Tre Hamilton                                                   
 * Date:       November 17, 2026
 * Update:     Created class with basic structure from Class diagram
 *             Tested and debugged basic functionality
 * Time Spent: 6 hours
 *
 **********************************************************************/