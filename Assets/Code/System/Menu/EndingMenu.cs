using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndingMenu : MonoBehaviour
{
    [SerializeField] private GameObject winGameMenu;
    [SerializeField] private GameObject lossGameMenu;
    [SerializeField] private GameObject gamePlayMenu;

    void Start()
    {
        if (winGameMenu != null) winGameMenu.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {           
        if (!other.CompareTag("Player"))
        {            
            return;
        }
        
        if (winGameMenu != null) 
        {
            winGameMenu.SetActive(true);
            gamePlayMenu.SetActive(false);
        } 
        
    }

    public void LossGame()
    {
        if (lossGameMenu != null) 
        {
            lossGameMenu.SetActive(true);
            gamePlayMenu.SetActive(false);
        } 
    }

    public void RestartGame()
    {

    }
}
