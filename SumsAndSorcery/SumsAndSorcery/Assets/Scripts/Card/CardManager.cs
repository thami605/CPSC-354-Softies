/**********************************************************************
 * Author/Editor:  Tre Hamilton (CS)                                                                                                              
 * Creation Date:  December 1, 2026
 * Last Modified:  December 1, 2026
 * Project:        Sums & Sorcery
 * Filename:       CardManager.cs
 * Purpose:        
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using UnityEngine;

public class CardManager : MonoBehaviour
{
    [SerializeField] private Transform canvasTransform; // Parent for the cards
    [SerializeField] private GameObject cardUIPrefab; // The card UI prefab
    [SerializeField] private Card[] cards; // Array of Scriptable Objects
    [SerializeField] private ExpressionManager expressionManager; // Reference to the ExpressionManager

    private void Start()
    {
        RectTransform canvasRect = canvasTransform.GetComponent<RectTransform>(); // Get the RectTransform of the canvas
        if (canvasRect == null)
        {
            Debug.LogError("CanvasTransform does not have a RectTransform component!");
            return;
        }

        float canvasWidth = canvasRect.rect.width - 50; // Get the width of the canvas
        float cardWidth = 4 * cardUIPrefab.GetComponent<RectTransform>().rect.width; // Get the width of the card prefab
        float spacing = Mathf.Min((canvasWidth - cardWidth) / (cards.Length - 1), 500); // Calculate spacing, max 300

        Vector3 startPosition = new Vector3(-(canvasWidth / 2) + (cardWidth / 2), 0, 0); // Start at the left edge of the canvas

        foreach (Card card in cards)
        {
            GameObject cardUI = Instantiate(cardUIPrefab, canvasTransform); // Instantiate as a child of the canvas
            RectTransform cardRect = cardUI.GetComponent<RectTransform>();

            if (cardRect != null)
            {
                cardRect.localPosition = startPosition; // Use localPosition to position within the canvas
                //Debug.Log($"Instantiating card: {card.cardName} at local position {startPosition}");
            }
            else
            {
                Debug.LogError("Card prefab does not have a RectTransform component!");
            }

            cardUI.GetComponent<CardUI>().Setup(card);
            //Debug.Log($"Card {card.cardName} setup complete.");

            startPosition.x += spacing; // Move to the next position
        }
    }

    private void AddCardToExpression(Card card)
    {
        if (expressionManager != null)
        {
            expressionManager.AddCard(card);
            Debug.Log($"Added card {card.cardName} to expression.");
        }
        else
        {
            Debug.LogError("ExpressionManager reference is not set in CardManager!");
        }
    }
}