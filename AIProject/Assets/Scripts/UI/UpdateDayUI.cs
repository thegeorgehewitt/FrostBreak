using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// update UI variables as they change
public class UpdateDayUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dayText;

    //update UI with starting values
    public void Initialise(int day)
    {
        UpdateDay(day);
    }

    public void UpdateDay(int newValue)
    {
        dayText.text = newValue.ToString();
    }
}
