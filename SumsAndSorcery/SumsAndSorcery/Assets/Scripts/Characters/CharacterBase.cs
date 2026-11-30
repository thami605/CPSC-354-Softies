/**********************************************************************
 * Author/Editor:  Tre Hamilton (CS), Noah Stern (IT & GD)                                                                                                              
 * Creation Date:  November 17, 2026
 * Last Modified:  November 29, 2026
 * Project:        Sums & Sorcery
 * Filename:       CharacterBase.cs
 * Purpose:        A layout of methods that every enemy and the player will be able to use
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using UnityEngine;

public class CharacterBase : MonoBehaviour
{
    public int maxHealth {  get; protected set; }
    public int currentHealth { get; protected set; }
    public int block { get; protected set; }


    public void MakeCharacter(int health)
    {
        maxHealth = health;
        currentHealth = health;
        block = 0;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0)
        {
            return;
        }//end if

        int leftoverDamage = amount - block;

        block = Mathf.Max(0, block - amount);

        if( leftoverDamage > 0)
        {
            currentHealth = Mathf.Max(0, currentHealth - leftoverDamage);
        }//end if
    }//end TakeDamage

    public void Heal(int amount)
    {
        if (amount <-0)
        {
            return;
        }//end if

        currentHealth = Mathf.Max(maxHealth, currentHealth + amount);
    }//end Heal

    public void Block(int amount) 
    {
        if (amount <= 0)
        {
            return;
        }//end if

        block += amount;
    }

    public void ResetBlock()
    {
        block = 0;
    }
    
    public bool IsAlive()
    {
        return currentHealth > 0;
    }
}//end CharacterBase

/**********************************************************************/
/*
/* MODIFICATION HISTORY
/*
/**********************************************************************/
/* Author:     Tre Hamilton, Noah Stern                                                   
/* Date:       November 29, 2026
/* Update:     Implemented each function to create a prefab
/* Time Spent: 20 minutes
/*
/**********************************************************************/