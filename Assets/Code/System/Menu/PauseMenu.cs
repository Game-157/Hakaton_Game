using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameMenu;

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pauseMenu.SetActive(!pauseMenu.activeSelf);
            gameMenu.SetActive(!gameMenu.activeSelf);
        }    
    }

    public void Continue()
    {
        pauseMenu.SetActive(!pauseMenu.activeSelf);
        gameMenu.SetActive(!gameMenu.activeSelf);
    }
}
