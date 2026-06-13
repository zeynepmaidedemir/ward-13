using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Auto01 : MonoBehaviour
{
    
    void Start()
    {
        PlayerPrefs.SetInt("AutoSave", 3); 
        PlayerPrefs.Save();
    }

    
    void Update()
    {
        
    }
}
