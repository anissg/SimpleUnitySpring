using Springs;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Demos
{
    public class Demo1 : MonoBehaviour
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private RectTransform spriteRectTransform;
        [SerializeField] private SpringSettings movementSpringSettings;
        [SerializeField] private SpringSettings rotationSpringSettings;

        private FloatSpring _xMovementSpring;
        private FloatSpring _yMovementSpring;
        private FloatSpring _rotationSpring;

        private void Awake()
        {
            _xMovementSpring = new FloatSpring(movementSpringSettings);
            _yMovementSpring = new FloatSpring(movementSpringSettings);
            _rotationSpring = new FloatSpring(rotationSpringSettings);

            if (spriteRectTransform == null) return;
            
            var startPosition = spriteRectTransform.anchoredPosition;
            _xMovementSpring.SetGoal(startPosition.x, true);
            _yMovementSpring.SetGoal(startPosition.y, true);
            _rotationSpring.SetGoal(spriteRectTransform.localEulerAngles.z, true);
        }

        private void Update()
        {
            if (spriteRectTransform == null) return;

            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame &&
                TryGetMousePositionOnCanvas(out var canvasMousePosition))
            {
                _xMovementSpring.SetGoal(canvasMousePosition.x);
                _yMovementSpring.SetGoal(canvasMousePosition.y);
                var strength = Random.Range(-1000, 1000);
                _rotationSpring.Nudge(strength);
            }

            _xMovementSpring.Update(Time.deltaTime);
            _yMovementSpring.Update(Time.deltaTime);
            if (!_xMovementSpring.IsSleeping || !_yMovementSpring.IsSleeping)
                spriteRectTransform.anchoredPosition = new Vector2(_xMovementSpring.Value, _yMovementSpring.Value);

            _rotationSpring.Update(Time.deltaTime);
            if (!_rotationSpring.IsSleeping)
                spriteRectTransform.localRotation = Quaternion.Euler(0f, 0f, _rotationSpring.Value);
        }

        private bool TryGetMousePositionOnCanvas(out Vector2 canvasPosition)
        {
            canvasPosition = default;
            
            if (spriteRectTransform == null) return false;

            if (Mouse.current == null) return false;

            var screenPosition = Mouse.current.position.ReadValue();
            var canvasCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera
                : null;

            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform,
                screenPosition,
                canvasCamera,
                out canvasPosition);
        }
    }
}