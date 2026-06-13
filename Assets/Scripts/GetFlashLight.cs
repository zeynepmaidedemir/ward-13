using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetFlashLight : MonoBehaviour
{

    public float theDistance;
    public GameObject actionKey;

    public GameObject flashTakenText;

    //public AudioSource doorSound;
    public GameObject activeCross;

    public bool flashTaken;
    public GameObject flashLight;
    public GameObject RealFlashLight;

    public GameObject flashActivison;


    void Start()
    {
        flashTaken = false;
    }

    void Update()
    {
        theDistance = PlayerRay.distanceFromTarget;



    }

    private void OnMouseOver()
    {
        if (theDistance <= 2)
        {
            actionKey.SetActive(true);
            activeCross.SetActive(true);
        }
        else
        {
            actionKey.SetActive(false);
            activeCross.SetActive(false);
        }

        if (Input.GetButton("Action"))
        {
            if (theDistance <= 2)
            {
                flashTaken = true;

                this.gameObject.GetComponent<BoxCollider>().enabled = false;

                actionKey.SetActive(false);
                flashTakenText.SetActive(true);
                flashActivison.SetActive(true);

                StartCoroutine(KeyTakenText());

                //doorSound.Play();

                flashLight.GetComponent<MeshRenderer>().enabled = false;

                RealFlashLight.SetActive(true);
            }
        }
    }

    private void OnMouseExit()
    {
        actionKey.SetActive(false);
        activeCross.SetActive(false);
    }

    IEnumerator KeyTakenText()
    {
        yield return new WaitForSeconds(2f);
        flashTakenText.SetActive(false);
        yield return new WaitForSeconds(4f);
        flashActivison.SetActive(false);

    }


}
