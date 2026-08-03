using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;

    void Update()
    {
        float x = 0;

        if (Keyboard.current.aKey.isPressed)
            x = -1;

        if (Keyboard.current.dKey.isPressed)
            x = 1;

        transform.Translate(Vector3.right * x * speed * Time.deltaTime);
    }
}