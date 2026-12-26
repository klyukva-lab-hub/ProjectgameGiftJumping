using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Gift : MonoBehaviour
{
    [SerializeField] private float jumpSpeed = 7f;
    private Rigidbody2D body;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.simulated = false;
    }
    private void Update()
    {
        if (GameManager.instance.IsGameOver) return;

        bool pressed =
            (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
            (Pointer.current != null && Pointer.current.press.wasPressedThisFrame);

        if (!pressed) return;

        if(!GameManager.instance.IsPlaying)
        {
            GameManager.instance.StartGame();
            body.simulated = true;
        }

        body.linearVelocity = Vector2.up * jumpSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GameManager.instance.IsGameOver)
            GameManager.instance.GameOver();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (GameManager.instance.IsPlaying)
            GameManager.instance.AddScore();
    }
}
