using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class staminaBar : MonoBehaviour
{
    public Slider slider;
    public Text textValue;
    private float regenInterval = 5f;
    private float timer;
    // Start is called before the first frame update
    void Start()
    {
        timer = regenInterval;
    }

    // Update is called once per frame
    void Update()
    {
        textValue.text = slider.value.ToString();
        if (slider.value < slider.maxValue)
        {
            timer = timer - Time.deltaTime;
            //Debug.Log(timer);
            if (timer <= 0)
            {
                slider.value = slider.value + 1;
                timer = regenInterval;
            }
        }
        else
        {
            timer = regenInterval;
        }
    }

    public void setStamina(float stamina)
    {
        slider.value = stamina;
    }
}
