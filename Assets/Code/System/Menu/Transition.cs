using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Transition : MonoBehaviour
{
    public void TransitionToMainMenu()
    {
        Debug.Log("Scene Main menu");
        SceneManager.LoadScene("MainMenu");
    }

    public void TransitionToTutorial()
    {
        SceneManager.LoadScene("Tutorial");
    }
}
