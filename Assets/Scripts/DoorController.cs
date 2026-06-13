using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public float openAngel;
    public bool isLocked = false;
    bool isOpen = false;
    Quaternion startRot;
    void Start()
    {
        startRot = transform.rotation;
    }

    
    void Update()
    {
        Quaternion currentRot = transform.rotation;
        Quaternion newRot = Quaternion.Euler(transform.eulerAngles.x, openAngel, transform.eulerAngles.z);

        if (isOpen)
        {
            transform.rotation = Quaternion.Lerp(currentRot, newRot, 0.2f);
        }
        else
        {
            transform.rotation = Quaternion.Lerp(currentRot, startRot, 0.2f);
        }
    }

    public void CheckDoor()
    {
        if (isLocked)
        {
            isOpen = !isOpen;
        }
    }

}
