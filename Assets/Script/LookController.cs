using UnityEngine;
using UnityEngine.InputSystem;

public class LookController : MonoBehaviour
{
    public float sensitivity = 0.1f;

    float rotationX;
    float rotationY;

    void Start()
    {
        rotationX = 0f;
        rotationY = 0f;

        transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();

            rotationY += delta.x * sensitivity;
            rotationX -= delta.y * sensitivity;

            rotationX = Mathf.Clamp(rotationX, -90f, 90f);

            transform.rotation = Quaternion.Euler(rotationX, rotationY, 0);
        }
    }
}