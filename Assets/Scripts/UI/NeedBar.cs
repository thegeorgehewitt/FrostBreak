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

    public void SetMaxValues(float maxHunger, float maxTemp)
    {
        hungerSlider.maxValue = maxHunger;
        tempSlider.maxValue = maxTemp;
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
}
