using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class LightCycle : MonoBehaviour
{
    private Light dirLight;
    public float lightIntensity => dirLight.intensity;
    [SerializeField] private AnimationCurve intensityCurve;
    [SerializeField] private AnimationCurve heightCurve;
    [SerializeField] private AnimationCurve rotationCurve;
    [SerializeField] private Gradient colorVariation;

    private readonly float peakSunHeight = 30;
    private readonly float peakSunRotation = 90;
    private readonly float lowSunHeight = -30;
    private readonly float lowSunRotation = -90;

    void Start()
    {
        dirLight = GetComponent<Light>();
    }

    public void UpdateLight(float t)
    {
        dirLight.transform.rotation = Quaternion.Euler(Mathf.Lerp(lowSunHeight, peakSunHeight, heightCurve.Evaluate(t)), Mathf.Lerp(lowSunRotation, peakSunRotation, rotationCurve.Evaluate(t)), 0f);
        dirLight.intensity = intensityCurve.Evaluate(t);
        dirLight.color = colorVariation.Evaluate(t);
    }
}
