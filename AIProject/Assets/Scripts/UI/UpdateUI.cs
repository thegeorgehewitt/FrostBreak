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
        UpdateFood(food);
        UpdateWood(wood);
        UpdateStone(stone);
        UpdatePopulation(population);
        UpdateDay(day);
    }

    public void UpdateFood(int newValue)
    {
        foodText.text = newValue.ToString();
    }

    public void UpdateWood(int newValue)
    {
        woodText.text = newValue.ToString();
    }

    public void UpdateStone(int newValue)
    {
        stoneText.text = newValue.ToString();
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
