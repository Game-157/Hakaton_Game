using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu_Managment : MonoBehaviour
{
    [SerializeField] private GameObject game_panel;
    [SerializeField] private GameObject setting_panel;

    public void StartButtonMainMenu()
    {
        if (game_panel != null)
            game_panel.SetActive(true);
    }

    public void SettingButtonMainMenu()
    {
        if (setting_panel != null)
            setting_panel.SetActive(true);
    }
    

    public void ReturnBack()
    {
        if (game_panel != null && setting_panel != null)
        {
            game_panel.SetActive(false);
            setting_panel.SetActive(false);
        }
            
    }

    public void ExitGame()
    {
        Debug.Log("Game is exit");
        Application.Quit();
    }
}
