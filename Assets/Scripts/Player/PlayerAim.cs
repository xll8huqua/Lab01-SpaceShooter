using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab01
{
    public class PlayerAim : MonoBehaviour
    {
        [Header("Aim Settings")]
        [SerializeField] private Camera _mainCamera;

        private Plane _aimPlane;

        private void Awake()
        {
            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
            }

            _aimPlane = new Plane(
                Vector3.up,
                transform.position
            );
        }

        private void Update()
        {
            AimAtMouse();
        }

        private void AimAtMouse()
        {
            if (_mainCamera == null || Mouse.current == null)
            {
                return;
            }

            Vector2 mousePosition = Mouse.current.position.ReadValue();

            Ray cameraRay = _mainCamera.ScreenPointToRay(mousePosition);

            if (_aimPlane.Raycast(cameraRay, out float distance))
            {
                Vector3 targetPosition = cameraRay.GetPoint(distance);

                Vector3 direction = targetPosition - transform.position;

                direction.y = 0f;

                if (direction.sqrMagnitude < 0.0001f)
                {
                    return;
                }

                transform.rotation = Quaternion.LookRotation(
                    direction.normalized,
                    Vector3.up
                );
            }
        }
    }
}
