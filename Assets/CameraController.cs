using UnityEngine;

public class ArrowKeyMovement : MonoBehaviour
{
    public float moveSpeed = 10f;

    void Update()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.UpArrow))
            vertical = 1f;
        if (Input.GetKey(KeyCode.DownArrow))
            vertical = -1f;
        if (Input.GetKey(KeyCode.LeftArrow))
            horizontal = -1f;
        if (Input.GetKey(KeyCode.RightArrow))
            horizontal = 1f;

        Vector3 direction = transform.forward * vertical + transform.right * horizontal;
        transform.position += direction * moveSpeed * Time.deltaTime;
    }
}
