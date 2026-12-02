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
using TMPro;

public class MathExpression : MonoBehaviour
{
    //The operators an expression can use
    public enum Operator
    {
        Add,
        Subtract,
        Multiply
    }

    private int[] operands = new int[3]; // Array to hold operand values
    [SerializeField] private Transform[] operandSlots; // TMP slots for operands
    [SerializeField] private Transform resultSlot; // TMP slot for the result

    //The two operators in "a ? b ? c". Defaults to the original a + b x c
    [SerializeField] private Operator[] operators = { Operator.Add, Operator.Multiply };
    [SerializeField] private TMP_Text[] operatorLabels; // Text that shows each operator (optional)

    void Start()
    {
        ResetOperands();
        UpdateOperatorLabels();
    }

    /// <summary>
    /// Picks two random operators. Called at the start of each player turn.
    /// </summary>
    public void RandomizeOperators()
    {
        for (int i = 0; i < operators.Length; i++)
        {
            operators[i] = (Operator)Random.Range(0, System.Enum.GetValues(typeof(Operator)).Length);
        }//end for

        UpdateOperatorLabels();
        Debug.Log("New expression: a " + OperatorSymbol(operators[0]) + " b " + OperatorSymbol(operators[1]) + " c");
    }//end RandomizeOperators

    //Shows the current operators in the UI
    private void UpdateOperatorLabels()
    {
        if (operatorLabels == null)
        {
            return;
        }//end if

        for (int i = 0; i < operatorLabels.Length && i < operators.Length; i++)
        {
            if (operatorLabels[i] != null)
            {
                operatorLabels[i].text = OperatorSymbol(operators[i]);
            }//end if
        }//end for
    }//end UpdateOperatorLabels

    public static string OperatorSymbol(Operator op)
    {
        switch (op)
        {
            case Operator.Add: return "+";
            case Operator.Subtract: return "-";
            case Operator.Multiply: return "x";
            default: return "?";
        }//end switch
    }//end OperatorSymbol

    private static int Apply(int left, Operator op, int right)
    {
        switch (op)
        {
            case Operator.Add: return left + right;
            case Operator.Subtract: return left - right;
            case Operator.Multiply: return left * right;
            default: return left;
        }//end switch
    }//end Apply

    void Update()
    {
        UpdateResult(Calculate());
    }

    /// <summary>
    /// Sets the value of an operand and updates its corresponding TMP component.
    /// </summary>
    /// <param name="index">The index of the operand (0, 1, or 2).</param>
    /// <param name="value">The value to set for the operand.</param>
    public void SetOperandValue(int index, int value)
    {
        if (index < 0 || index >= operands.Length)
        {
            Debug.LogError($"Invalid operand index: {index}. Must be 0, 1, or 2.");
            return;
        }

        operands[index] = value;
        UpdateOperandTMP(index, value);
        Debug.Log($"Operand {index} set to {value} in MathExpression.");
    }



    /// <summary>
    /// Updates the TextMeshPro component for a specific operand slot.
    /// </summary>
    /// <param name="index">The index of the operand slot.</param>
    /// <param name="value">The value to display in the TMP component.</param>
    private void UpdateOperandTMP(int index, int value)
    {
        if (index < 0 || index >= operandSlots.Length)
        {
            Debug.LogError($"Invalid operand index: {index}. Cannot update TMP.");
            return;
        }

        TextMeshProUGUI tmp = operandSlots[index].GetComponent<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.text = value.ToString();
        }
        else
        {
            Debug.LogError($"No TextMeshPro component found in operand slot {index}.");
        }
    }

    /// <summary>
    /// Resets all operands to zero and updates their corresponding TMP components.
    /// </summary>
    public void ResetOperands()
    {
        for (int i = 0; i < operands.Length; i++)
        {
            operands[i] = 0;
            UpdateOperandTMP(i, 0);
        }
        Debug.Log("Operands reset in MathExpression.");

        UpdateResult(0);
    }

    /// <summary>
    /// Calculates the result of the expression and updates the result TMP component.
    /// </summary>
    public void CastExpression()
    {
        int result = Calculate();
        UpdateResult(result);
        Debug.Log($"Expression cast with result: {result}");
    }

    /// <summary>
    /// Performs the calculation for the expression.
    /// </summary>
    /// <returns>The calculated result.</returns>
    /// <summary>
    /// Calculates "a op1 b op2 c" using normal order of operations
    /// (multiplication happens before addition/subtraction).
    /// </summary>
    public int Calculate()
    {
        //If the second operator binds tighter than the first, do b op2 c first: a op1 (b op2 c)
        if (operators[1] == Operator.Multiply && operators[0] != Operator.Multiply)
        {
            return Apply(operands[0], operators[0], Apply(operands[1], operators[1], operands[2]));
        }//end if

        //Otherwise work left to right: (a op1 b) op2 c
        return Apply(Apply(operands[0], operators[0], operands[1]), operators[1], operands[2]);
    }

    /// <summary>
    /// Updates the TextMeshPro component for the result slot.
    /// </summary>
    /// <param name="result">The result to display in the TMP component.</param>
    private void UpdateResult(int result)
    {
        
        TextMeshProUGUI tmp = resultSlot.GetComponent<TextMeshProUGUI>();
        if (tmp != null)
        {
            tmp.text = result.ToString();
        }
        else
        {
            Debug.LogError("Result slot does not have a TextMeshPro component.");
        }
    }
}
