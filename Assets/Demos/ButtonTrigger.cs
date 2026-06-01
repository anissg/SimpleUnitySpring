using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonTrigger : MonoBehaviour
{
    [SerializeField] private BoxCollider boxCollider;
    [SerializeField] private Camera mainCamera;
    
    public event Action OnClickDown;
    public event Action OnClickUp;

    private bool _isPressedOnTarget;
    
    private void Update()
    {
        if (Mouse.current == null || boxCollider == null || mainCamera == null) return;

        if (Mouse.current.leftButton.isPressed && IsPointerOverTarget() && !_isPressedOnTarget)
        {
            _isPressedOnTarget = true;
            OnClickDown?.Invoke();
            return;
        }

        if (!_isPressedOnTarget) return;
        
        if (!Mouse.current.leftButton.wasReleasedThisFrame && 
            Mouse.current.leftButton.isPressed && IsPointerOverTarget()) return;

        _isPressedOnTarget = false;
        OnClickUp?.Invoke();
    }

    private bool IsPointerOverTarget()
    {
        var ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        
        if (!Physics.Raycast(ray, out RaycastHit hit, 500f)) return false;

        return hit.collider == boxCollider;
    }
}
