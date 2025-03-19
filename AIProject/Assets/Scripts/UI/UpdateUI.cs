using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// update UI variables as they change
public class UpdateUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI foodText;
    [SerializeField] private TextMeshProUGUI woodText;
    [SerializeField] private TextMeshProUGUI stoneText;
    [SerializeField] private TextMeshProUGUI populationText;
    [SerializeField] private TextMeshProUGUI dayText;

    //update UI with starting values
    public void Initialise(int food,  int wood, int stone, int population, int day)
    {
        UpdateResource(ResourceType.Food, food);
        UpdateResource(ResourceType.Wood, wood);
        UpdateResource(ResourceType.Stone, stone);
        UpdatePopulation(population);
        UpdateDay(day);
    }

    public void UpdateResource(ResourceType _type, int newValue)
    {
        switch (_type)
        {
            case ResourceType.Food:
                foodText.text = newValue.ToString();
                break;
            case ResourceType.Wood:
                woodText.text = newValue.ToString();
                break;
            case ResourceType.Stone:
                stoneText.text = newValue.ToString();
                break;
            default: break;
        }
    }

    public void UpdatePopulation(int newValue)
    {
        populationText.text = newValue.ToString();
    }

    public void UpdateDay(int newValue)
    {
        dayText.text = newValue.ToString();
    }
}
