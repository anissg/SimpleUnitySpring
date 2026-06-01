using System;
using UnityEngine;

public class Demo3SimpleButton : MonoBehaviour
{
    [SerializeField] private ButtonTrigger buttonTrigger;
    [SerializeField] private Transform switchTransform;

    private void Awake()
    {
        buttonTrigger.OnClickDown += OnClickDown;
        buttonTrigger.OnClickUp += OnClickUp;
    }

    private void OnDestroy()
    {
        buttonTrigger.OnClickDown -= OnClickDown;
        buttonTrigger.OnClickUp -= OnClickUp;
    }

    private void OnClickDown()
    {
        switchTransform.localScale = new Vector3(1f, 0.2f, 1f);
    }

    private void OnClickUp()
    {
        switchTransform.localScale = new Vector3(1f, 1f, 1f);
    }
}
