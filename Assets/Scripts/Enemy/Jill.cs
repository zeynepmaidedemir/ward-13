using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jill : MonoBehaviour
{
    AudioSource jillAS;

    public AudioClip screamAC;
    public AudioClip punchAC;
    void Start()
    {
        jillAS = GetComponent<AudioSource>();
    }

    
    void Update()
    {
        
    }

    public void Scream()
    {
        jillAS.PlayOneShot(screamAC);
    }

    public void Punch()
    {
        jillAS.PlayOneShot(punchAC);
    }
}
