using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TextCore.Text;

// class to manage game states

public class GameManager : MonoBehaviour
{
    // core game state
    private int currentDay = 1;
    private bool gameOver;

    // other game systems
    private List<VillageManager> villageManagers;
    [SerializeField] private HexGrid grid;
    [SerializeField] private Canvas canvas;
    [SerializeField] private GameObject villageInfoHolder;

    // singleton instance
    public static GameManager instance;

    // state variable and event for change
    private GameState state;
    public static event Action<GameState> OnGameStateChanged;

    #region setup

    private void Awake()
    {
        // ensure singleton is unique
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        instance = this;

        grid = FindObjectOfType<HexGrid>();
        grid.Initialise();
        UpdateState(GameState.Initialise);

    }

    void Start()
    {
        //UpdateState(GameState.Initialise);
    }

    #endregion

    #region states

    // update state, take actions and call event
    public void UpdateState(GameState newState)
    { 
        state = newState;
        switch (state)
        {
            case GameState.Initialise:
                InitialiseGame();
                break;
            case GameState.DayStart:
                foreach (VillageManager villageManager in villageManagers)
                {
                    villageManager.NewDay();
                }
                break;
            case GameState.DayEnd:
                break;
            case GameState.Win:
                break;
            case GameState.Lose:
                break;
            default: break;
        }

        OnGameStateChanged?.Invoke(newState);
    }

    void InitialiseGame()
    {
        gameOver = false;

        // Initialise resources, characters, buildings, etc.

        villageManagers = FindObjectsOfType<VillageManager>().ToList();

        for (int i = 0; i < villageManagers.Count; i++)
        {
            if (i == 0)
            {
                villageManagers[i].Initialise(villageInfoHolder);
            }
            else
            {
                villageManagers[i].Initialise(Instantiate(villageInfoHolder, villageInfoHolder.transform.parent));
            }
        }

        OnGameStateChanged?.Invoke(GameState.Initialise);

        UpdateState(GameState.DayStart);

    }

    public void IncrementDay()
    {
        currentDay++;
        canvas.GetComponent<UpdateDayUI>().UpdateDay(currentDay);
        UpdateState(GameState.DayStart);
    }

    void Update()
    {
        if (gameOver) return;
    }

    #endregion

    #region data access

    public int GetDay()
    {
        return currentDay;
    }

    public HexGrid GetGrid()
    {
        return grid;
    }

    #endregion
}

public enum GameState
{
    Initialise,
    DayStart,
    DayEnd,
    Win,
    Lose
}
