
using UnityEngine;

public class KeyFollow : MonoBehaviour
{
    public float followSpeed = 5f;
    public Vector3 followOffset = new Vector3(0.5f, 1f, 0f);
    public bool isCollected = false;

    private Transform player;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected || !other.CompareTag("Player")) return;

        player = other.transform;
        isCollected = true;
    }

    private void Update()
    {
        if (!isCollected || player == null) return;

        Vector3 target = player.position + followOffset;
        transform.position = Vector3.Lerp(transform.position, target, followSpeed * Time.deltaTime);
    }
}
