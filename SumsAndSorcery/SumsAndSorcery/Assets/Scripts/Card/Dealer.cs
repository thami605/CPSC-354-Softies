/**********************************************************************
 * Author/Editor:  Tre Hamilton (CS)                                                                                                              
 * Creation Date:  December 5, 2026
 * Last Modified:  December 5, 2026
 * Project:        Sums & Sorcery
 * Filename:       Dealer.cs
 * Purpose:        
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using UnityEngine;
using System.Collections;
using System.IO;

public class Dealer : MonoBehaviour
{
    private const float CardStackDelay = .01f;
    
    // Counter which keeps track current dealing movements in progress.
	public int DealInProgress { get; set; }
    
}
