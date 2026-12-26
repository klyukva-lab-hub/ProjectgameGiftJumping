using UnityEngine;

public class Pipe : MonoBehaviour
{
    [SerializeField] private float speed = 2.5f;
    private void Update()
    {
        if (!GameManager.instance.IsPlaying) return;

        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x < -4f)
            Destroy(gameObject);
    }
}
