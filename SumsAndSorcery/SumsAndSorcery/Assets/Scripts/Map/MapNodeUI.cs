/**********************************************************************
 * Author/Editor:  Noah Stern (IT & GD)                                                                                                              
 * Creation Date:  November 17, 2026
 * Last Modified:  November 29, 2026
 * Project:        Sums & Sorcery
 * Filename:       MapNodeUI.cs
 * Purpose:        Handles MapNode logic, specifically its color and what it does on click
 * Modifications:  Listed at the bottom of the file. 
 **********************************************************************/
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MapNodeUI : MonoBehaviour
{
    //Fields for the button object, the text, and the image for the node (eventually need to make prefabs for the other types)
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _nodeText;
    [SerializeField] private Image _nodeImage;

    //Fields for the colors of the node, avaiable if it can be clicked, locked if it cant be, and completed if its been done
    [SerializeField] private Color _availableColor = Color.white;
    [SerializeField] private Color _lockedColor = Color.gray;
    [SerializeField] private Color _completedColor = Color.green;

    //stores which node this one is
    private int nodeIndex;

    //sets up the appearance/color of the node when its clicked
    public void Setup(int index, bool available, bool completed, Action<int> onSelected, string encounterType = "Combat")
    {
        nodeIndex = index;

        //clear old onClicks
        _button.onClick.RemoveAllListeners();

        //let the player click it node if its available
        _button.interactable = available;

        //set the color and text depending on its status
        if (completed == true)
        {
            _nodeText.text = "Completed";
            _nodeImage.color = _completedColor;
        }//end if
        else if (available == true)
        {
            _nodeText.text = encounterType;
            _nodeImage.color = _availableColor;
        }//end else if
        else
        {
            _nodeText.text = encounterType == "Boss" ? "Boss" : "Locked";
            _nodeImage.color = _lockedColor;
        }//end else if else

        //call the event when its clicked (combat for combat, event for event, etc)
        _button.onClick.AddListener(() =>{onSelected?.Invoke(nodeIndex);});
    }//end setup

}//end MapNodeUI
