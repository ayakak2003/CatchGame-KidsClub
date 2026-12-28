using UnityEngine;
using UnityEngine.InputSystem;

public class BasketController : MonoBehaviour
{
    public float speed = 8f;
    public float limitX = 8f;

    void Update()
    {
        // 1) Move with the arrow keys
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }

        // 2) Keep the basket inside the screen
        Vector3 pos = transform.position;

        if (pos.x > limitX)
        {
            pos.x = limitX;
        }

        if (pos.x < -limitX)
        {
            pos.x = -limitX;
        }

        transform.position = pos;
    }
}
