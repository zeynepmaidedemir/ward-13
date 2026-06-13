using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeadManager : MonoBehaviour
{
    public GameObject restartButton;
    public GameObject MenuButton;
    public GameObject quitButton;

    public GameObject hintText;
    public GameObject loadText;
    public GameObject fadeOut;
    public GameObject fadeOutTwo;

    public int loadInt;
    void Start()
    {
        loadInt = PlayerPrefs.GetInt("AutoSave");
    }

    
    void Update()
    {
        
    }

    public void Restart()
    {
        StartCoroutine(RestartLevel());
    }

    IEnumerator RestartLevel()
    {
        fadeOut.SetActive(true);
        yield return new WaitForSeconds(3);
        loadText.SetActive(true);
        hintText.SetActive(true);
        yield return new WaitForSeconds(5);
        SceneManager.LoadScene(loadInt);
    }

    public void ToMainMenu()
    {
        StartCoroutine(MainMenuBack());
    }

    IEnumerator MainMenuBack()
    {
        fadeOutTwo.SetActive(true);
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(0);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
