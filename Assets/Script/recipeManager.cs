using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Recipe
{
    public string nameItem;
    public int starItem;
    public Sprite spriteItem;
    public int vegAmount;
    public int eggAmount;
    public int carrotAmount;
    public int riceAmount;
    public float cookingTime;

    public Recipe(string name, int star, Sprite sprite, int vegetable, int egg, int carrot, int rice, float cookitem)
    {
        nameItem = name;
        starItem = star;
        spriteItem = sprite;
        vegAmount = vegetable;
        eggAmount = egg;
        carrotAmount = carrot;
        riceAmount = rice;
        cookingTime = cookitem;
    }
}

public class recipeManager : MonoBehaviour
{
    public List<Recipe> recipes = new List<Recipe>();
    public Image menu1, menu2, menu3, menu4;
    public Sprite sprite1, sprite2, sprite3, sprite4;

    public ingredientManager ingredientMgr;

    private void Start()
    {
        recipes.Add(new Recipe("custard",1, sprite1, 0, 2, 0, 0, 10f));
        recipes.Add(new Recipe("dimsum", 2, sprite2, 1, 1, 2, 0, 10f));
        recipes.Add(new Recipe("panipuri",3, sprite3, 2, 2, 4, 4, 10f));
        recipes.Add(new Recipe("spicyramen",3, sprite4, 2, 2, 1, 2, 60f));

        menu1.sprite = recipes[0].spriteItem;
        menu2.sprite = recipes[1].spriteItem;
        menu3.sprite = recipes[2].spriteItem;
        menu4.sprite = recipes[3].spriteItem;

    }

    public void selectRecipe(int index)
    {
        if (ingredientMgr != null && index < recipes.Count)
        {
            ingredientMgr.loadIngredients(index);
            //Debug.Log("เลือกเมนู: " + recipes[index].nameItem);
        }
    }
}

