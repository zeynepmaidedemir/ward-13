using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetAmmo : MonoBehaviour
{
    public float theDistance;
    public GameObject actionKey;
    public GameObject activeCross;
    public GameObject pistol;      // oyuncunun elindeki silah
    public GameObject ammoBox;     // masadaki ammo kutusu

    public bool isObtainable = true;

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

        if (Input.GetKeyDown(KeyCode.E) && isObtainable && theDistance <= 2)
        {
            Pistol pistolScript = pistol.GetComponent<Pistol>();

            if (pistolScript.carriedAmmo >= 40)
            {
                // Cephane zaten maksimum, kutuyu alma
                return;
            }

            // Cephane ekle (8 ammo ekle ama 40'ı geçmesin)
            pistolScript.carriedAmmo = Mathf.Min(pistolScript.carriedAmmo + 8, 40);

            // UI güncelle
            pistolScript.UpdateAmmoUI();

            // Kutuyu sahneden kaldır
            Destroy(ammoBox);

            // Kutuyu tekrar alma
            isObtainable = false;

            // UI gizle
            actionKey.SetActive(false);
            activeCross.SetActive(false);
        }
    }

    private void OnMouseExit()
    {
        actionKey.SetActive(false);
        activeCross.SetActive(false);
    }
}
