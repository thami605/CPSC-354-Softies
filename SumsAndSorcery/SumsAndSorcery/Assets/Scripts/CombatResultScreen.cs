/**********************************************************************
 * Author/Editor:  Sums & Sorcery Team
 * Creation Date:  December 2, 2026
 * Last Modified:  December 2, 2026
 * Project:        Sums & Sorcery
 * Filename:       CombatResultScreen.cs
 * Purpose:        Builds and shows the Victory / Defeat screens at the
 *                 end of a combat. The UI is created in code so it does
 *                 not need to be set up in the scene.
 * Modifications:  Listed at the bottom of the file.
 **********************************************************************/
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CombatResultScreen : MonoBehaviour
{
    private const string MAP_SCENE = "Map";
    private const string MAIN_MENU_SCENE = "MainMenu";

    private static readonly Color VictoryColor = new Color(1f, 0.85f, 0.3f);
    private static readonly Color DefeatColor = new Color(0.9f, 0.25f, 0.25f);

    private GameObject _root;

    //Creates the result screen object in the current scene
    public static CombatResultScreen Create()
    {
        GameObject screenObject = new GameObject("CombatResultScreen");
        return screenObject.AddComponent<CombatResultScreen>();
    }//end Create

    //Shown after beating a normal enemy
    public void ShowEnemyDefeated(int turns)
    {
        Build("Enemy Defeated!", "Won in " + turns + " turn" + (turns == 1 ? "" : "s"), VictoryColor,
              "Continue", GoToMap);
    }//end ShowEnemyDefeated

    //Shown after beating the boss (the run is over)
    public void ShowRunVictory(int turns)
    {
        Build("VICTORY!", "You defeated the boss in " + turns + " turn" + (turns == 1 ? "" : "s") + "!", VictoryColor,
              "Main Menu", GoToMainMenu);
    }//end ShowRunVictory

    //Shown when the player dies
    public void ShowDefeat(int turns)
    {
        Build("DEFEAT", "You were defeated on turn " + turns + ".", DefeatColor,
              "Main Menu", GoToMainMenu);
    }//end ShowDefeat

    //Builds the overlay: dark background, title, subtitle and one button
    private void Build(string title, string subtitle, Color titleColor, string buttonText, UnityEngine.Events.UnityAction onClick)
    {
        //Only ever show one result
        if (_root != null)
        {
            return;
        }//end if

        //Canvas drawn on top of everything else
        _root = new GameObject("ResultCanvas", typeof(RectTransform));
        _root.transform.SetParent(transform, false);

        Canvas canvas = _root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        CanvasScaler scaler = _root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        _root.AddComponent<GraphicRaycaster>();

        //Dark background that also blocks clicks on the combat UI underneath
        Image background = CreateUIObject("Background", _root.transform).AddComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0.8f);
        Stretch(background.rectTransform);

        //Title
        TextMeshProUGUI titleText = CreateText("Title", background.transform, title, 140, titleColor);
        titleText.fontStyle = FontStyles.Bold;
        titleText.rectTransform.anchoredPosition = new Vector2(0, 150);
        titleText.rectTransform.sizeDelta = new Vector2(1600, 200);

        //Subtitle
        TextMeshProUGUI subtitleText = CreateText("Subtitle", background.transform, subtitle, 50, Color.white);
        subtitleText.rectTransform.anchoredPosition = new Vector2(0, 10);
        subtitleText.rectTransform.sizeDelta = new Vector2(1600, 100);

        //Button
        GameObject buttonObject = CreateUIObject("Button", background.transform);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchoredPosition = new Vector2(0, -160);
        buttonRect.sizeDelta = new Vector2(420, 110);

        Image buttonImage = buttonObject.AddComponent<Image>();
        buttonImage.color = new Color(0.95f, 0.95f, 0.95f);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = buttonImage;
        button.onClick.AddListener(onClick);

        TextMeshProUGUI buttonLabel = CreateText("Label", buttonObject.transform, buttonText, 48, Color.black);
        Stretch(buttonLabel.rectTransform);
    }//end Build

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject uiObject = new GameObject(name, typeof(RectTransform));
        uiObject.transform.SetParent(parent, false);
        return uiObject;
    }//end CreateUIObject

    private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, Color color)
    {
        TextMeshProUGUI tmp = CreateUIObject(name, parent).AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        return tmp;
    }//end CreateText

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }//end Stretch

    //Back to the map to pick the next node
    private void GoToMap()
    {
        TimeManager.UnpauseGame();
        SceneManager.LoadScene(MAP_SCENE);
    }//end GoToMap

    //Ends the run and goes back to the main menu
    private void GoToMainMenu()
    {
        TimeManager.UnpauseGame();

        //The player is kept between scenes (DontDestroyOnLoad), so get rid of it
        //so the next run starts with a fresh player
        Player player = FindAnyObjectByType<Player>();
        if (player != null)
        {
            Destroy(player.transform.root.gameObject);
        }//end if

        SceneManager.LoadScene(MAIN_MENU_SCENE);
    }//end GoToMainMenu
}//end CombatResultScreen


/**********************************************************************
 *
 * MODIFICATION HISTORY
 *
 **********************************************************************/
/**********************************************************************
 * Date:       December 2, 2026
 * Update:     Created Victory / Defeat screens for the prototype
 *
 **********************************************************************/
