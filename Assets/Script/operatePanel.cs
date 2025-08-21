using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class operatePanel : MonoBehaviour
{
    public CanvasGroup cookingPanel;

    private void Start()
    {
        cookingPanel.alpha = 0;
        cookingPanel.blocksRaycasts = false;
    }
    public void closePanel()
    {
        cookingPanel.alpha = 0;
        cookingPanel.blocksRaycasts = false;
    }

    public void openPanel()
    {
        cookingPanel.alpha = 1;
        cookingPanel.blocksRaycasts = true;
    }

}
