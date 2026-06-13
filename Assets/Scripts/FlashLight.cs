using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashLight : MonoBehaviour
{
    Light fLight;
    public bool drainOverTime;
    public float maxBrightness;
    public float minBrightness;
    public float drainRate;

    public AudioSource flashAS;
    public AudioClip flashAC;
    void Start()
    {
        flashAS = GetComponent<AudioSource>();
        fLight = GetComponent<Light>();
    }

   
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            fLight.enabled = !fLight.enabled;
            flashAS.PlayOneShot(flashAC);
        }

        if (drainOverTime == true && fLight.enabled == true)
        {
            fLight.intensity = Mathf.Clamp(fLight.intensity, minBrightness, maxBrightness);
            if (fLight.intensity > minBrightness)
            {
                fLight.intensity -= Time.deltaTime * (drainRate / 1000);
            }
        }
        else if (drainOverTime == true && fLight.enabled == false)
        {
            if (fLight.intensity < maxBrightness)
            {
                fLight.intensity += Time.deltaTime * (drainRate / 1000);
            }
        }

    }
}
