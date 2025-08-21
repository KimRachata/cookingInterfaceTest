using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class cookingButton : MonoBehaviour
{
    public ingredientManager ingredientMgr;
    public Button myButton;
    public staminaBar myBar;
    public itemChar myItem;
    public timer myTimer;
    private bool canCook;
    private float cooldownTime, staminaLeft;
    // Start is called before the first frame update
    void Start()
    {
        canCook = false;
        myButton.interactable = false;
        myButton.onClick.AddListener(() => StartCoroutine(cooldown()));
    }

    // Update is called once per frame
    void Update()
    {

        canCook = ingredientMgr.cookAble;
        if ((canCook == true) && (cooldownTime == 0) && (myBar.slider.value >= 10))
        {
            myButton.interactable = true;
        }
        else
        {
            myButton.interactable = false;
        }
    }

    IEnumerator cooldown()
    {
        cooldownTime = ingredientMgr.time;
        myTimer.remainingTime = cooldownTime + 1f;
        myButton.interactable = false;
        staminaLeft = myBar.slider.value - 10f;
        myBar.setStamina(staminaLeft);
        myItem.vegInv = ingredientMgr.vegHave - ingredientMgr.vegAmount;
        myItem.eggInv = ingredientMgr.eggHave - ingredientMgr.eggAmount;
        myItem.carrotInv = ingredientMgr.carrotHave - ingredientMgr.carrotAmount;
        myItem.riceInv = ingredientMgr.riceHave - ingredientMgr.riceAmount;
        while (cooldownTime > 0)
        {
            yield return new WaitForSeconds(1f);
            cooldownTime--;
            Debug.Log(cooldownTime);
        }
        if (ingredientMgr.namefood == "custard")
        {
            myItem.custardInv = myItem.custardInv + 1;
        }
        else if (ingredientMgr.namefood == "dimsum")
        {
            myItem.dimsumInv = myItem.dimsumInv + 1;
        }
        else if (ingredientMgr.namefood == "panipuri")
        {
            myItem.paniPuriInv = myItem.paniPuriInv + 1;
        }
        else if (ingredientMgr.namefood == "spicyramen")
        {
            myItem.spicyRamenInv = myItem.spicyRamenInv + 1;
        }

        if (canCook == true)
        {
            myButton.interactable = true;
        }
        else
        {
            myButton.interactable = false;
        }
    }
}
