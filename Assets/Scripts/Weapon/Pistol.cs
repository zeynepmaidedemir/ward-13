using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Pistol : MonoBehaviour
{
    RaycastHit hit;

    public ParticleSystem muzzleFlash;

    Animator anim;

    AudioSource pistolAS;
    public AudioClip shootAC;
    public AudioClip emptyFire;
    public AudioClip reloadAC;

    bool isReloading;



    public int currentAmmo = 8;
    public int maxAmmo = 8;
    public int carriedAmmo = 40;

    public GameObject metalBullet;
    public AudioClip shootMetalAC;

    [SerializeField]
    float rateOfFire;
    float nextFire = 0;

    [SerializeField]
    float weaponRange;

    public float damage = 20f;

    public Transform shootPoint;

  

    public Text currentAmmoText;
    public Text carriedAmmoText;

    public GameObject bloodEffect;
    public GameObject headShootBloodEffect;





    void Start()
    {
        UpdateAmmoUI();
        
        anim = GetComponent<Animator>();

        pistolAS = GetComponent<AudioSource>();
        muzzleFlash.Stop();
       
    }

    
    void Update()
    {
        if (Input.GetButton("Fire1") && currentAmmo > 0)
        {
            Shoot();
        }
        else if(Input.GetButton("Fire1") && currentAmmo <= 0 && !isReloading)
        {
            EmptyFire();
        }
        
        else if(Input.GetKeyDown(KeyCode.R) && currentAmmo <= maxAmmo && !isReloading)
        {
            isReloading = true;
            Reload();
        }
    }

    void Shoot()
    {
        if (Time.time > nextFire)
        {
            nextFire = Time.time + rateOfFire;
            anim.SetTrigger("Shoot");
            currentAmmo--;

            ShootRay();

            UpdateAmmoUI();


            
        }
           
    }

    void ShootRay()
    {
        if (Physics.Raycast(shootPoint.position, shootPoint.forward, out hit, weaponRange))
        {
            if (hit.transform.tag == "Enemy")
            {
                EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();
                Instantiate(bloodEffect, hit.point, transform.rotation);
                enemy.ReduceHealth(damage);
            }
            else if (hit.transform.tag == "Head")
            {
                EnemyHealth enemy = hit.transform.GetComponentInParent<EnemyHealth>();
                enemy.ReduceHealth(100f);
                Instantiate(headShootBloodEffect, hit.point, transform.rotation);
                hit.transform.gameObject.SetActive(false);
            }

            else if (hit.transform.tag == "Metal")
            {
                pistolAS.PlayOneShot(shootMetalAC);
                Instantiate(metalBullet, hit.point, Quaternion.FromToRotation(Vector3.up, hit.normal));
            }
            else
            {
                Debug.Log("Something Else");
            }
        }
    }

    void Reload()
    {
        if (carriedAmmo <= 0) return;
        anim.SetTrigger("Reload");
        pistolAS.PlayOneShot(reloadAC);
        StartCoroutine(ReloadCountDown(2f));
       
    }



    public void UpdateAmmoUI()
    {
        currentAmmoText.text = currentAmmo.ToString();
        carriedAmmoText.text = carriedAmmo.ToString();
    }

    void EmptyFire()
    {
        if(Time.time > nextFire)
        {
            nextFire = Time.time + rateOfFire;
            pistolAS.PlayOneShot(emptyFire);
            anim.SetTrigger("Empty");
        }
    }

    IEnumerator pistolEffect()
    {
        muzzleFlash.Play();
        pistolAS.PlayOneShot(shootAC);
        yield return new WaitForEndOfFrame();
        muzzleFlash.Stop();
    }

    IEnumerator ReloadCountDown(float timer)
    {
        while (timer > 0)
        {
            
            timer -= Time.deltaTime;
            yield return null;
        }
        if (timer <= 0)
        {
            isReloading = false;
            int bulletneeded = maxAmmo - currentAmmo;
            int bulletsToDeduct = (carriedAmmo >= bulletneeded) ? bulletneeded : carriedAmmo;
            carriedAmmo -= bulletsToDeduct;
            currentAmmo += bulletsToDeduct;
            UpdateAmmoUI();
        }
    }

}
