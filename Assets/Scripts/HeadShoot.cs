using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeadShoot : MonoBehaviour
{
    public GameObject head;
  
    //public GameObject headBlood;
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    private void OnDisable()
    {
        head.SetActive(false);
        
    }
}
