/**********************************************************************
 * Author/Editor:  Sums & Sorcery Team
 * Creation Date:  December 2, 2026
 * Last Modified:  December 2, 2026
 * Project:        Sums & Sorcery
 * Filename:       CombatInfoHUD.cs
 * Purpose:        Small text readout for combat info that has no UI in
 *                 the scene yet: enemy health, enemy attack range, the
 *                 energy cost of the current expression and hand size.
 *                 Built in code so it does not need scene setup.
 * Modifications:  Listed at the bottom of the file.
 **********************************************************************/
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatInfoHUD : MonoBehaviour
{
    private TextMeshProUGUI _text;

    private Player _player;
    private Enemy _enemy;
    private CardManager _cardManager;

    //Creates the HUD object in the current scene
    public static CombatInfoHUD Create()
    {
        GameObject hudObject = new GameObject("CombatInfoHUD");
        return hudObject.AddComponent<CombatInfoHUD>();
    }//end Create

    private void Awake()
    {
        GameObject canvasObject = new GameObject("InfoCanvas", typeof(RectTransform));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        //Text box in the top right corner
        GameObject textObject = new GameObject("InfoText", typeof(RectTransform));
        textObject.transform.SetParent(canvasObject.transform, false);

        _text = textObject.AddComponent<TextMeshProUGUI>();
        _text.fontSize = 34;
        _text.color = Color.white;
        _text.alignment = TextAlignmentOptions.TopRight;
        _text.raycastTarget = false;
        _text.outlineWidth = 0.2f;
        _text.outlineColor = Color.black;

        RectTransform rect = _text.rectTransform;
        rect.anchorMin = new Vector2(1, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(-30, -30);
        rect.sizeDelta = new Vector2(700, 250);
    }//end Awake

    private void Update()
    {
        //Grab references lazily since the enemy is spawned at runtime
        if (_player == null) _player = FindAnyObjectByType<Player>();
        if (_enemy == null) _enemy = FindAnyObjectByType<Enemy>();
        if (_cardManager == null) _cardManager = FindAnyObjectByType<CardManager>();

        string info = "";

        if (_enemy != null)
        {
            info += (_enemy.isBoss ? "<color=#FF7070>BOSS</color> HP: " : "Enemy HP: ")
                  + _enemy.currentHealth + "/" + _enemy.maxHealth + "\n";
            info += "Enemy Attack: " + _enemy.minDamage + "-" + _enemy.maxDamage + "\n";
        }//end if

        if (_cardManager != null)
        {
            int cost = _cardManager.GetExpressionCost();
            bool canAfford = _player == null || cost <= _player.currentEnergy;
            info += "Cast Cost: " + (canAfford ? "" : "<color=#FF7070>") + cost + " Energy"
                  + (canAfford ? "" : "</color>") + "\n";
            info += "Hand: " + _cardManager.HandCount + "/" + _cardManager.MaxHandSize + "\n";
        }//end if

        _text.text = info;
    }//end Update
}//end CombatInfoHUD


/**********************************************************************
 *
 * MODIFICATION HISTORY
 *
 **********************************************************************/
/**********************************************************************
 * Date:       December 2, 2026
 * Update:     Created info HUD for the prototype
 *
 **********************************************************************/
