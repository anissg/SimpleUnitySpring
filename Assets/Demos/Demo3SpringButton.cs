using System;
using Springs;
using UnityEngine;

public class Demo3SpringButton : MonoBehaviour
{
    [SerializeField] private ButtonTrigger buttonTrigger;
    [SerializeField] private Transform baseTransform;
    [SerializeField] private Transform switchTransform;
    [SerializeField] private SpringSettings springSettings;

    private FloatSpring pressSpring;
    private FloatSpring scaleBumpSpring;
    
    private void Awake()
    {
        buttonTrigger.OnClickDown += OnClickDown;
        buttonTrigger.OnClickUp += OnClickUp;
        pressSpring = new FloatSpring(springSettings);
        scaleBumpSpring = new FloatSpring(springSettings);
        pressSpring.SetGoal(1, true);
        scaleBumpSpring.SetGoal(1, true);
    }

    private void OnDestroy()
    {
        buttonTrigger.OnClickDown -= OnClickDown;
        buttonTrigger.OnClickUp -= OnClickUp;
    }

    private void Update()
    {
        pressSpring.Update(Time.deltaTime);
        scaleBumpSpring.Update(Time.deltaTime);
        
        if (pressSpring.IsSleeping && scaleBumpSpring.IsSleeping) return;

        switchTransform.localScale = new Vector3(scaleBumpSpring.Value, pressSpring.Value, scaleBumpSpring.Value);
        baseTransform.localScale = new Vector3(scaleBumpSpring.Value, 1, scaleBumpSpring.Value);
    }

    private void OnClickDown()
    {
        pressSpring.SetGoal(0.25f, true);
        scaleBumpSpring.SetGoal(1.2f);
    }

    private void OnClickUp()
    {
        pressSpring.SetGoal(1);
        scaleBumpSpring.SetGoal(1);
    }
}
