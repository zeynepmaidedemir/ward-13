using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class IntroScene : MonoBehaviour
{
    public GameObject textBox;
    public GameObject timeDisplay;
    public GameObject placeDisplay;
    public GameObject fadeOut;
    public GameObject loadingText;
    public GameObject hintText;

    void Start()
    {
        StartCoroutine(IntroBegin());
    }

    IEnumerator IntroBegin()
    {
        yield return new WaitForSeconds(3);
        placeDisplay.SetActive(true);
        yield return new WaitForSeconds(1);
        timeDisplay.SetActive(true);
        yield return new WaitForSeconds(4);
        placeDisplay.SetActive(false);
        timeDisplay.SetActive(false);
        yield return new WaitForSeconds(1);

        textBox.GetComponent<Text>().text = "I don’t remember who I am... I don’t know where I am...";
        yield return new WaitForSeconds(5);

        textBox.GetComponent<Text>().text = "What year is it…?";

        yield return new WaitForSeconds(5);
        textBox.GetComponent<Text>().text = "I don’t know or remember anything about myself.";

        yield return new WaitForSeconds(5);
        textBox.GetComponent<Text>().text = "All I know is that I’m in some kind of hospital… and they keep giving me medicine.";

        yield return new WaitForSeconds(5);
        textBox.GetComponent<Text>().text = "";

        yield return new WaitForSeconds(15);
        fadeOut.SetActive(true);
        yield return new WaitForSeconds(3);
        loadingText.SetActive(true);
        hintText.SetActive(true);
        yield return new WaitForSeconds(5);
        SceneManager.LoadScene(3);
    }
   
}
