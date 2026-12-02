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
using UnityEngine.EventSystems;

public class CardManager : MonoBehaviour
{
    [SerializeField] private Transform canvasTransform; // Parent for the cards
    [SerializeField] private GameObject cardUIPrefab; // The card UI prefab
    [SerializeField] private Card[] cards; // Array of Scriptable Objects
    [SerializeField] private ExpressionManager expressionManager; // Reference to the ExpressionManager
    private Card selectedCard;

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

        //Will be replaced when drawCard function is implemented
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
            
            CardUI cardUIComponent = cardUI.GetComponent<CardUI>();
            if (cardUIComponent != null)
            {
                cardUIComponent.Setup(card); 
            }
            else
            {
                Debug.LogError("Card prefab does not have a CardUI component!");
            }
            AddClickListener(cardUI, card); // Add click listener to the card UI

            startPosition.x += spacing; // Move to the next position
        }
    }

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

    private void OnCardClicked(Card card)
    {
        selectedCard = card; // Set the selected card
        Debug.Log($"Card {card.cardName} selected.");
    }

    public void OnExpressionSlotClicked(int slotIndex)
    {
        if (selectedCard != null)
        {
            AddCardToExpression(selectedCard, slotIndex);
            selectedCard = null; // Clear the selection after adding
        }
        else
        {
            Debug.LogWarning("No card selected to add to expression.");
        }
    }

    private void AddCardToExpression(Card card, int slotIndex)
    {
        Vector3 slotPosition = IndexToExpressionTransform(slotIndex);
        GameObject cardUI = FindCardUI(card);
        
        if (cardUI != null)
        {
            cardUI.GetComponent<RectTransform>().localPosition = slotPosition;
            Debug.Log($"Added card {card.cardName} to expression slot {slotIndex} at position {slotPosition}.");
        }
        else
        {
            Debug.LogError($"Could not find UI for card {card.cardName}.");
        }

        if (expressionManager != null)
        {
            expressionManager.SetOperandValues(slotIndex, card.damageMax); // Update the operand value
        }
        else
        {
            Debug.LogError("ExpressionManager reference is not set in CardManager!");
        }
    }

    private Vector3 IndexToExpressionTransform(int slotIndex)
    {
        switch (slotIndex)
        {
            case 0:
                Debug.Log("Expression slot 0 clicked.");
                return new Vector3(-770, 1939, 0);
                break;
            case 1:
                Debug.Log("Expression slot 1 clicked.");
                return new Vector3(-251, 1939, 0);
                break;
            case 2:
                Debug.Log("Expression slot 2 clicked.");
                return new Vector3(281, 1939, 0);
                break;
            default:
                Debug.LogError("Invalid expression slot index.");
                return Vector3.zero;
                break;
        }
    }

    private GameObject FindCardUI(Card card)
    {
        foreach (Transform child in canvasTransform)
        {
            CardUI cardUI = child.GetComponent<CardUI>();
            if (cardUI != null && cardUI.Card == card) // Assuming CardUI has a reference to the Card
            {
                return child.gameObject;
            }
        }
        return null;
    }
}