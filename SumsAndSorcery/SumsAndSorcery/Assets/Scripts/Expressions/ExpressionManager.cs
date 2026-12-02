/**********************************************************************
 * Author/Editor:  Tre Hamilton (CS)                                                                                                              
 * Creation Date:  November 17, 2026
 * Last Modified:  November 17, 2026
 * Project:        Sums & Sorcery
 * Filename:       ExpressionManager.cs
 * Purpose:        
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using UnityEngine;

public class ExpressionManager : MonoBehaviour
{
    private int[] operandValues = new int[3]; // Array to hold the operand values
    [SerializeField] private MathExpression[] mathExpressions; // Array of MathExpressions

    public void SetOperandValues(int index, int value)
    {
        if (index < 0 || index >= operandValues.Length)
        {
            Debug.LogError("Invalid operand index. Must be 0, 1, or 2.");
            return;
        }

        operandValues[index] = value;

        // Notify the MathExpression to update its TMP
        foreach (var mathExpression in mathExpressions)
        {
            mathExpression.SetOperandValue(index, value);
        }

        Debug.Log($"Operand {index} set to {value} in ExpressionManager.");
    }

    public int GetOperandValue(int index)
    {
        if (index < 0 || index >= operandValues.Length)
        {
            Debug.LogError("Invalid operand index. Must be 0, 1, or 2.");
            return 0;
        }

        return operandValues[index];
    }

    //Calculates the result using the expression's current operators,
    //so the damage always matches the result shown on screen
    public int Calculate()
    {
        if (mathExpressions != null && mathExpressions.Length > 0 && mathExpressions[0] != null)
        {
            return mathExpressions[0].Calculate();
        }//end if

        //Fallback if no MathExpression is assigned: the original a + b * c
        return operandValues[0] + operandValues[1] * operandValues[2];
    }//end Calculate

    //Gives every expression new random operators
    public void RandomizeExpressions()
    {
        foreach (MathExpression mathExpression in mathExpressions)
        {
            if (mathExpression != null)
            {
                mathExpression.RandomizeOperators();
            }//end if
        }//end foreach
    }//end RandomizeExpressions

    //My implementation may have made this uneccessary sorry
    /*public void AddCard(Card card)
    {
        Debug.Log($"Card {card.name} added.");
        // Additional logic for adding the card can be implemented here
    }*/
    

    //was private but i am working on this at 3:10am so now its public
    public void ResetOperands()
    {
        for (int i = 0; i < operandValues.Length; i++)
        {
            operandValues[i] = 0;
        }

        ResetAllExpressions();

        Debug.Log("Operands reset to 0.");
    }

    public void CastExpression()
    {
        // Logic to cast the expression can be implemented here
        Debug.Log("Expression cast.");

        ResetOperands(); // Reset operands after casting
    }

    

    public void ResetAllExpressions()
    {
        foreach (MathExpression mathExpression in mathExpressions)
        {
            mathExpression.ResetOperands();
        }
        Debug.Log("All MathExpressions reset.");
    }

    public void CastExpression(int expressionIndex)
    {
        if (expressionIndex < 0 || expressionIndex >= mathExpressions.Length)
        {
            Debug.LogError($"Invalid expression index: {expressionIndex}");
            return;
        }

        mathExpressions[expressionIndex].CastExpression();
    }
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
 * Time Spent: 10 minutes
 *
 **********************************************************************/
/**********************************************************************
 * Author:     Tre Hamilton                                                   
 * Date:       December 1, 2026
 * Update:     Created methods to set and get operand values
 * Time Spent: 20 minutes
 *
 **********************************************************************/