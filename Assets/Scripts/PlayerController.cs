using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    private float screenHalfWidth;

    void Start()
    {
        screenHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;
    }

    void Update()
    {
        if (!GameManager.instance.isPlaying) return;

        float moveInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * moveInput * speed * Time.deltaTime);

        float clampedX = Mathf.Clamp(transform.position.x, -screenHalfWidth, screenHalfWidth);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}