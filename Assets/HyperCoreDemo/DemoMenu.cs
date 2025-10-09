using System.Collections.Generic;
using SHS.HyperCore.DI;
using SHS.HyperCore.Session.Game;
using SHS.HyperCore.Session.Game.Utils;
using SHS.HyperCore.Session.UI;
using SHS.HyperCore.Views;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;


public class DemoMenu : MonoBehaviour, IMainUI
{
    [SerializeField] private List<GameButton> buttons;
    [SerializeField] private BasicSettingsView settingsView;

    private UnityAction<UIButtonType> buttonListeners;
    private Dictionary<UIButtonType, Button> buttonMap;

    void Awake()
    {
        ServiceLocator.Register<IMainUI>(this);
    }

    void Start()
    {
        SetupButtons();
        buttonMap[UIButtonType.Settings].onClick.AddListener(() => settingsView.Show());
    }

    private void SetupButtons()
    {
        HashSet<GameButton> uniqueButtons = new HashSet<GameButton>(buttons);
        foreach (var button in uniqueButtons)
        {
            button.onClick.AddListener(() => buttonListeners?.Invoke(button.buttonType));
            buttonMap ??= new Dictionary<UIButtonType, Button>();
            if (!buttonMap.ContainsKey(button.buttonType))
                buttonMap.Add(button.buttonType, button);
        }
    }

    public void ListenButton(UnityAction<UIButtonType> onButtonPressed)
    {
        buttonListeners += onButtonPressed;
    }

    public void UnListenButton(UnityAction<UIButtonType> onButtonPressed)
    {
        buttonListeners -= onButtonPressed;
    }

    public void SetGameState(GameLoopState state)
    {
        TurnOffAllButtons();
        switch (state)
        {
            case GameLoopState.ReadyToStart:
                buttonMap[UIButtonType.Start].gameObject.SetActive(true);
                buttonMap[UIButtonType.Settings].gameObject.SetActive(true);
                break;
            case GameLoopState.InGame:
                buttonMap[UIButtonType.Pause].gameObject.SetActive(true);
                break;
            case GameLoopState.Paused:
                buttonMap[UIButtonType.Resume].gameObject.SetActive(true);
                buttonMap[UIButtonType.Settings].gameObject.SetActive(true);
                buttonMap[UIButtonType.Retry].gameObject.SetActive(true);
                buttonMap[UIButtonType.Quit].gameObject.SetActive(true);
                break;
                
            case GameLoopState.Ended:
                // Implement ended state UI changes
                break;
            default:
                Debug.LogWarning($"Unhandled game state: {state}");
                break;
        }
    }

    private void TurnOffAllButtons()
    {
        foreach (var button in buttonMap.Values)
        {
            button.gameObject.SetActive(false);
        }
    }
}