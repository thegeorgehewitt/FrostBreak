using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 
public class NeedBar : MonoBehaviour
{
    private float maxHunger;
    [SerializeField] private Image hungerFill;
    [SerializeField] private Gradient hungerGradient;

    private float maxTemp;
    [SerializeField] private Image tempFill;
    [SerializeField] private Gradient tempGradient;

    private float maxRest;
    [SerializeField] private Image restFill;
    [SerializeField] private Gradient restGradient;

    public void SetMaxValues(float maxHunger, float maxTemp, float maxRest)
    {
        this.maxHunger = maxHunger;
        this.maxTemp = maxTemp;
        this.maxRest = maxRest;
    }

    public void SetHunger(float hunger)
    {
        hungerFill.fillAmount = hunger / maxHunger;
        hungerFill.color = hungerGradient.Evaluate(hunger / maxHunger);
    }

    public void SetTemp(float temp)
    {
        tempFill.fillAmount = temp / maxTemp;
        tempFill.color = tempGradient.Evaluate(temp / maxTemp);
    }

    public void SetRest(float rest)
    {
        restFill.fillAmount = rest / maxRest;
        restFill.color = restGradient.Evaluate(rest / maxRest);
    }
}
