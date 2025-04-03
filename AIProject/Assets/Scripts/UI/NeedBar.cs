using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 
public class NeedBar : MonoBehaviour
{
    [SerializeField] private Slider hungerSlider;
    [SerializeField] private Image hungerFill;
    [SerializeField] private Gradient hungerGradient;

    [SerializeField] private Slider tempSlider;
    [SerializeField] private Image tempFill;
    [SerializeField] private Gradient tempGradient;

    [SerializeField] private Slider restSlider;
    [SerializeField] private Image restFill;
    [SerializeField] private Gradient restGradient;

    public void SetMaxValues(float maxHunger, float maxTemp, float maxRest)
    {
        hungerSlider.maxValue = maxHunger;
        tempSlider.maxValue = maxTemp;
        restSlider.maxValue = maxRest;
    }

    public void SetHunger(float hunger)
    {
        hungerSlider.value = hunger;
        hungerFill.color = hungerGradient.Evaluate(hungerSlider.normalizedValue);
    }

    public void SetTemp(float temp)
    {
        tempSlider.value = temp;
        tempFill.color = tempGradient.Evaluate(tempSlider.normalizedValue);
    }

    public void SetRest(float rest)
    {
        restSlider.value = rest;
        restFill.color = restGradient.Evaluate(restSlider.normalizedValue);
    }
}
