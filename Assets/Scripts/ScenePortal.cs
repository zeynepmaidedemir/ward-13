using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScenePortal : MonoBehaviour
{
    public int sceneToLoad = 3; // Hedef sahnenin index'i (örnek: hastane için 1)
    public GameObject actionUI; // "Tesise Gir" yazısının olduğu UI objesi

    private bool playerInRange = false;

    void Start()
    {
        if (actionUI != null)
            actionUI.SetActive(false); // Başta gizle
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (actionUI != null)
                actionUI.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (actionUI != null)
                actionUI.SetActive(false);
        }
    }
}
