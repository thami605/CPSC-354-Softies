/**********************************************************************
 * Author/Editor:  Tre Hamilton (CS)                                                                                                              
 * Creation Date:  November 17, 2026
 * Last Modified:  November 17, 2026
 * Project:        Sums & Sorcery
 * Filename:       CharacterBase.cs
 * Purpose:        
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Card", menuName = "Card")]
public class Card : ScriptableObject
{
    public string cardName;
    public string description;
    public List<CardType> cardType;
    public int cost;
    public int health;
    public int damageMax;
    public Sprite cardSprite;

    public enum CardType
    {
        numerical,
        power
    }

    // Initialization method
    public void Initialize(string name, string desc, List<CardType> types, int cost, int health, int damageMax, Sprite sprite)
    {
        this.cardName = name;
        this.description = desc;
        this.cardType = types;
        this.cost = cost;
        this.health = health;
        this.damageMax = damageMax;
        this.cardSprite = sprite;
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