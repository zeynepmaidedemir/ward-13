using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    public GameObject fadeOut;
    public GameObject loadText;

    public GameObject loadButton;
    public int loadInt;

    public GameObject hintText;

    void Start()
    {
        loadInt = PlayerPrefs.GetInt("AutoSave");
        if (loadInt > 0)
        {
            loadButton.SetActive(true);
        }
    }

    public void NewGameButton()
    {
        StartCoroutine(NewGame());
    }

   IEnumerator NewGame()
    {
        fadeOut.SetActive(true);
        yield return new WaitForSeconds(3);
        loadText.SetActive(true);
        //hintText.SetActive(true);
        yield return new WaitForSeconds(5);
        SceneManager.LoadScene(1);
    }

    public void loadGameButton()
    {
        StartCoroutine(LoadGame());
    }

    IEnumerator LoadGame()
    {
        fadeOut.SetActive(true);
        yield return new WaitForSeconds(3);
        loadText.SetActive(true);
        hintText.SetActive(true);
        yield return new WaitForSeconds(5);
        SceneManager.LoadScene(loadInt);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
