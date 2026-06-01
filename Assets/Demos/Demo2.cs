using System;
using Springs;
using UnityEngine;
using UnityEngine.UI;

public class Demo2 : MonoBehaviour
{
    [SerializeField] private RectTransform spriteRectTransform;
    [SerializeField] private SpringSettings positionSpringSettings;
    [SerializeField] private SpringSettings scaleSpringSettings;
    [SerializeField] private SpringSettings rotationSpringSettings;
    [SerializeField] private Button nudgePositionButton;
    [SerializeField] private Button nudgeScaleButton;
    [SerializeField] private Button nudgeRotationButton;
    [SerializeField] private Button nudgeAllButton;

    private FloatSpring _positionSpring;
    private FloatSpring _scaleSpring;
    private FloatSpring _rotationSpring;
    
    private void Awake()
    {
        nudgePositionButton.onClick.AddListener(NudgePosition);
        nudgeScaleButton.onClick.AddListener(NudgeScale);
        nudgeRotationButton.onClick.AddListener(NudgeRotation);
        nudgeAllButton.onClick.AddListener(NudgeAll);

        _positionSpring = new FloatSpring(positionSpringSettings);
        _scaleSpring = new FloatSpring(scaleSpringSettings);
        _rotationSpring = new FloatSpring(rotationSpringSettings);
        
        var startPosition = spriteRectTransform.anchoredPosition;
        _positionSpring.SetGoal(startPosition.x, true);
        _scaleSpring.SetGoal(spriteRectTransform.localScale.x, true);
        _rotationSpring.SetGoal(spriteRectTransform.localEulerAngles.z, true);
    }

    private void OnDestroy()
    {
        nudgePositionButton.onClick.RemoveAllListeners();
        nudgeScaleButton.onClick.RemoveAllListeners();
        nudgeRotationButton.onClick.RemoveAllListeners();
        nudgeAllButton.onClick.RemoveAllListeners();
    }

    private void Update()
    {
        _positionSpring.Update(Time.deltaTime);
        _scaleSpring.Update(Time.deltaTime);
        _rotationSpring.Update(Time.deltaTime);
        
        if (!_positionSpring.IsSleeping) spriteRectTransform.anchoredPosition = 
            new Vector2(_positionSpring.Value, spriteRectTransform.localPosition.y);
        
        if (!_scaleSpring.IsSleeping) spriteRectTransform.localScale =
            new Vector2(_scaleSpring.Value, _scaleSpring.Value);
        
        if (!_rotationSpring.IsSleeping) spriteRectTransform.localEulerAngles = 
            new Vector3(0, 0, _rotationSpring.Value);
    }

    private void NudgePosition()
    {
        _positionSpring.Nudge(1000);
    }

    private void NudgeScale()
    {
        _scaleSpring.Nudge(20);
    }

    private void NudgeRotation()
    {
        _rotationSpring.Nudge(500);
    }

    private void NudgeAll()
    {
        NudgePosition();
        NudgeScale();
        NudgeRotation();
    }
}
