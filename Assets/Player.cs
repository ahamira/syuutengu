using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");

        transform.Translate(Vector2.right * x * speed * Time.deltaTime);
    }
}
