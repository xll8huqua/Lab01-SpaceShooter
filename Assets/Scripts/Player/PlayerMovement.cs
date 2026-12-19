using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab01
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 8f;

        [Header("Movement Boundaries")]
        [SerializeField] private float _minX = -8f;
        [SerializeField] private float _maxX = 8f;
        [SerializeField] private float _minZ = -10f;
        [SerializeField] private float _maxZ = -4f;

        private void Update()
        {
            MovePlayer();
        }

        private void MovePlayer()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            float horizontal = 0f;
            float vertical = 0f;

            // Horizontal movement
            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
            {
                horizontal = -1f;
            }

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
            {
                horizontal = 1f;
            }

            // Vertical movement
            if (Keyboard.current.wKey.isPressed ||
                Keyboard.current.upArrowKey.isPressed)
            {
                vertical = 1f;
            }

            if (Keyboard.current.sKey.isPressed ||
                Keyboard.current.downArrowKey.isPressed)
            {
                vertical = -1f;
            }

            Vector3 movement = new Vector3(
                horizontal,
                0f,
                vertical
            ).normalized;

            transform.position += movement * _moveSpeed * Time.deltaTime;

            // Keep player inside the screen boundaries
            Vector3 position = transform.position;

            position.x = Mathf.Clamp(position.x, _minX, _maxX);
            position.z = Mathf.Clamp(position.z, _minZ, _maxZ);

            transform.position = position;
        }
    }
}
