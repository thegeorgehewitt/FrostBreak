using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AgentNeeds : MonoBehaviour
{
    [Header("Needs")]
    [SerializeField] private float hungerDegradeRate = 0.2f;
    [SerializeField] public float Hunger { get; private set; }
    [SerializeField] private float maxHunger = 50;
    [SerializeField] private float tempDegradeRate = 0.5f;
    [SerializeField] public float Temp { get; private set; }
    [SerializeField] private float maxTemp = 40;
    [SerializeField] private float restDegradeRate = 0.2f;
    [SerializeField] public float Rest { get; private set; }
    [SerializeField] private float maxRest = 50;
    private Coroutine warmUpCoroutine = null;
    private bool isWarming;
    private Coroutine restUpCoroutine = null;
    private bool isResting;
    private Coroutine needDecayCoroutine = null;
    private bool isDegrading = false;
    [SerializeField] private NeedBar needsBar;


    public bool GetStarving() { if (Hunger < 10) return true; return false; }
    public bool GetHungry() { if (Hunger < 25) return true; return false; }


    public bool GetFreezing() { if (Temp < 10) return true; return false; }
    public bool GetCold() { if (Temp < 25) return true; return false; }


    public bool GetExhausted() { if (Rest < 1) return true; return false; }
    public bool GetTired() { if (Rest < 20) return true; return false; }


    private void Start()
    {
        Hunger = maxHunger;
        Rest = maxRest;
        Temp = maxTemp;

        needsBar.SetMaxValues(maxHunger, maxTemp, maxRest);
    }

    public void ChangeTemp(float change)
    {
        Temp = Mathf.Clamp(Temp + change, 0, maxTemp);
        if (needsBar) needsBar.SetTemp(Temp);
    }
    public void ChangeTemp( )
    {
        Temp = Mathf.Clamp(Temp - tempDegradeRate, 0, maxTemp);
        if (needsBar) needsBar.SetTemp(Temp);
    }

    public void ChangeHunger(float change)
    {
        Hunger = Mathf.Clamp(Hunger + change, 0, maxHunger);
        if (needsBar) needsBar.SetHunger(Hunger);
    }
    public void ChangeHunger()
    {
        Hunger = Mathf.Clamp(Hunger - hungerDegradeRate, 0, maxHunger);
        if (needsBar) needsBar.SetHunger(Hunger);
    }

    public void ChangeRest(float change)
    {
        Rest = Mathf.Clamp(Rest + change, 0, maxRest);
        if (needsBar) needsBar.SetRest(Rest);
    }
    public void ChangeRest()
    {
        Rest = Mathf.Clamp(Rest - restDegradeRate, 0, maxRest);
        if (needsBar) needsBar.SetRest(Rest);
    }
}
