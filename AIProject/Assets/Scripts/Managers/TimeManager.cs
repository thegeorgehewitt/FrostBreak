using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// class to manage time of day/time related changes
public class TimeManager : MonoBehaviour
{
    [SerializeField] private float timeSpeed = 2f;
    private float timeElapsed;
    private int incrementsPassed = 0;

    #region setup
    // subscribe to events for state change
    private void Awake()
    {
        GameManager.OnGameStateChanged += GameManagerOnStateChanged;
    }
    private void OnDestroy()
    {
        GameManager.OnGameStateChanged -= GameManagerOnStateChanged;
    }

    // set up at when game loads: set time to 0
    private void Initialise()
    {
        timeElapsed = 0f;
    }

    #endregion

    #region time management

    // update time for current day each frame
    void Update()
    {
        timeElapsed += Time.deltaTime * timeSpeed;
        if (timeElapsed >= 6f) // Time passed a full hour (6 seconds)
        {
            timeElapsed = 0;
            incrementsPassed++;
            AdvanceTimeHour();
            if (incrementsPassed == 24) // full day
            {
                AdvanceTimeDay();
                GameManager.instance.IncrementDay();
                incrementsPassed = 0;
            }
        }
    }

    void AdvanceTimeHour()
    {
        // update time0based actions
        if (GameManager.instance.GetGrid())
        {
            GameManager.instance.GetGrid().ProgressTime();
        }
    }

    void AdvanceTimeDay()
    {
        // update environmental factors (e.g., temperature, weather)
        UpdateEnvironment();
    }

    void UpdateEnvironment()
    {
        if (GameManager.instance.GetGrid())
        {
            GameManager.instance.GetGrid().UpdateResource();
        }
    }

    #endregion

    #region state change

    // funcitonality related to change of game state
    private void GameManagerOnStateChanged(GameState state)
    {
        switch (state)
        {
            case GameState.Initialise:
                Initialise();
                break;
            case GameState.DayStart:
                timeElapsed = 0f;
                break;
            case GameState.DayEnd:
                break;
            case GameState.Win:
                break;
            case GameState.Lose:
                break;
            default:
                break;
        }
    }

    #endregion
}

