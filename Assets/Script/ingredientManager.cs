using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ingredientManager : MonoBehaviour
{
    public Text vegMax, eggMax, carrotMax, riceMax, vegNum, eggNum, carrotNum, riceNum;
    public Image vegPic, eggPic, carrotPic, ricePic;
    public int vegAmount, eggAmount, carrotAmount, riceAmount, vegHave, eggHave, carrotHave, riceHave;
    public bool cookAble;
    public float time;
    public string namefood;

    public recipeManager recipeMgr;
    public itemChar invChar;
    // Start is called before the first frame update
    void Start()
    {
        vegPic.gameObject.SetActive(false);
        eggPic.gameObject.SetActive(false);
        carrotPic.gameObject.SetActive(false);
        ricePic.gameObject.SetActive(false);
        cookAble = false;
    }

    // Update is called once per frame
    void Update()
    {
        vegHave = invChar.vegInv;
        eggHave = invChar.eggInv;
        carrotHave = invChar.carrotInv;
        riceHave = invChar.riceInv;

        if (vegAmount > 0)
        {
            if (vegHave == 0)
            {
                vegNum.color = Color.red;
            }
            else
            {
                vegNum.color = Color.white;
            }

            vegPic.gameObject.SetActive(true);
            vegNum.text = vegHave.ToString();
            vegMax.text = " / " + vegAmount.ToString();
        }
        else {
            vegPic.gameObject.SetActive(false);
        }
        if (eggAmount > 0)
        {
            if (eggHave == 0)
            {
                eggNum.color = Color.red;
            }
            else
            {
                eggNum.color = Color.white;
            }
            eggPic.gameObject.SetActive(true);
            eggNum.text = eggHave.ToString();
            eggMax.text = " / " + eggAmount.ToString();
        }
        else
        {
            eggPic.gameObject.SetActive(false);
        }
        if (carrotAmount > 0)
        {
            if (carrotHave == 0)
            {
                carrotNum.color = Color.red;
            }
            else
            {
                carrotNum.color = Color.white;
            }
            carrotPic.gameObject.SetActive(true);
            carrotNum.text = carrotHave.ToString();
            carrotMax.text = " / " + carrotAmount.ToString();
        }
        else
        {
            carrotPic.gameObject.SetActive(false);
        }
        if (riceAmount > 0)
        {
            if (riceHave == 0)
            {
                riceNum.color = Color.red;
            }
            else
            {
                riceNum.color = Color.white;
            }
            ricePic.gameObject.SetActive(true);
            riceNum.text = riceHave.ToString();
            riceMax.text = " / " + riceAmount.ToString();
        }
        else
        {
            ricePic.gameObject.SetActive(false);
        }
        if ((vegAmount > 0) || (eggAmount > 0) || (carrotAmount > 0) || (riceAmount > 0))
        {
            if ((vegHave - vegAmount < 0) || (eggHave - eggAmount < 0) || (carrotHave - carrotAmount < 0) || (riceHave - riceAmount < 0))
            {
                cookAble = false;
            }
            else
            {
                cookAble = true;
            }
        }
    }

    public void loadIngredients(int recipeIndex)
    {
        if (recipeMgr != null && recipeIndex < recipeMgr.recipes.Count)
        {
            Recipe r = recipeMgr.recipes[recipeIndex];

            namefood = r.nameItem;
            vegAmount = r.vegAmount;
            eggAmount = r.eggAmount;
            carrotAmount = r.carrotAmount;
            riceAmount = r.riceAmount;
            time = r.cookingTime;
        }
    }
}
