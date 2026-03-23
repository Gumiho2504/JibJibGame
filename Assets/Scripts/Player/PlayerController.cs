
using UnityEngine;
using UnityEngine.InputSystem;
namespace JIbJibGame.Player
{
    public class PlayerController : MonoBehaviour
    {
        private Camera mainCamera;
        [SerializeField] private bool isDragging = false;

        void Start()
        {
            mainCamera = Camera.main;
        }


        void Update()
        {
            if (Touchscreen.current == null) return;
            if (Touchscreen.current.wasUpdatedThisFrame)
            {
                Debug.Log("Touch detected");
                Vector2 pointerPosition = Touchscreen.current.position.ReadValue();
                Vector2 wordPosition = mainCamera.ScreenToWorldPoint(pointerPosition);
                RaycastHit2D hit = Physics2D.Raycast(wordPosition, Vector2.zero);

                if (hit.collider != null && hit.collider.gameObject == this.gameObject)
                {
                    isDragging = true;
                    float xPos = wordPosition.x;
                    transform.position = new Vector3(xPos, transform.position.y, transform.position.z);
                }
            }

            if (Touchscreen.current.press.isPressed && isDragging)
            {
                Debug.Log("Dragging");
                Vector2 pointerPosition = Touchscreen.current.position.ReadValue();
                Vector2 wordPosition = mainCamera.ScreenToWorldPoint(pointerPosition);
                float xPos = wordPosition.x;
                transform.position = new Vector3(xPos, transform.position.y, transform.position.z);
            }

            if (Touchscreen.current.press.wasReleasedThisFrame)
            {
                Debug.Log("Released");
                isDragging = false;
            }



        }
    }

}