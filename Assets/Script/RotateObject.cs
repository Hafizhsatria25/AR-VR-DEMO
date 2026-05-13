using UnityEngine;

public class RotateObject : MonoBehaviour
{
    public float speed = 0.2f;

    void Update()
    {
        // Mouse PC
        if (Input.GetMouseButton(0))
        {
            float rotX = Input.GetAxis("Mouse X") * speed * 100;
            transform.Rotate(0, -rotX, 0);
        }

        // Touch HP
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                transform.Rotate(0, -touch.deltaPosition.x * speed, 0);
            }
        }
    }
}