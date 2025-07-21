using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TaskDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI taskText;

    void Start()
    {
        taskText = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void UpdateTask(string textToDisplay)
    {
        taskText.text = textToDisplay;
    }
}
