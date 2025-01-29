using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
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
        //DontDestroyOnLoad(gameObject);

        grid = FindObjectOfType<HexGrid>();
        grid.Initialise();
    }

    void Start()
    {
        UpdateState(GameState.Initialise);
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

        foreach (VillageManager manager in villageManagers)
        {
            manager.Initialise();
        }

        UpdateState(GameState.DayStart);

    }

    public void IncrementDay()
    {
        currentDay++;
        canvas.GetComponent<UpdateUI>().UpdateDay(currentDay);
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
