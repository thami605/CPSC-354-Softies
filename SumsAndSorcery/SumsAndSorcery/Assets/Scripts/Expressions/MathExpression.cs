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
    private int[] operands = new int[3]; // Array to hold operand values
    [SerializeField] private Transform[] operandSlots; // TMP slots for operands
    [SerializeField] private Transform resultSlot; // TMP slot for the result

    void Start()
    {
        ResetOperands();
    }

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
    private int Calculate()
    {
        int result = operands[1] * operands[2];
        result += operands[0];
        return result;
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
