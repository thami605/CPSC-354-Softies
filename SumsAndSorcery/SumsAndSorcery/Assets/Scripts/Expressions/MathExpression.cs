/**********************************************************************
 * Author/Editor:  Tre Hamilton (CS)                                                                                                              
 * Creation Date:  December 1, 2026
 * Last Modified:  December 1, 2026
 * Project:        Sums & Sorcery
 * Filename:       MathExpression.cs
 * Purpose:        
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using UnityEngine;

public class MathExpression : MonoBehaviour
{
    private char operatorOne = '+'; // Default operator
    private char operatorTwo = '*'; // Default operator
    [SerializeField] private ExpressionManager expressionManager; // Reference to the ExpressionManager
    private int[] operands = new int[3]; // Array to hold the operands

    void Start()
    {
        // Initialize the expression or perform any setup if needed

    }

    private void SetOperand(int index, int value)
    {
        if (index < 0 || index >= operands.Length)
        {
            Debug.LogError("Invalid operand index. Must be 0, 1, or 2.");
            return;
        }

        operands[index] = value;
        Debug.Log($"Operand {index} set to {value}");
    }

    public int Calculate()
    {
        // Example calculation: (operand[0] operatorOne operand[1]) operatorTwo operand[2]
        int result = operands[0];

        // Apply the first operator
        result = ApplyOperator(result, operands[1], operatorOne);

        // Apply the second operator
        result = ApplyOperator(result, operands[2], operatorTwo);

        return result;
    }

    private int ApplyOperator(int left, int right, char op)
    {
        switch (op)
        {
            case '+': return left + right;
            case '-': return left - right;
            case '*': return left * right;
            case '/': return right != 0 ? left / right : 0; // Avoid division by zero
            default:
                Debug.LogError($"Unsupported operator: {op}");
                return 0;
        }
    }
}
