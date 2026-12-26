using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] private Pipe pipePrefab;
    [SerializeField] private float interval = 1.6f;
    [SerializeField] private float heightRange = 2f;

    private float timer;
    private void Update()
    {
        if (!GameManager.instance.IsPlaying) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = interval;
        float y = Random.Range(-heightRange, heightRange);
        Instantiate(pipePrefab, new Vector3(4f, y, 0f), Quaternion.identity);
    }
}
