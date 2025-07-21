using TMPro;
using UnityEngine;

public class UpdateVillageUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI villageName;
    [SerializeField] private TextMeshProUGUI foodText;
    [SerializeField] private TextMeshProUGUI woodText;
    [SerializeField] private TextMeshProUGUI stoneText;
    [SerializeField] private TextMeshProUGUI populationText;

    //update UI with starting values
    public void Initialise(string villageName, int food, int wood, int stone, int population)
    {
        this.villageName.text = villageName;
        UpdateResource(ResourceType.Food, food);
        UpdateResource(ResourceType.Wood, wood);
        UpdateResource(ResourceType.Stone, stone);
        UpdatePopulation(population);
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
}
